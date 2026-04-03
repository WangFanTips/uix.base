using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace GameFramework
{
    public class InputManager : SingletonBehaviour<InputManager>
    {
        [HideInInspector] public int ScreenWidth { get; private set; }
        [HideInInspector] public int ScreenHeight { get; private set; }
        [HideInInspector] public int clickMaxDistance = 10;

        private List<InputComponent> inputList;
        private List<Type> regInputList;

        protected override void Init()
        {
            ScreenWidth = Screen.width;
            ScreenHeight = Screen.height;
            inputList = new List<InputComponent>();
            regInputList = new List<Type>();
        }

        private InputComponent GetInputHandleByType(Type t)
        {
            var atts = t.GetCustomAttributes(false);
            foreach (var att in atts)
            {
                if (att is InputHandleBinding)
                {
                    InputHandleBinding inputHandleBinding = att as InputHandleBinding;
                    Type comType = inputHandleBinding.comType;
                    int index = regInputList.IndexOf(comType);
                    if (index == -1)
                    {
                        var com = comType.Assembly.CreateInstance(comType.FullName) as InputComponent;
                        if (com != null)
                        {
                            inputList.Add(com);
                            regInputList.Add(comType);
                            return com;
                        }
                    }
                    else
                    {
                        return inputList[index];
                    }
                    break;
                }
            }

            return null;
        }

        public void RegHandle(IInputHandle handle)
        {
            var ts = handle.GetType().GetInterfaces();
            foreach (var t in ts)
            {
                var com = GetInputHandleByType(t);
                if (com != null)
                {
                    com.RegHandle(handle);
                }
            }
        }

        public void RemoveHandle(IInputHandle handle)
        {
            var ts = handle.GetType().GetInterfaces();
            foreach (var t in ts)
            {
                var com = GetInputHandleByType(t);
                if (com != null)
                {
                    com.RemoveHandle(handle);
                }
            }
        }

        private void Update()
        {
            if (inputList == null) return;
            foreach (var v in inputList)
            { 
                v.Update();
            }
        }
    }
}
