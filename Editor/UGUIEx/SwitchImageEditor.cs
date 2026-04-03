using UnityEngine;
using UnityEditor;
using UnityEditor.UI;
using GameFramework.UGUIEx;

namespace GameEditor.UGUIEx
{
    [CanEditMultipleObjects]
    [CustomEditor(typeof(SwitchImage), true)]
    public class SwitchImageEditor : PivotImageInspector
    {
        private static bool isOpen = false;
        private SerializedProperty spriteProperty;
        private SerializedProperty nativeSizeProperty;

        protected override void OnEnable()
        {
            base.OnEnable();
            spriteProperty = serializedObject.FindProperty("spriteDataList");
            nativeSizeProperty = serializedObject.FindProperty("nativeSize");
        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            GUILayout.BeginHorizontal();
            GUILayout.Space(-15);
            if (GUILayout.Button(isOpen ? EUIContent.INFoldoutOn.image : EUIContent.INFoldoutAct.image, EUIContent.IconStyle, GUILayout.Width(16), GUILayout.Height(16)))
                isOpen = !isOpen;
            GUILayout.Space(-2);
            if (GUILayout.Button("Sprites", EUIContent.TextStyle, GUILayout.Width(100))) isOpen = !isOpen;
            GUILayout.EndHorizontal();

            if (!isOpen) return;
            GUILayout.BeginHorizontal();
            GUILayout.Space(20);
            GUILayout.BeginVertical();
            EditorGUILayout.PropertyField(nativeSizeProperty);
            EditorGUILayout.PropertyField(spriteProperty);
            GUILayout.EndVertical();
            GUILayout.EndHorizontal();
            serializedObject.ApplyModifiedProperties();

        }
    }
}
