using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameFramework.UGUIEx
{
    public class UGUITabGroup : MonoBehaviour
    {
        public enum ParamType
        {
            None,
            Int,
            Float,
            String,
            Object
        }

        public List<UGUITab> tabs;
        public ParamType paramType = ParamType.None;
        [SerializeField]
        private bool isStartNotify;
        public bool IsMultiple;
        private Action<UGUITab> onChanged;
        [SerializeField]
        private UGUITab childTab;

        public UGUITab curSelect { get; private set; }

        private void Start()
        {
            if (isStartNotify)
            {
                foreach (var tab in tabs)
                {
                    if (tab.isOn)
                    {
                        onChanged?.Invoke(tab);
                        curSelect = tab;
                        break;
                    }
                }
            }
        }

        public bool SetTabOn(bool b, UGUITab tab)
        {
            if (IsMultiple)
            {
                tab.SetSelect(b);
                onChanged?.Invoke(tab);
                return true;
            }
            else
            {
                if (b && !tab.isOn)
                {
                    foreach (var v in tabs)
                    {
                        if (v.isOn && v != tab)
                            v.SetSelect(false);

                    }
                    tab.SetSelect(true);
                    onChanged?.Invoke(tab);
                    curSelect = tab;
                }
            }
            return false;
        }

        public void OnChanged(Action<UGUITab> onChanged)
        {
            this.onChanged = onChanged;
        }

        public bool SetOnInInt(int param, bool isMute = false)
        {
            for (int i = 0; i < tabs.Count; i++)
            {
                if (tabs[i].intParam == param) return Select(i, isMute);
            }
            return false;
        }

        public bool SetOnInFloat(float param, bool isMute = false)
        {
            for (int i = 0; i < tabs.Count; i++)
            {
                if (tabs[i].floatParam == param) return Select(i, isMute);
            }
            return false;
        }

        public bool SetOnInString(string param, bool isMute = false)
        {
            for (int i = 0; i < tabs.Count; i++)
            {
                if (tabs[i].stringParam == param) return Select(i, isMute);
            }
            return false;
        }

        public bool SetOnInObject(UnityEngine.Object param, bool isMute = false)
        {
            for (int i = 0; i < tabs.Count; i++)
            {
                if (tabs[i].objectParam == param) return Select(i, isMute);
            }
            return false;
        }

        public UGUITab CreateTab(object param = null)
        {
            if (!childTab) return null;
            var tab = Instantiate(childTab, childTab.transform.parent);
            if (param != null)
            {
                switch (paramType)
                {
                    case ParamType.Int:
                        tab.intParam = (int)param;
                        break;
                    case ParamType.Float:
                        tab.floatParam = (float)param;
                        break;
                    case ParamType.String:
                        tab.stringParam = (string)param;
                        break;
                    case ParamType.Object:
                        tab.objectParam = (UnityEngine.Object)param;
                        break;
                }
            }
            tab.gameObject.SetActive(true);
            tab.isOn = false;
            tabs.Add(tab);
            tab.group = this;
            return tab;
        }

        public bool Select(int i, bool isMute = false)
        {
            if (tabs == null) return false;
            if (tabs.Count > i && tabs[i])
            {
                if (isMute)
                {
                    var temp = onChanged;
                    onChanged = null;
                    tabs[i].SetOnMute(true);
                    onChanged= temp;
                }
                else
                {
                    tabs[i].isOn = true;
                }
            }
            return true;
        }

#if UNITY_EDITOR
        public void OnChangeValidate()
        {
            //if (tabs == null|| curSelect==null) return;
            //bool b = false;
            //bool isOn = false;
            //foreach (var v in tabs)
            //{
            //    if (!v) continue;
            //    if (curSelect == v)
            //        b = true;
            //    if (isOn)
            //    {
            //        if (v.isOn && !IsMultiple)
            //        {
            //            v.SetSelect(false);
            //        }
            //    }
            //    else if (v.isOn) isOn = true;
            //}
            //if (!b)
            //    curSelect.group = null;
        }
#endif
    }
}