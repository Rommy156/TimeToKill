
/*
 * BY: CIARAN MCILVANEY
 * Time To Kill Visual Tuner
 *
 * Custom inspector for our shader settings.
 * Based on Shader Tuner by Owen H.
 */

using UnityEngine;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;
using OwenH.ShaderTuning;

namespace OwenH.ShaderTuning.EditorTools
{
    [CustomEditor(typeof(ShaderTunerStack))]
    public sealed class ShaderTunerStackEditor : Editor
    {
        public override VisualElement CreateInspectorGUI()
        {
            var root = new VisualElement();
            var stack = (ShaderTunerStack)target;
            var knobs = new ShaderKnobSections(serializedObject, nameof(ShaderTunerStack.knobs), root);

            // Main visual effects
            var core = knobs.Section("Time to Kill - Core Visuals", root, true);
            knobs.Knob("pixelate", "Pixelate", core);
            knobs.Knob("vhs", "VHS", core);
            knobs.Knob("crt", "CRT", core);

            // Our custom shaders
            AddCustomShaders(root);

            // Special visual effects
            var special = knobs.Section("Time to Kill - Special Effects", root, false);
            knobs.Knob("prism", "Prism", special);
            knobs.Knob("afterimage", "Afterimage", special);
            knobs.Knob("datamosh", "Datamosh", special);
            knobs.Knob("echo", "Echo", special);

            // Other effects we might use later
            var other = knobs.Section("Other Effects", root, false);
            knobs.Knob("gameBoy", "Game Boy", other);
            knobs.Knob("oneBit", "1-Bit", other);
            knobs.Knob("ascii", "ASCII", other);
            knobs.Knob("smooth", "Smooth", other);
            knobs.Knob("ink", "Ink", other);
            knobs.Knob("moebius", "Moebius", other);
            knobs.Knob("impasto", "Impasto", other);
            knobs.Knob("knit", "Knit", other);
            knobs.Knob("newsprint", "Newsprint", other);
            knobs.Knob("riso", "Riso", other);
            knobs.Knob("melt", "Melt", other);
            knobs.Knob("kaleidoscope", "Kaleidoscope", other);
            knobs.Knob("acid", "Acid", other);
            knobs.Knob("thermal", "Thermal", other);
            knobs.Knob("stutter", "Stutter", other);
            knobs.Knob("scan", "Scan", other);
            knobs.Knob("motionOnly", "Motion Only", other);

            // Resets the built-in shader settings
            root.Add(new Button(() =>
            {
                Undo.RecordObject(stack, "Reset Shader Stack");
                stack.knobs.Clear();
                EditorUtility.SetDirty(stack);
                serializedObject.Update();
            })
            { text = "Reset Built-in Filters" });

            return root;
        }

        void AddCustomShaders(VisualElement root)
        {
            // Creates a section for our custom shaders
            var section = new Foldout { text = "Time to Kill - Custom Shaders", value = true };
            section.contentContainer.style.flexDirection = FlexDirection.Row;
            section.contentContainer.style.flexWrap = Wrap.Wrap;
            root.Add(section);

            // Finds the custom shaders added to Owen's system
            var customFilters = AssetDatabase.LoadAssetAtPath<ShaderTunerCustomFilters>("Assets/Shaders/ShaderTunerCustomFilters.asset");
            if (customFilters == null || customFilters.filters == null) return;

            var customObject = new SerializedObject(customFilters);

            for (int i = 0; i < customFilters.filters.Length; i++)
            {
                var filter = customFilters.filters[i];
                if (filter == null || filter.shader == null) continue;

                // Gets the saved value for each custom shader
                var property = customObject.FindProperty("filters.Array.data[" + i + "].amount");
                if (property == null) continue;

                // Creates a cyan knob for our custom shader
                var knob = new ShaderKnob(filter.label, 0f, 1f);
                knob.BindProperty(property);

                // Gives the knobs more room so the names dont overlap
                knob.style.width = 105;
                knob.style.marginRight = 8;
                knob.style.marginBottom = 10;
                knob.tooltip = filter.label;

                // Makes longer names wrap underneath the knob
                foreach (var child in knob.Children())
                {
                    if (child is Label nameLabel)
                    {
                        nameLabel.style.width = 105;
                        nameLabel.style.minHeight = 45;
                        nameLabel.style.whiteSpace = WhiteSpace.Normal;
                        nameLabel.style.unityTextAlign = TextAnchor.MiddleCenter;
                    }
                }

                section.Add(knob);
            }
        }
    }
}
