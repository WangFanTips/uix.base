using System;
using UnityEngine;

namespace GameFramework.UGUIEx
{
    public class UButtonGroup : MonoBehaviour
    {
        public enum ParamType
        {
            None,
            Int,
            String,
            Object,
            Any,
        }

        public ParamType clickParamType = ParamType.None;
        private Action<UButton> action;

        public void AddButton(UButton button)
        {
            button.onClick.AddListener(() =>
            {
                Call(button);
            });
        }

        public void RemoveButton(UButton button)
        {
            button.onClick.RemoveAllListeners();
        }

        private void Call(UButton button)
        {
            this.action?.Invoke(button);
        }

        public void OnClick(Action<UButton> action)
        {
            this.action = action;
        }
    }
}
