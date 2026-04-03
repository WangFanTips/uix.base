

using GameFramework.UGUIEx;
using UnityEditor;

namespace GameEditor.UGUIEx
{
    [CanEditMultipleObjects]
    [CustomEditor(typeof(AtlasImage), true)]
    public class AtlasImageInspector : PivotImageInspector
    {
        private SerializedProperty nativeSizeProperty;
        private SerializedProperty atlasProperty;
        protected override void OnEnable()
        {
            base.OnEnable();         
            nativeSizeProperty = serializedObject.FindProperty("nativeSize");
            atlasProperty = serializedObject.FindProperty("atlas");
        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            EditorGUILayout.PropertyField(nativeSizeProperty);
            EditorGUILayout.PropertyField(atlasProperty);
            serializedObject.ApplyModifiedProperties();

        }

    }
}
