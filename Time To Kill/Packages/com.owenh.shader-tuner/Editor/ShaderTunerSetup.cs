using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace OwenH.ShaderTuning.EditorTools
{
    /// <summary>Adds the renderer feature to the active URP asset, the way the Renderer inspector does.</summary>
    public static class ShaderTunerSetup
    {
        public static ScriptableRendererData[] RenderersMissingFilters()
            =>GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset asset
                ?asset.rendererDataList.ToArray().Where(r=>r&&!r.TryGetRendererFeature<ShaderTunerFeature>(out _)).ToArray()
                :new ScriptableRendererData[0];

        [MenuItem("Tools/Shader Tuner/Set Up (URP)")]
        public static void SetUp()
        {
            int added=AddFeatures();
            var volume=EnsureGlobalVolume(out bool createdVolume);
            bool addedOverride=EnsureFiltersOverride(volume,out bool setAmount);
            if(volume&&volume.gameObject.scene.IsValid())UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(volume.gameObject.scene);
            AssetDatabase.SaveAssets();

            string where=volume?volume.name:"no volume";
            if(createdVolume)where="a new Global Volume";
            string filters=addedOverride
                ?"added the Shader Tuner Filters override to "+where+(setAmount?" and set Pixelate to 0.6":"")
                :(volume&&volume.sharedProfile&&volume.sharedProfile.TryGet<ShaderTunerFilters>(out _)?where+" already had the override, amounts left alone":"could not prepare "+where);
            Debug.Log("Shader Tuner: set up. Feature added to "+added+" URP renderer(s); "+filters+". Adjust the amounts on the volume, and zero turns the effect off.");
        }

        /// <summary>Adds the feature to every renderer of the active URP asset that lacks it, the way the Renderer inspector does.</summary>
        public static int AddFeatures()
        {
            int added=0;
            foreach(var renderer in RenderersMissingFilters())
            {
                var feature=ScriptableObject.CreateInstance<ShaderTunerFeature>();feature.name="Shader Tuner Filters";
                AssetDatabase.AddObjectToAsset(feature,renderer);AssetDatabase.TryGetGUIDAndLocalFileIdentifier(feature,out string _,out long id);
                var data=new SerializedObject(renderer);var features=data.FindProperty("m_RendererFeatures");var map=data.FindProperty("m_RendererFeatureMap");
                features.arraySize++;features.GetArrayElementAtIndex(features.arraySize-1).objectReferenceValue=feature;
                map.arraySize++;map.GetArrayElementAtIndex(map.arraySize-1).longValue=id;
                data.ApplyModifiedProperties();EditorUtility.SetDirty(feature);renderer.SetDirty();EditorUtility.SetDirty(renderer);AssetDatabase.SaveAssetIfDirty(renderer);
                added++;
            }
            return added;
        }

        /// <summary>Feature only, for the Shader Zone inspector. The menu item also prepares a volume.</summary>
        public static void AddFiltersFeature(){AddFeatures();}

        /// <summary>The global volume of the open scene, created if the scene has none.</summary>
        static Volume EnsureGlobalVolume(out bool created)
        {
            created=false;
            var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            #pragma warning disable 0618
            foreach(var volume in UnityEngine.Object.FindObjectsByType<Volume>(UnityEngine.FindObjectsSortMode.None))
                if(volume&&volume.gameObject.scene==scene&&volume.isGlobal)return volume;
            #pragma warning restore 0618
            var go=new GameObject("Global Volume");
            Undo.RegisterCreatedObjectUndo(go,"Create Shader Tuner volume");
            var created_volume=go.AddComponent<Volume>();
            created_volume.isGlobal=true;created_volume.priority=1f;
            created=true;
            return created_volume;
        }

        /// <summary>Puts the filter amounts on the volume's profile, creating the profile when there is none.</summary>
        static bool EnsureFiltersOverride(Volume volume,out bool setAmount)
        {
            setAmount=false;
            if(!volume)return false;
            var profile=volume.sharedProfile;
            if(profile==null)
            {
                profile=ScriptableObject.CreateInstance<VolumeProfile>();
                if(!AssetDatabase.IsValidFolder("Assets/ShaderTuner"))AssetDatabase.CreateFolder("Assets","ShaderTuner");
                string path=AssetDatabase.GenerateUniqueAssetPath("Assets/ShaderTuner/ShaderTunerVolumeProfile.asset");
                AssetDatabase.CreateAsset(profile,path);
                Undo.RecordObject(volume,"Assign Shader Tuner profile");
                volume.sharedProfile=profile;
            }
            if(profile.TryGet<ShaderTunerFilters>(out _))return false;
            Undo.RegisterCompleteObjectUndo(profile,"Add Shader Tuner Filters");
            var filters=profile.Add<ShaderTunerFilters>();
            if(AssetDatabase.Contains(profile))
            {
                filters.name="Shader Tuner Filters";
                AssetDatabase.AddObjectToAsset(filters,profile);
            }
            // One visible amount, so the first click shows a result rather than a silent no-op.
            filters.pixelate.Override(0.6f);
            EditorUtility.SetDirty(profile);
            if(AssetDatabase.Contains(profile))AssetDatabase.SaveAssetIfDirty(profile);
            setAmount=true;
            return true;
        }

    }
}
