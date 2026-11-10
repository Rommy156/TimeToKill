/*
Ciaran McIlvaney
ShaderTunerStackEditor.cs
Customizes the shader tuner inspector for Time to Kill.
Original Shader Tuner created by Owen H.
*/

using OwenH.ShaderTuning;
using UnityEditor;
using UnityEngine.UIElements;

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

            // Main effects for the game's visual style
            var core = knobs.Section("Time to Kill - Core Visuals", root, true);
            knobs.Knob("pixelate", "Pixelate", core);
            knobs.Knob("vhs", "VHS", core);
            knobs.Knob("crt", "CRT", core);

            // Effects for special events and environments
            var special = knobs.Section("Time to Kill - Special Effects", root, false);
            knobs.Knob("prism", "Prism", special);
            knobs.Knob("afterimage", "Afterimage", special);
            knobs.Knob("datamosh", "Datamosh", special);
            knobs.Knob("echo", "Echo", special);

            // Other effects we might want to experiment with later
            var advanced = knobs.Section("Other Effects", root, false);
            knobs.Knob("gameBoy", "Game Boy", advanced);
            knobs.Knob("oneBit", "1-Bit", advanced);
            knobs.Knob("ascii", "ASCII", advanced);
            knobs.Knob("smooth", "Smooth", advanced);
            knobs.Knob("ink", "Ink", advanced);
            knobs.Knob("moebius", "Moebius", advanced);
            knobs.Knob("impasto", "Impasto", advanced);
            knobs.Knob("knit", "Knit", advanced);
            knobs.Knob("newsprint", "Newsprint", advanced);
            knobs.Knob("riso", "Riso", advanced);
            knobs.Knob("melt", "Melt", advanced);
            knobs.Knob("kaleidoscope", "Kaleidoscope", advanced);
            knobs.Knob("acid", "Acid", advanced);
            knobs.Knob("thermal", "Thermal", advanced);
            knobs.Knob("stutter", "Stutter", advanced);
            knobs.Knob("scan", "Scan", advanced);
            knobs.Knob("motionOnly", "Motion Only", advanced);

            // Resets all the shader settings
            root.Add(new Button(() =>
            {
                Undo.RecordObject(stack, "Reset shader stack");
                stack.knobs.Clear();
                EditorUtility.SetDirty(stack);
                serializedObject.Update();
            })
            { text = "Reset Filters" });

            return root;
        }
    }
}