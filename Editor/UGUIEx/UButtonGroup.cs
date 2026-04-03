using GameFramework.UGUIEx;
using UnityEditor;
namespace GameEditor.UGUIEx
{
    [CanEditMultipleObjects]
    [CustomEditor(typeof(UButtonGroup), true)]
    public class UButtonGroupEitor:Editor
    {
        private SerializedProperty clickParamType;

        private void OnEnable()
        {
            clickParamType = serializedObject.FindProperty("clickParamType");
        }

        public override void OnInspectorGUI()
        {
            EditorGUILayout.PropertyField(clickParamType);
            serializedObject.ApplyModifiedProperties();
        }

    }
}
