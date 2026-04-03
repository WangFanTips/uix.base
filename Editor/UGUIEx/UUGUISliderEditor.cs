using UnityEditor;
using UnityEditor.UI;
using GameFramework.UGUIEx;

namespace GameEditor.UGUIEx
{
    [CanEditMultipleObjects]
    [CustomEditor(typeof(UUGUISlider), true)]
    public class UUGUISliderEditor:SliderEditor
    {
        SerializedProperty txt;
        SerializedProperty start;
        SerializedProperty end;
        SerializedProperty format;
        static bool isOpen;
        protected override void OnEnable()
        {
            base.OnEnable();
            txt = serializedObject.FindProperty("txt_desc");
            start = serializedObject.FindProperty("start");
            end = serializedObject.FindProperty("end");
            format = serializedObject.FindProperty("format");
        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();
            isOpen = EditorGUILayout.BeginFoldoutHeaderGroup(isOpen, "Text");
            if (isOpen)
            {
                EditorGUILayout.PropertyField(txt);
                EditorGUILayout.PropertyField(start);
                EditorGUILayout.PropertyField(end);
                EditorGUILayout.PropertyField(format);
                EditorGUILayout.EndFoldoutHeaderGroup();
            }
            serializedObject.ApplyModifiedProperties();

        }
    }
}
