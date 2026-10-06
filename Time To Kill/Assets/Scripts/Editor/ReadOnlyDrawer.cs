using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(ReadOnlyAttribute))]
public class ReadOnlyDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        // Disables the GUI, making the field uneditable
        GUI.enabled = false;
        EditorGUI.PropertyField(position, property, label);
        // Re-enables the GUI so subsequent fields work normally
        GUI.enabled = true;
    }
}
