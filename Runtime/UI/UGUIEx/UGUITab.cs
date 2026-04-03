using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace GameFramework.UGUIEx
{
    [RequireComponent(typeof(Button))]
    public class UGUITab : MonoBehaviour
    {
        public GameObject obj_deselect;
        public GameObject obj_select;
        public UGUITabGroup group;

        public int intParam;
        public float floatParam;
        public string stringParam;
        public Object objectParam;

        private Action<bool> onChange;
        private Action onClick;

        [SerializeField]
        private bool isSelect;
        [SerializeField]
        private Text[] txt_names;

        public bool isOn
        {
            get { return isSelect; }
            set
            {
                if (group != null)
                    group.SetTabOn(value, this);
                else
                    SetSelect(value);
            }
        }

        public List<GameObject> selectShowObj;
        public List<GameObject> unselectShowObj;

        private void Awake()
        {
            Button btn = GetComponent<Button>();
            btn.onClick.AddListener(OnClick);
        }

        private void OnClick()
        {
            onClick?.Invoke();
            isOn = !isSelect;          
        }

        public void SetSelect(bool b)
        {
            if (obj_deselect)
                obj_deselect.SetActive(!b);
            if (obj_select)
                obj_select.SetActive(b);
            if (selectShowObj != null)
            {
                foreach (GameObject obj in selectShowObj)
                {
                    if (obj)
                        obj.SetActive(b);
                }
            }
            if (unselectShowObj != null)
            {
                foreach (GameObject obj in unselectShowObj)
                {
                    if (obj)
                        obj.SetActive(!b);
                }
            }

            isSelect = b;
            onChange?.Invoke(b);
        }

        public void SetOnMute(bool b)
        {
            var temp = onChange;
            onChange = null;
            isOn = b;
            onChange = temp;
        }

        public void OnChangeValue(Action<bool> func)
        {
            onChange = func;
        }

        public void SetName(string name)
        {
            if (txt_names != null)
            {
                foreach (var v in txt_names)
                {
                    v.text = name;
                }
            }
        }

        public void SetClickEvent(Action action)
        {
            onClick = action;   
        }

        private void OnDestroy()
        {
            onChange = null;
        }
    }
}