using System.IO;
using System.Linq;
using OwenH.ShaderTuning;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UIElements;

namespace OwenH.ShaderTuning.EditorTools
{
    static class ShaderTunerEditorParts
    {
        /// <summary>The stack field, a button to make one, and the stack's own knobs right there, so a look can be tuned where it is used.</summary>
        public static void AddStack(SerializedObject serializedObject,VisualElement root)
        {
            var field=serializedObject.FindProperty("stack");
            root.Add(new PropertyField(field));
            var knobs=new VisualElement();root.Add(knobs);
            void Populate()
            {
                knobs.Clear();
                serializedObject.Update();
                if(serializedObject.FindProperty("stack").objectReferenceValue is ShaderTunerStack stack){knobs.Add(new InspectorElement(stack));return;}
                knobs.Add(new Button(()=>
                {
                    string path=EditorUtility.SaveFilePanelInProject("New shader stack","Shader Stack","asset","Save the new shader stack.");
                    if(string.IsNullOrEmpty(path))return;
                    var asset=ScriptableObject.CreateInstance<ShaderTunerStack>();
                    AssetDatabase.CreateAsset(asset,path);AssetDatabase.SaveAssetIfDirty(asset);
                    serializedObject.Update();serializedObject.FindProperty("stack").objectReferenceValue=asset;serializedObject.ApplyModifiedProperties();
                }){text="Create Shader Stack"});
            }
            root.TrackPropertyValue(field,_=>Populate());
            Populate();
        }
    }

    [CustomEditor(typeof(ShaderTunerRunner))]
    public sealed class ShaderTunerRunnerEditor : Editor
    {
        public override VisualElement CreateInspectorGUI()
        {
            var root=new VisualElement();
            var runner=(ShaderTunerRunner)target;
            void Field(string property){root.Add(new PropertyField(serializedObject.FindProperty(property)));}
            Field(nameof(ShaderTunerRunner.source));
            ShaderTunerEditorParts.AddStack(serializedObject,root);
            var skipped=new HelpBox("",HelpBoxMessageType.Warning);root.Add(skipped);
            Field(nameof(ShaderTunerRunner.output));
            root.Add(new Button(()=>
            {
                string path=EditorUtility.SaveFilePanelInProject("New output texture",runner.name+" Filtered","renderTexture","Save the texture the result is written to.");
                if(string.IsNullOrEmpty(path))return;
                int width=runner.source?runner.source.width:1024,height=runner.source?runner.source.height:1024;
                var texture=new RenderTexture(width,height,0,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default);
                AssetDatabase.CreateAsset(texture,path);AssetDatabase.SaveAssetIfDirty(texture);
                serializedObject.Update();serializedObject.FindProperty(nameof(ShaderTunerRunner.output)).objectReferenceValue=texture;serializedObject.ApplyModifiedProperties();
            }){text="Create Output Texture",tooltip="Makes a Render Texture asset you can drop onto materials and Raw Images."});
            Field(nameof(ShaderTunerRunner.resolutionScale));
            Field(nameof(ShaderTunerRunner.updateMode));
            Field(nameof(ShaderTunerRunner.updatesPerSecond));
            Field(nameof(ShaderTunerRunner.targetRenderer));
            Field(nameof(ShaderTunerRunner.targetProperty));
            var preview=new Image{scaleMode=ScaleMode.ScaleToFit,style={height=160,marginTop=4}};root.Add(preview);
            var row=new VisualElement{style={flexDirection=FlexDirection.Row}};root.Add(row);
            row.Add(new Button(()=>runner.RunNow()){text="Run Now",style={flexGrow=1}});
            row.Add(new Button(()=>Bake(runner)){text="Bake to PNG…",style={flexGrow=1},tooltip="Saves the result as an image, for a look with no runtime cost. Time filters show only what they have built up so far."});
            // Knob changes on a stack asset wake nothing in the editor on their own, so an open inspector keeps its preview running.
            root.schedule.Execute(()=>
            {
                if(!runner)return;
                if(!Application.isPlaying)runner.RunNow();
                preview.image=runner.Output;
                preview.MarkDirtyRepaint();
                var names=runner.SkippedFilters.ToArray();
                skipped.text=names.Length>0?string.Join(" and ",names)+" need a camera's scene data, so they are skipped here. To use them, render a camera to a texture with them on its own Volume layer.":"";
                skipped.style.display=names.Length>0?DisplayStyle.Flex:DisplayStyle.None;
            }).Every(100);
            return root;
        }
        static void Bake(ShaderTunerRunner runner)
        {
            if(!runner.RunNow()||!(runner.Output is RenderTexture texture)){EditorUtility.DisplayDialog("Bake to PNG","The runner needs a source texture and URP to be active.","OK");return;}
            string path=EditorUtility.SaveFilePanelInProject("Bake filtered texture",runner.name+" Baked","png","Save the filtered result as an image.");
            if(string.IsNullOrEmpty(path))return;
            var previous=RenderTexture.active;
            var image=new Texture2D(texture.width,texture.height,TextureFormat.RGBA32,false);
            try
            {
                RenderTexture.active=texture;
                image.ReadPixels(new Rect(0,0,texture.width,texture.height),0,0);image.Apply();
                File.WriteAllBytes(path,image.EncodeToPNG());
            }
            finally{RenderTexture.active=previous;DestroyImmediate(image);}
            AssetDatabase.ImportAsset(path);
        }
    }

    [CustomEditor(typeof(ShaderTunerZone))]
    public sealed class ShaderTunerZoneEditor : Editor
    {
        public override VisualElement CreateInspectorGUI()
        {
            var root=new VisualElement();
            var zone=(ShaderTunerZone)target;
            ShaderTunerEditorParts.AddStack(serializedObject,root);
            var layer=new HelpBox("",HelpBoxMessageType.Warning);root.Add(layer);
            var feature=new VisualElement();root.Add(feature);
            feature.Add(new HelpBox("Zones need the Shader Tuner renderer feature, added through Shader Tuner > Set Up (URP). Adding it changes this project's URP Renderer assets for every scene. It does nothing while no filter is on.",HelpBoxMessageType.Warning));
            feature.Add(new Button(ShaderTunerSetup.AddFiltersFeature){text="Set Up (URP)"});
            void Refresh()
            {
                if(!zone)return;
                feature.style.display=ShaderTunerSetup.RenderersMissingFilters().Length>0?DisplayStyle.Flex:DisplayStyle.None;
                var data=Camera.main?Camera.main.GetComponent<UniversalAdditionalCameraData>():null;
                bool missed=data&&(data.volumeLayerMask.value&(1<<zone.gameObject.layer))==0;
                layer.text="The main camera's Volume Mask leaves out this object's layer, so it will not pick up this zone.";
                layer.style.display=missed?DisplayStyle.Flex:DisplayStyle.None;
            }
            root.schedule.Execute(Refresh).Every(500);Refresh();
            return root;
        }
    }
}
