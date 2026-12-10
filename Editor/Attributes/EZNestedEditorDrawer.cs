/* Author:          ezhex1991@outlook.com
 * CreateTime:      2019-07-18 15:41:57
 * Organization:    #ORGANIZATION#
 * Description:     
 * Source:           Assets/EZhex1991/EZUnity/Editor/Common/Attributes/EZNestedEditorDrawer.cs
 * Note:             This file is a complete copy kept by the independent package and does not depend on EZUnity assemblies.
 * Sync:             Modify the source file first, then synchronize changes to this file.
 */
using UnityEditor;
using UnityEngine;

namespace EZhex1991.EZSoftBone
{
    // Draws with EditorGUILayout after the field, so it only supports single (non-array) fields.
    [CustomPropertyDrawer(typeof(EZNestedEditorAttribute))]
    public class EZNestedEditorDrawer : PropertyDrawer
    {
        private Editor nestedEditor;

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            EditorGUI.BeginProperty(position, label, property);
            if (property.hasMultipleDifferentValues)
            {
                EditorGUI.PropertyField(position, property, label);
            }
            else
            {
                EditorGUI.PropertyField(position, property, label, true);
                if (property.objectReferenceValue != null)
                {
                    property.isExpanded = EditorGUI.Foldout(new Rect(position) { width = 0 }, property.isExpanded, GUIContent.none);
                    if (property.isExpanded)
                    {
                        EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                        if (property.type == "PPtr<$Material>")
                        {
                            Editor.CreateCachedEditor(property.objectReferenceValue, typeof(MaterialEditor), ref nestedEditor);
                            (nestedEditor as MaterialEditor).PropertiesGUI();
                        }
                        else
                        {
                            Editor.CreateCachedEditor(property.objectReferenceValue, null, ref nestedEditor);
                            nestedEditor.OnInspectorGUI();
                        }
                        EditorGUILayout.EndVertical();
                    }
                }
            }
            EditorGUI.EndProperty();
        }
    }

    // Draws with EditorGUILayout after the field, so it only supports single (non-array) fields.
    public abstract class EZNestedPropertyDrawer : PropertyDrawer
    {
        protected SerializedObject serializedObject;

        protected abstract void GetSerializedProperties();
        protected abstract void OnNestedEditorGUI(Rect position, SerializedProperty property, GUIContent label);

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            EditorGUI.BeginProperty(position, label, property);
            if (property.hasMultipleDifferentValues)
            {
                EditorGUI.PropertyField(position, property, label);
            }
            else
            {
                EditorGUI.PropertyField(position, property, label, true);
                // Compare with the current reference every time, so changes from Undo, prefab revert or scripts are picked up
                Object target = property.objectReferenceValue;
                if (target == null)
                {
                    serializedObject = null;
                }
                else if (serializedObject == null || serializedObject.targetObject != target)
                {
                    serializedObject = new SerializedObject(target);
                    GetSerializedProperties();
                }
                if (serializedObject != null)
                {
                    property.isExpanded = EditorGUI.Foldout(new Rect(position) { width = 0 }, property.isExpanded, GUIContent.none, false);
                    if (property.isExpanded)
                    {
                        serializedObject.Update();
                        EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                        OnNestedEditorGUI(position, property, label);
                        EditorGUILayout.EndVertical();
                        serializedObject.ApplyModifiedProperties();
                    }
                }
            }
            EditorGUI.EndProperty();
        }
    }
}
