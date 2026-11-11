using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using OwenH.ShaderTuning;

namespace OwenH.ShaderTuning.EditorTools
{
    /// <summary>The scanned filter list, drawn as one slider per filter instead of raw fields.</summary>
    [CustomEditor(typeof(ShaderTunerCustomFilters))]
    public sealed class ShaderTunerCustomFiltersEditor:Editor
    {
        public override void OnInspectorGUI()
        {
            var list=(ShaderTunerCustomFilters)target;
            EditorGUILayout.HelpBox("Shaders in "+ShaderTunerFolder.Folder+" land here when they have an _Amount property and a pass named Filter. Each one runs over the finished image, after the built-in chain, at its amount here or at its volume slot while that slot is overridden.",MessageType.None);

            var entries=list.filters;
            if(entries==null||entries.Length==0)
            {
                EditorGUILayout.HelpBox("No filters found. Put a shader in "+ShaderTunerFolder.Folder+", or rescan below.",MessageType.Info);
            }
            else
            {
                foreach(var entry in entries)
                {
                    if(entry==null)continue;
                    EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                    EditorGUILayout.BeginHorizontal();
                    EditorGUILayout.LabelField(entry.label,EditorStyles.boldLabel);
                    EditorGUILayout.LabelField(entry.slot>0?"Volume slot "+entry.slot:"No free slot",EditorStyles.miniLabel,GUILayout.Width(92));
                    if(GUILayout.Button("Select Shader",EditorStyles.miniButton,GUILayout.Width(92)))Selection.activeObject=entry.shader;
                    EditorGUILayout.EndHorizontal();
                    EditorGUI.BeginChangeCheck();
                    float amount=EditorGUILayout.Slider("Amount",entry.amount,0f,1f);
                    if(EditorGUI.EndChangeCheck())
                    {
                        Undo.RecordObject(list,"Change custom filter amount");
                        entry.amount=amount;
                        EditorUtility.SetDirty(list);
                    }
                    if(!entry.shader)
                        EditorGUILayout.HelpBox("This entry has no shader. Put the shader back in "+ShaderTunerFolder.Folder+" and rescan.",MessageType.Warning);
                    EditorGUILayout.EndVertical();
                }
            }

            EditorGUILayout.Space();
            if(GUILayout.Button("Rescan "+ShaderTunerFolder.Folder))Debug.Log("Shader Tuner: "+ShaderTunerFolder.Refresh(true));
        }
    }

    /// <summary>The renderer feature, with the scanned filters shown where they are looked for.</summary>
    [CustomEditor(typeof(ShaderTunerFeature))]
    public sealed class ShaderTunerFeatureEditor:Editor
    {
        public override void OnInspectorGUI()
        {
            var feature=(ShaderTunerFeature)target;
            serializedObject.Update();
            EditorGUILayout.PropertyField(serializedObject.FindProperty("m_Active"),new GUIContent("Active"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("shader"),new GUIContent("Filter Shader"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("customFilters"),new GUIContent("Custom Filter List"));
            serializedObject.ApplyModifiedProperties();

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Filters from "+ShaderTunerFolder.Folder,EditorStyles.boldLabel);
            var list=feature.customFilters;
            if(!list)
            {
                EditorGUILayout.HelpBox("No list yet. It is created in "+ShaderTunerFolder.Folder+" the first time the package loads.",MessageType.Info);
            }
            else
            {
                var entries=list.filters;
                if(entries==null||entries.Length==0)
                    EditorGUILayout.HelpBox("No shaders found in "+ShaderTunerFolder.Folder+".",MessageType.Info);
                else
                    foreach(var entry in entries)
                    {
                        if(entry==null)continue;
                        EditorGUI.BeginChangeCheck();
                        float amount=EditorGUILayout.Slider(SlotLabel(entry),entry.amount,0f,1f);
                        if(EditorGUI.EndChangeCheck())
                        {
                            Undo.RecordObject(list,"Change custom filter amount");
                            entry.amount=amount;
                            EditorUtility.SetDirty(list);
                        }
                    }
                if(GUILayout.Button("Rescan "+ShaderTunerFolder.Folder))Debug.Log("Shader Tuner: "+ShaderTunerFolder.Refresh(true));
            }

            EditorGUILayout.Space();
            EditorGUILayout.HelpBox("These amounts apply everywhere. For a per-volume amount, use the row named after the filter on the Shader Tuner Filters volume override, which wins while it is ticked.",MessageType.None);
        }

        static string SlotLabel(ShaderTunerCustomFilters.Entry entry)
            =>entry.slot>0?entry.label+" (slot "+entry.slot+")":entry.label;
    }

/// <summary>Adds a row per custom filter, named after it, above the built-in knobs.</summary>
    [CustomEditor(typeof(ShaderTunerFilters))]
    public sealed class ShaderTunerFiltersVolumeEditor:UnityEditor.Rendering.VolumeComponentEditor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            DrawCustomSlots();
            base.OnInspectorGUI();
            serializedObject.ApplyModifiedProperties();
        }

        void DrawCustomSlots()
        {
            var list=AssetDatabase.LoadAssetAtPath<ShaderTunerCustomFilters>(ShaderTunerFolder.Registry);
            if(!list||list.filters==null)return;
            bool started=false;
            foreach(var entry in list.filters)
            {
                if(entry==null||entry.slot<=0)continue;
                var property=serializedObject.FindProperty("custom"+entry.slot);
                if(property==null)continue;
                var value=property.FindPropertyRelative("m_Value");
                var over=property.FindPropertyRelative("m_OverrideState");
                if(value==null||over==null)continue;
                if(!started)
                {
                    EditorGUILayout.LabelField("Filters from "+ShaderTunerFolder.Folder,EditorStyles.boldLabel);
                    started=true;
                }
                EditorGUILayout.BeginHorizontal();
                over.boolValue=EditorGUILayout.Toggle(over.boolValue,GUILayout.Width(14));
                using(new EditorGUI.DisabledScope(!over.boolValue))
                    value.floatValue=EditorGUILayout.Slider(entry.label,value.floatValue,0f,1f);
                EditorGUILayout.EndHorizontal();
            }
            if(started)EditorGUILayout.Space();
        }
    }
}
