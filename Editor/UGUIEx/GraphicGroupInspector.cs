using GameFramework.UGUIEx;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace GameEditor.UGUIEx
{
    [CustomEditor(typeof(GraphicGroup))]
    public class GraphicGroupInspector : Editor
    {
        private static bool isKeyListOpen = false;
        private static bool isTransitionListOpen = false;
        private SerializedProperty keyList;
        private SerializedProperty transitionList;
        private int keyDataLen;
        private int transitionListLen;

        private void OnEnable()
        {
            keyList = serializedObject.FindProperty("keyList");
            keyDataLen = keyList.arraySize;

            transitionList = serializedObject.FindProperty("transitionList");
            transitionListLen = transitionList.arraySize;
        }

        public override void OnInspectorGUI()
        {
            DrawKeyData();
            if (keyDataLen > 0) DrawTransitionList();
            serializedObject.ApplyModifiedProperties();
        }

        private void DrawKeyData()
        {
            isKeyListOpen = EditorGUILayout.BeginFoldoutHeaderGroup(isKeyListOpen, "Key List");
            EditorGUILayout.EndFoldoutHeaderGroup();
            if (!isKeyListOpen) return;
            int delIndex = -1;
            for (int i = 0; i < keyDataLen; i++)
            {
                SerializedProperty keyData = keyList.GetArrayElementAtIndex(i);
                GUILayout.BeginHorizontal(i % 2 == 0 ? EUIContent.Item : EUIContent.Item1);
                GUILayout.Label("Name:", GUILayout.Width(45));
                EditorGUILayout.PropertyField(keyData.FindPropertyRelative("name"), GUIContent.none);
                GUILayout.Label("Key:", GUILayout.Width(35));
                EditorGUILayout.PropertyField(keyData.FindPropertyRelative("key"), GUIContent.none);
                if (GUILayout.Button("Set", GUILayout.Width(35)))
                    (target as GraphicGroup)?.Switch(keyData.FindPropertyRelative("key").intValue);
                if (GUILayout.Button("-", GUILayout.Width(25))) delIndex = i;
                GUILayout.EndHorizontal();
            }

            if (delIndex != -1)
            {
                keyList.DeleteArrayElementAtIndex(delIndex);
                keyDataLen--;
            }
            EUIContent.DrawHorLine(1);
            GUILayout.BeginHorizontal(EUIContent.Item);
            GUILayout.FlexibleSpace();
            if (GUILayout.Button("+", GUILayout.Width(25)))
            {
                keyList.InsertArrayElementAtIndex(keyDataLen);
                keyDataLen++;
            }
            GUILayout.EndHorizontal();
            EUIContent.DrawHorLine(2);
        }

        private void DrawTransitionList()
        {
            isTransitionListOpen = EditorGUILayout.BeginFoldoutHeaderGroup(isTransitionListOpen, "Transition List");
            EditorGUILayout.EndFoldoutHeaderGroup();
            if (!isTransitionListOpen) return;

            int delIndex = -1;
            for (int i = 0; i < transitionListLen; i++)
            {
                SerializedProperty transitionData = transitionList.GetArrayElementAtIndex(i);
                GUILayout.BeginVertical(i % 2 == 0 ? EUIContent.Item : EUIContent.Item1);

                GUILayout.BeginHorizontal();

                var isShowProperty = transitionData.FindPropertyRelative("isShowProperty");
                if (isShowProperty.boolValue)
                {
                    if (GUILayout.Button(EUIContent.INFoldoutOn.image, EUIContent.IconStyle, GUILayout.Width(16), GUILayout.Height(16))) isShowProperty.boolValue = false;
                }
                else
                {
                   if(GUILayout.Button(EUIContent.INFoldoutAct.image, EUIContent.IconStyle, GUILayout.Width(16), GUILayout.Height(16))) isShowProperty.boolValue = true;
                }

                GUILayout.Label($"{i + 1}.Target", EUIContent.GreenTextStyle, GUILayout.Width(100));
                var targetGraphic = transitionData.FindPropertyRelative("targetGraphic");
                EditorGUILayout.PropertyField(targetGraphic, GUIContent.none);
                if (GUILayout.Button("-", GUILayout.Width(25))) delIndex = i;

                GUILayout.EndHorizontal();

                if (isShowProperty.boolValue)
                    DrawGraphicList(transitionData.FindPropertyRelative("graphicDatas"), targetGraphic);


                GUILayout.EndVertical();

                EUIContent.DrawHorLine(2);
            }

            if (delIndex != -1)
            {
                transitionList.DeleteArrayElementAtIndex(delIndex);
                transitionListLen--;
            }


            GUILayout.BeginHorizontal(EUIContent.Item);
            GUILayout.FlexibleSpace();
            if (GUILayout.Button("+", GUILayout.Width(25)))
            {
                transitionList.InsertArrayElementAtIndex(transitionListLen);
                transitionListLen++;
            }
            GUILayout.EndHorizontal();
        }

        private void DrawGraphicList(SerializedProperty graphicDataList, SerializedProperty targetGraphic)
        {
            int len = graphicDataList.arraySize;
            int dt = len - keyDataLen;
            if (dt > 0)
            {
                for (int i = 0; i < dt; i++)
                {
                    len--;
                    graphicDataList.DeleteArrayElementAtIndex(len);
                }
            }
            else if (dt < 0)
            {
                for (int i = 0; i < -dt; i++)
                {
                    graphicDataList.InsertArrayElementAtIndex(len);
                    len++;
                }
            }
            EUIContent.DrawHorLine(1);
            for (int i = 0; i < keyDataLen; i++)
            {
                SerializedProperty keyData = keyList.GetArrayElementAtIndex(i);
                var graphicData = graphicDataList.GetArrayElementAtIndex(i);

                GUILayout.BeginHorizontal();

                GUILayout.Label(keyData.FindPropertyRelative("name").stringValue, GUILayout.Width(100));
                var transition = graphicData.FindPropertyRelative("transition");
                EditorGUILayout.PropertyField(transition, GUIContent.none);
                GUILayout.EndHorizontal();

                var type = transition.enumValueIndex;
                string fieldName = string.Empty; ;
                switch (type)
                {
                    case 1:
                        fieldName = "color";
                        break;
                    case 2:
                        fieldName = "sprite";
                        break;
                    case 3:
                        fieldName = "texture";
                        break;
                    case 4:
                        fieldName = "animationName";
                        break;
                    case 5:
                        fieldName = "graphicGroup";
                        break;
                }
                if (!string.IsNullOrEmpty(fieldName))
                {
                    GUILayout.BeginHorizontal();
                    GUILayout.Space(110);
                    EditorGUILayout.PropertyField(graphicData.FindPropertyRelative(fieldName), GUIContent.none);
                    if (type == 1)
                    {
                        if (GUILayout.Button("Set", GUILayout.Width(35)))
                        {
                            if (targetGraphic.objectReferenceValue)
                            {
                                Graphic graphic = targetGraphic.objectReferenceValue as Graphic;
                                if (graphic)
                                    graphicData.FindPropertyRelative(fieldName).colorValue = graphic.color;
                            }
                        }
                    }
                    else if (type == 5)
                    {
                        EditorGUILayout.PropertyField(graphicData.FindPropertyRelative("graphicGroupKey"), GUIContent.none, GUILayout.Width(45));
                    }
                    GUILayout.EndHorizontal();
                }

                EUIContent.DrawHorLine(1);
            }
        }
    }
}