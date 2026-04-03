using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using GameFramework.UGUIEx;

namespace GameEditor.UGUIEx
{
    [CanEditMultipleObjects]
    [CustomEditor(typeof(UGUITab))]
    public class UGUITabEditor : Editor
    {

        protected GUIStyle stepTitleStyle;
        protected GUIStyle buttonStyle;

        private SerializedProperty deselect;
        private SerializedProperty select;
        private SerializedProperty group;
        private SerializedProperty intParam;
        private SerializedProperty floatParam;
        private SerializedProperty objParam;
        private SerializedProperty stringParam;
        private SerializedProperty isOn;
        private SerializedProperty selectShowObj;
        private SerializedProperty unselectShowObj;
        private SerializedProperty txt_name;

        private GUIContent c_deselect;
        private GUIContent c_select;
        private GUIContent c_isOn;

        private UGUITab tab;

        private void OnEnable()
        {
            deselect = serializedObject.FindProperty("obj_deselect");
            select = serializedObject.FindProperty("obj_select");
            group = serializedObject.FindProperty("group");

            intParam = serializedObject.FindProperty("intParam");
            floatParam = serializedObject.FindProperty("floatParam");
            objParam = serializedObject.FindProperty("objectParam");
            stringParam = serializedObject.FindProperty("stringParam");

            isOn = serializedObject.FindProperty("isSelect");
            selectShowObj = serializedObject.FindProperty("selectShowObj");
            unselectShowObj = serializedObject.FindProperty("unselectShowObj");
            txt_name = serializedObject.FindProperty("txt_names");

            c_deselect = new GUIContent("Unselect");
            c_select = new GUIContent("Select");
            c_isOn = new GUIContent("Is On");
            tab = target as UGUITab;

            if (tab.group != null&&!tab.group.tabs.Contains(tab))
            {
                tab.group = null;
                EditorUtility.SetDirty(tab);
            }
        }

        public override void OnInspectorGUI()
        {
            EditorGUILayout.PropertyField(deselect, c_deselect);
            EditorGUILayout.PropertyField(select, c_select);
            //EditorGUILayout.PropertyField(group);
            if (tab.group) DrawParam();
            EditorGUI.BeginChangeCheck();
            EditorGUILayout.PropertyField(isOn, c_isOn);
            if (EditorGUI.EndChangeCheck())
            {
                if (tab.group)
                {
                    if (!tab.group.SetTabOn(isOn.boolValue, tab))
                        isOn.boolValue = !isOn.boolValue;
                    EditorUtility.SetDirty(tab.group);
                }
                else
                    tab.SetOnMute(isOn.boolValue);
            }
            EditorGUILayout.PropertyField(txt_name);
            EditorGUILayout.PropertyField(selectShowObj);
            EditorGUILayout.PropertyField(unselectShowObj);
            serializedObject.ApplyModifiedProperties();
        }

        private void DrawParam()
        {
            switch (tab.group.paramType)
            {
                case UGUITabGroup.ParamType.Float:
                    EditorGUILayout.PropertyField(floatParam);
                    break;
                case UGUITabGroup.ParamType.Int:
                    EditorGUILayout.PropertyField(intParam);
                    break;
                case UGUITabGroup.ParamType.String:
                    EditorGUILayout.PropertyField(stringParam);
                    break;
                case UGUITabGroup.ParamType.Object:
                    EditorGUILayout.PropertyField(objParam);
                    break;
            }
        }
    }
}