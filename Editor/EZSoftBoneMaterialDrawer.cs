/* Author:          ezhex1991@outlook.com
 * CreateTime:      2019-07-24 10:59:33
 * Organization:    #ORGANIZATION#
 * Description:     Draws EZSoftBoneMaterial properties and protects the default material.
 */
using UnityEditor;
using UnityEngine;

namespace EZhex1991.EZSoftBone
{
    [CustomPropertyDrawer(typeof(EZSoftBoneMaterial))]
    public class EZSoftBoneMaterialDrawer : EZNestedPropertyDrawer
    {
        private SerializedProperty m_Damping;
        private SerializedProperty m_Stiffness;
        private SerializedProperty m_Resistance;
        private SerializedProperty m_Slackness;
        private SerializedProperty m_DampingCurve;
        private SerializedProperty m_StiffnessCurve;
        private SerializedProperty m_ResistanceCurve;
        private SerializedProperty m_SlacknessCurve;

        protected override void GetSerializedProperties()
        {
            m_Damping = serializedObject.FindProperty("m_Damping");
            m_Stiffness = serializedObject.FindProperty("m_Stiffness");
            m_Resistance = serializedObject.FindProperty("m_Resistance");
            m_Slackness = serializedObject.FindProperty("m_Slackness");
            m_DampingCurve = serializedObject.FindProperty("m_DampingCurve");
            m_StiffnessCurve = serializedObject.FindProperty("m_StiffnessCurve");
            m_ResistanceCurve = serializedObject.FindProperty("m_ResistanceCurve");
            m_SlacknessCurve = serializedObject.FindProperty("m_SlacknessCurve");
        }

        protected override void OnNestedEditorGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            using (new EditorGUI.DisabledScope(property.objectReferenceValue == EZSoftBoneMaterial.defaultMaterial))
            {
                EditorGUILayout.PropertyField(m_Damping);
                EditorGUILayout.PropertyField(m_DampingCurve);
                EditorGUILayout.PropertyField(m_Stiffness);
                EditorGUILayout.PropertyField(m_StiffnessCurve);
                EditorGUILayout.PropertyField(m_Resistance);
                EditorGUILayout.PropertyField(m_ResistanceCurve);
                EditorGUILayout.PropertyField(m_Slackness);
                EditorGUILayout.PropertyField(m_SlacknessCurve);
            }
        }
    }
}
