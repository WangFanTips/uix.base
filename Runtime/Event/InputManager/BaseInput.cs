using System.Collections.Generic;
using UnityEngine;

namespace GameFramework
{
    public abstract class InputComponent
    {
        public abstract void RegHandle(IInputHandle handle);
        public abstract void RemoveHandle(IInputHandle handle);
        public abstract int HandleCount();
        public abstract void Update();
    }

    public abstract class BaseInput<T> : InputComponent where T : class, IInputHandle
    {
        protected List<T> handles;
        private List<T> tempAdd;
        private List<T> tempRemove;
        private bool isChange = false;
        private bool isHandle = false;
        private int count;


        public BaseInput()
        {
            handles = new List<T>();
            tempAdd = new List<T>();
            tempRemove = new List<T>();
        }

        public override int HandleCount()
        {
            return handles.Count;
        }

        public override void RegHandle(IInputHandle handle)
        {
            T t = handle as T;
            if (t == null) return;
            RegHandle(t);
        }

        public override void RemoveHandle(IInputHandle handle)
        {
            T t = handle as T;
            if (t == null) return;
            RemoveHandle(t);
        }

        private void RegHandle(T handle)
        {
            if (!isHandle)
            {
                handles.Add(handle);
                count = handles.Count;
                return;
            }
            isChange = true;
            tempAdd.Add(handle);
        }

        private void RemoveHandle(T handle)
        {
            if (!isHandle)
            {
                handles.Remove(handle);
                count = handles.Count;
                return;
            }
            isChange = true;
            tempRemove.Add(handle);
        }

        public override void Update()
        {
            if (count == 0) return;
            if (IsKey())
            {
                isHandle = true;
                foreach (var handle in handles)
                {
                    Handle(handle);
                }
                isHandle = false;
            }

            if (isChange)
            {
                isChange = false;
                foreach (var h in tempRemove)
                {
                    handles.Remove(h);
                }
                foreach (var h in tempAdd)
                {
                    handles.Add(h);
                }
                tempRemove.Clear();
                tempAdd.Clear();
                count = handles.Count;
            }

        }

        protected abstract bool IsKey();
        protected abstract void Handle(T t);

        protected static bool IsUseTouch
        {
            get
            {
#if !UNITY_EDITOR && UNITY_WEBGL
               return Input.touchCount > 0;
#endif
                return Application.isMobilePlatform;
            }
        }
    }
}
