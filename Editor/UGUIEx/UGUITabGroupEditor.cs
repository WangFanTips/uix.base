using UnityEngine;
using UnityEditor;
using GameFramework.UGUIEx;

namespace GameEditor.UGUIEx
{
    [CustomEditor(typeof(UGUITabGroup))]
    public class UGUITabGroupEditor : Editor
    {
        private UGUITabGroup group;

        private SerializedProperty IsMultiple;
        private SerializedProperty isStartNotify;
        private SerializedProperty paramType;
        private SerializedProperty childTab;

        private static bool isOpenList = false;

        private GUIStyle itemStyle1;
        private GUIStyle itemStyle2;
        private GUIStyle addButtonStyle;

        private void InitStyle()
        {
            float c = 0.27f;
            var tex = EUIContent.CreateTexture(new Color(c, c, c, 1));
            itemStyle1 = new GUIStyle();
            itemStyle1.normal = new GUIStyleState { background = tex };
            c = 0.32f;
            tex = EUIContent.CreateTexture(new Color(c, c, c, 1));
            itemStyle2 = new GUIStyle();
            itemStyle2.normal = new GUIStyleState { background = tex };

            tex = EUIContent.CreateTexture(new Color(0.4f, 0.2f, 0.2f, 1));

            c = 0.4f;
            tex = EUIContent.CreateTexture(new Color(c, c, c, 1));

            c = 0.8f;
            addButtonStyle = new GUIStyle
            {
                alignment = TextAnchor.MiddleCenter,
                normal = new GUIStyleState { textColor = new Color(c, c, c, 1) },
                active = new GUIStyleState { background = tex },
                fontSize = 20
            };
        }

        private void OnEnable()
        {
            IsMultiple = serializedObject.FindProperty("IsMultiple");
            isStartNotify = serializedObject.FindProperty("isStartNotify");
            paramType = serializedObject.FindProperty("paramType");
            childTab = serializedObject.FindProperty("childTab");
            group = target as UGUITabGroup;

            if (group.IsMultiple && group.tabs != null)
            {
                bool isSetOn =false;
                foreach (var v in group.tabs)
                {
                    if (isSetOn && v.isOn)
                    {
                        v.SetSelect(false);
                        EditorUtility.SetDirty(v);
                    }
                    if (!isSetOn && v.isOn) isSetOn = true;
                }

            }

            InitStyle();
        }

        public override void OnInspectorGUI()
        {
            EditorGUILayout.PropertyField(isStartNotify);
            EditorGUI.BeginChangeCheck();
            EditorGUILayout.PropertyField(IsMultiple);
            if (EditorGUI.EndChangeCheck()) group.OnChangeValidate();
            EditorGUILayout.PropertyField(paramType);
            EditorGUILayout.PropertyField(childTab);
            isOpenList = EditorGUILayout.BeginFoldoutHeaderGroup(isOpenList, "Tab List");
            if (isOpenList) DrawItemList();
            EditorGUILayout.EndFoldoutHeaderGroup();

            serializedObject.ApplyModifiedProperties();
        }

        private void DrawItemList()
        {
            if (group.tabs == null) group.tabs = new();
            int len = group.tabs.Count;
            int delIndex = -1;
            bool tabModify=false;
            for (int i = 0; i < group.tabs.Count; i++)
            {

                if (DrawItem(i,out bool isModify)) delIndex = i;
                if(isModify) tabModify = true;
            }

            if (tabModify)
            {
                foreach (var v in group.tabs)
                {
                  if(v) EditorUtility.SetDirty(v);
                }
            }

            if (delIndex != -1)
            {
                var tab = group.tabs[delIndex];
                group.tabs.RemoveAt(delIndex);
                if (tab)
                {
                    tab.group = null;
                    EditorUtility.SetDirty(tab);
                    group.OnChangeValidate();
                }
            }

            var style = len % 2 == 0 ? itemStyle2 : itemStyle1;
            addButtonStyle.normal.background = style.normal.background;
            GUILayout.Label("", addButtonStyle, GUILayout.Height(10));
            if (GUILayout.Button("+", addButtonStyle, GUILayout.Width(45))) group.tabs.Add(null);

        }

        private bool DrawItem(int index,out bool isModify)
        {
            var style = index % 2 == 0 ? itemStyle2 : itemStyle1;
            GUILayout.BeginHorizontal(style);
            var tab = ObjFiled<UGUITab>($"{index + 1}.", group.tabs[index]);
            isModify = false;
            if (tab != group.tabs[index])
            {
                var temp = group.tabs[index];
                group.tabs[index] = tab;
                if (tab != null)
                {
                    tab.group = group;
                    isModify = true;
                }
                if (temp)
                {
                    temp.group = null;
                    EditorUtility.SetDirty(temp);
                }

            }
            if (tab)
            {
                var b = BoolFiled(tab.isOn);
                if (b != tab.isOn)
                {
                    group.SetTabOn(b, tab);
                    isModify = true;
                }

                switch (group.paramType)
                {
                    case UGUITabGroup.ParamType.Int:
                        var v = IntFiled("Int", tab.intParam);
                        if (v != tab.intParam)
                        {
                            isModify = true;
                            tab.intParam = v;
                        }
                        break;
                    case UGUITabGroup.ParamType.Float:
                        var f = FloatFiled("Float", tab.floatParam);
                        if (f != tab.intParam)
                        {
                            isModify = true;
                            tab.floatParam = f;
                        }
                        break;
                    case UGUITabGroup.ParamType.String:
                        var s = StringFiled("Str", tab.stringParam);
                        if (s != tab.stringParam)
                        {
                            isModify = true;
                            tab.stringParam = s;
                        }
                        break;
                    case UGUITabGroup.ParamType.Object:
                        var o = ObjectFiled("Obj", tab.objectParam);
                        if (o != tab.objectParam)
                        {
                            isModify = true;
                            tab.objectParam = o;
                        }
                        break;
                }

                //if (isModify)
                //{
                //    EditorUtility.SetDirty(tab);
                //    group.OnChangeValidate();
                //}
            }
            addButtonStyle.normal.background = style.normal.background;
            bool isDel = GUILayout.Button("-", addButtonStyle, GUILayout.Width(20));
            GUILayout.EndHorizontal();
            return isDel;
        }


        private T ObjFiled<T>(string name, Object obj) where T : Object
        {
            GUILayout.Label(name, GUILayout.Width(35));
            obj = EditorGUILayout.ObjectField(obj, typeof(T), true);
            return obj as T;
        }

        private int IntFiled(string name, int v)
        {
            GUILayout.Label(name, GUILayout.Width(35));
            v = EditorGUILayout.IntField(v, GUILayout.Width(60));
            return v;
        }
        private float FloatFiled(string name, float v)
        {
            GUILayout.Label(name, GUILayout.Width(35));
            v = EditorGUILayout.FloatField(v, GUILayout.Width(60));
            return v;
        }

        private string StringFiled(string name, string v)
        {
            GUILayout.Label(name, GUILayout.Width(35));
            v = EditorGUILayout.TextField(v, GUILayout.Width(60));
            return v;
        }

        private Object ObjectFiled(string name, Object v)
        {
            GUILayout.Label(name, GUILayout.Width(35));
            v = EditorGUILayout.ObjectField(v, typeof(Object), true, GUILayout.Width(100));
            return v;
        }

        private bool BoolFiled(bool v)
        {
            v = EditorGUILayout.Toggle(v, GUILayout.Width(30));
            return v;
        }
    }
}