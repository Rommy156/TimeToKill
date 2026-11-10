using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace OwenH.ShaderTuning.EditorTools
{
    /// <summary>
    /// Keeps Assets/Shaders and the filter list in step. The folder is created on first load with one example
    /// filter in it; any shader dropped in that follows the contract is added to the list the feature reads.
    /// </summary>
    public static class ShaderTunerFolder
    {
        public const string Folder="Assets/Shaders";
        public const string Registry=Folder+"/ShaderTunerCustomFilters.asset";
        const string ExampleSource="Samples~/Filters/ShaderTunerCustomExample.shader";
        const string ExampleTarget=Folder+"/ShaderTunerCustomExample.shader";
        static bool running,again;

        // Runs once the editor and its asset database are ready, on load and after every script reload.
        [InitializeOnLoadMethod]
        static void OnLoad(){EditorApplication.delayCall+=()=>Refresh(false);}

        [DidReloadScripts]
        static void OnScriptsReloaded(){Refresh(false);}

        [MenuItem("Tools/Shader Tuner/Rescan Custom Filter Folder")]
        static void RescanFromMenu()
        {
            string summary=Refresh(true);
            Debug.Log("Shader Tuner: "+summary);
        }

        /// <summary>Creates the folder and example if missing, then rewrites the filter list. Returns a summary line.</summary>
        public static string Refresh(bool verbose)
        {
            // Imports raised by this scan re-enter here, so ask for one more pass instead of dropping the work.
            if(running){again=true;return "scan already running";}
            running=true;
            string result;
            try
            {
                EnsureFolder();
                EnsureExample();
                result=Sync(verbose);
            }
            catch(Exception e)
            {
                Debug.LogError("Shader Tuner: could not scan "+Folder+". "+e.Message);
                result="scan failed: "+e.Message;
            }
            finally
            {
                running=false;
                if(again){again=false;EditorApplication.delayCall+=()=>Refresh(verbose);}
            }
            return result;
        }

        static void EnsureFolder()
        {
            if(AssetDatabase.IsValidFolder(Folder))return;
            AssetDatabase.CreateFolder("Assets","Shaders");
            // Finds only see the folder once the database has caught up with the new folder.
            AssetDatabase.Refresh();
        }

        static void EnsureExample()
        {
            if(File.Exists(ExampleTarget))return;
            string source=Path.GetFullPath("Packages/com.owenh.shader-tuner/"+ExampleSource);
            if(!File.Exists(source)){Debug.LogWarning("Shader Tuner: example filter missing from the package at "+ExampleSource);return;}
            File.WriteAllText(Path.GetFullPath(ExampleTarget),File.ReadAllText(source));
            AssetDatabase.ImportAsset(ExampleTarget);
        }

        /// <summary>Adds a filter for every shader in the folder that follows the contract, keeping amounts already set.</summary>
        static string Sync(bool verbose)
        {
            if(!AssetDatabase.IsValidFolder(Folder))
            {
                // The folder exists on disk but the database has not caught up; try again next tick.
                EditorApplication.delayCall+=()=>Refresh(verbose);
                return "folder was just created; scanning again";
            }
            var found=new List<(Shader shader,string label)>();
            var skipped=new List<string>();
            foreach(string guid in AssetDatabase.FindAssets("t:Shader",new[]{Folder}))
            {
                string path=AssetDatabase.GUIDToAssetPath(guid);
                string text=File.Exists(path)?File.ReadAllText(path):"";
                if(!LooksLikeFilter(text)){skipped.Add(Path.GetFileName(path));continue;}
                var shader=AssetDatabase.LoadAssetAtPath<Shader>(path);
                // The last segment of the shader name reads better than the file name: Posterize, not ShaderTunerCustomExample.
                if(shader)found.Add((shader,shader.name.Split('/').Last()));
            }

            var asset=AssetDatabase.LoadAssetAtPath<ShaderTunerCustomFilters>(Registry);
            if(asset==null)
            {
                asset=ScriptableObject.CreateInstance<ShaderTunerCustomFilters>();
                AssetDatabase.CreateAsset(asset,Registry);
            }

            var previous=(asset.filters??Array.Empty<ShaderTunerCustomFilters.Entry>()).ToList();
            // Slots already handed out stay put, so a volume keeps driving the same filter across rescans.
            var used=new HashSet<int>();
            foreach(var old in previous)
                if(old!=null&&old.slot>0&&old.slot<=ShaderTunerCustomFilters.Slots)used.Add(old.slot);
            var entries=new List<ShaderTunerCustomFilters.Entry>();
            foreach(var f in found.OrderBy(f=>f.label))
                entries.Add(new ShaderTunerCustomFilters.Entry
                {
                    label=f.label,
                    shader=f.shader,
                    // An amount already set on this shader survives a rescan.
                    amount=PreviousAmount(previous,f.shader),
                    slot=SlotFor(previous,f.shader,used)
                });
            asset.filters=entries.ToArray();
            EditorUtility.SetDirty(asset);
            AssetDatabase.SaveAssetIfDirty(asset);

            AssignToFeatures(asset);
            if(verbose&&skipped.Count>0)
                Debug.Log("Shader Tuner: skipped shaders without an _Amount property and a \"Filter\" pass: "+string.Join(", ",skipped));
            return found.Count+" filter(s) in "+Folder+"; skipped "+skipped.Count+" shader(s) that do not follow the contract.";
        }

        /// <summary>The slot this shader already had, otherwise the lowest free one, otherwise zero when all are taken.</summary>
        static int SlotFor(List<ShaderTunerCustomFilters.Entry> previous,Shader shader,HashSet<int> used)
        {
            foreach(var old in previous)
                if(old!=null&&old.shader==shader&&old.slot>0&&old.slot<=ShaderTunerCustomFilters.Slots)return old.slot;
            for(int slot=1;slot<=ShaderTunerCustomFilters.Slots;slot++)
                if(!used.Contains(slot)){used.Add(slot);return slot;}
            return 0;
        }

        static float PreviousAmount(List<ShaderTunerCustomFilters.Entry> previous,Shader shader)
        {
            foreach(var entry in previous)
                if(entry?.shader==shader)return entry.amount;
            return 0f;
        }

        /// <summary>A filter is a shader with an _Amount property and a pass named Filter, so it can be blitted on its own.</summary>
        static bool LooksLikeFilter(string text)
        {
            if(string.IsNullOrEmpty(text))return false;
            bool amount=text.Contains("_Amount")&&text.Contains("Properties");
            bool pass=text.Contains("Name \"Filter\"");
            return amount&&pass;
        }

        /// <summary>The feature lives inside each URP renderer asset, so the list has to be handed to it there.</summary>
        static void AssignToFeatures(ShaderTunerCustomFilters asset)
        {
            if(!(GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset pipeline))return;
            foreach(var data in pipeline.rendererDataList)
            {
                if(!data||!data.TryGetRendererFeature<ShaderTunerFeature>(out var feature)||feature.customFilters==asset)continue;
                var serialized=new SerializedObject(feature);
                serialized.FindProperty(nameof(ShaderTunerFeature.customFilters)).objectReferenceValue=asset;
                serialized.ApplyModifiedProperties();
                EditorUtility.SetDirty(feature);data.SetDirty();AssetDatabase.SaveAssetIfDirty(data);
            }
        }
    }

    /// <summary>Rescans after a shader is added, removed or changed inside the folder.</summary>
    sealed class ShaderTunerFolderWatcher : AssetPostprocessor
    {
        static void OnPostprocessAllAssets(string[] imported,string[] deleted,string[] moved,string[] movedFrom)
        {
            bool touched=imported.Concat(deleted).Concat(moved).Concat(movedFrom)
                .Any(path=>path.StartsWith(ShaderTunerFolder.Folder)&&(path.EndsWith(".shader")||path.TrimEnd('/')==ShaderTunerFolder.Folder));
            // Deleting the folder itself also brings it back, because the folder is the package's entry point.
            if(!touched)return;
            EditorApplication.delayCall+=()=>ShaderTunerFolder.Refresh(false);
        }
    }
}
