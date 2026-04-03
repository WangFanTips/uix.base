using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.UI;
using System.Collections.Generic;
using GameFramework.UGUIEx;

namespace GameEditor.UGUIEx
{
    [CanEditMultipleObjects]
    [CustomEditor(typeof(UButton), true)]
    public class UButtonEditor : ButtonEditor
    {
        //private SerializedProperty dataProperty;
        private static bool isOpen = false;

        private UButton button;
        private SerializedProperty dataProperty;
        private SerializedProperty buttonGroup;
        private SerializedProperty isPenetrationNext;
        private SerializedProperty isHoldClickEvent;

        private Dictionary<UButtonGroup.ParamType, SerializedProperty> paramMap;
        private GUIContent defContent;
        private GUIContent groupContent;


        protected override void OnEnable()
        {
            base.OnEnable();
            dataProperty = serializedObject.FindProperty("graphicDataList");
            buttonGroup = serializedObject.FindProperty("buttonGroup");
            isPenetrationNext = serializedObject.FindProperty("isPenetrationNext");
            isHoldClickEvent = serializedObject.FindProperty("isHoldClickEvent");

            paramMap = new Dictionary<UButtonGroup.ParamType, SerializedProperty>();
            paramMap.Add(UButtonGroup.ParamType.Int, serializedObject.FindProperty("intParam"));
            paramMap.Add(UButtonGroup.ParamType.String, serializedObject.FindProperty("stringParam"));
            paramMap.Add(UButtonGroup.ParamType.Object, serializedObject.FindProperty("objParam"));

            button = target as UButton;


            defContent = new GUIContent();
            groupContent = new GUIContent("Group");

            if (button.graphicDataList == null) button.graphicDataList = new List<UButton.GraphicData>();

        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();
            if (button == null) button = target as UButton;

            GUILayout.BeginHorizontal();
            if (button.buttonGroup && button.buttonGroup.clickParamType != UButtonGroup.ParamType.None)
            {

                GUILayout.Label("Group", GUILayout.Width(50));
                EditorGUILayout.PropertyField(buttonGroup, defContent, GUILayout.Width(100));
                if (button.buttonGroup.clickParamType != UButtonGroup.ParamType.Any)
                    EditorGUILayout.PropertyField(paramMap[button.buttonGroup.clickParamType], defContent);
            }
            else
            {
                EditorGUILayout.PropertyField(buttonGroup, groupContent);

            }
            GUILayout.EndHorizontal();

            EditorGUILayout.PropertyField(isPenetrationNext);
            EditorGUILayout.PropertyField(isHoldClickEvent);

            isOpen = EditorGUILayout.BeginFoldoutHeaderGroup(isOpen, "Graphic List");
            if (isOpen)
            {
                EUIContent.DrawHorLine(4);
                int len = dataProperty.arraySize;
                int del = -1;
                for (int i = 0; i < len; i++)
                {
                    var itemProperty = dataProperty.GetArrayElementAtIndex(i);
                    var isShowProperty = itemProperty.FindPropertyRelative("isShowProperty");
                    var transitionProperty = itemProperty.FindPropertyRelative("transition");
                    bool b = isShowProperty.boolValue;
                    GUILayout.BeginHorizontal(EUIContent.Item);
                    if (GUILayout.Button(b ? EUIContent.INFoldoutOn.image : EUIContent.INFoldoutAct.image, EUIContent.IconStyle, GUILayout.Width(16), GUILayout.Height(16)))
                        isShowProperty.boolValue = !b;
                    GUILayout.Label($"{i + 1}.", GUILayout.Width(15));                   
                    EditorGUILayout.PropertyField(transitionProperty);
                    if (GUILayout.Button(EUIContent.Sub, GUILayout.Width(25)))
                        del = i;
                    GUILayout.EndHorizontal();
                    if (isShowProperty.boolValue)
                    {
                        switch (transitionProperty.enumValueIndex)
                        {
                            case 1: //Color
                                EditorGUILayout.PropertyField(itemProperty.FindPropertyRelative("targetGraphic"));
                                EditorGUILayout.PropertyField(itemProperty.FindPropertyRelative("colors"));
                                break;
                            case 2: // Sprite
                                EditorGUILayout.PropertyField(itemProperty.FindPropertyRelative("targetGraphic"));
                                EditorGUILayout.PropertyField(itemProperty.FindPropertyRelative("spriteState"));
                                break;
                            case 3: //Animation
                                EditorGUILayout.PropertyField(itemProperty.FindPropertyRelative("targetAnim"));
                                EditorGUILayout.PropertyField(itemProperty.FindPropertyRelative("animationTriggers"));
                                break;
                        }
                    }
                    EUIContent.DrawHorLine(2);
                }
                if (del != -1)
                    button.graphicDataList.RemoveAt(del);
                GUILayout.BeginHorizontal(EUIContent.Item1);
                GUILayout.FlexibleSpace();
                if (GUILayout.Button(EUIContent.Add, GUILayout.Width(25)))
                    button.graphicDataList.Add(CreateData());
                if (button.graphicDataList.Count > 0)
                {
                    if (GUILayout.Button(EUIContent.Sub, GUILayout.Width(25)))
                        button.graphicDataList.RemoveAt(button.graphicDataList.Count - 1);
                }

                GUILayout.EndHorizontal();
            }
            EditorGUILayout.EndFoldoutHeaderGroup();
            serializedObject.ApplyModifiedProperties();
        }

        private UButton.GraphicData CreateData()
        {
            UButton.GraphicData graphicData = new UButton.GraphicData();
            graphicData.transition = Selectable.Transition.ColorTint;
            graphicData.colors = new ColorBlock();
            graphicData.colors.colorMultiplier = 1;
            graphicData.colors.normalColor = Color.white;
            graphicData.colors.highlightedColor = Color.white;
            graphicData.colors.pressedColor = new Color(0.7843137f, 0.7843137f, 0.7843137f, 1.0f);
            graphicData.colors.selectedColor = Color.white;
            graphicData.colors.disabledColor = new Color(0.7843137f, 0.7843137f, 0.7843137f, 0.5f);
            graphicData.colors.fadeDuration = 0.1f;

            graphicData.animationTriggers = new AnimationTriggers();
            graphicData.animationTriggers.normalTrigger = "Normal";
            graphicData.animationTriggers.highlightedTrigger = "Highlighted";
            graphicData.animationTriggers.pressedTrigger = "Pressed";
            graphicData.animationTriggers.selectedTrigger = "Selected";
            graphicData.animationTriggers.disabledTrigger = "Disabled";

            return graphicData;
        }
    }
}
