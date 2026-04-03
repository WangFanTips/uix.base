using UnityEngine;

namespace GameFramework.Com
{
    public interface IBehaviourCom { }

    public interface IDisableCom : IBehaviourCom
    {
        void OnDisable();
    }

    public interface IEnableCom : IBehaviourCom
    {
        void OnEnable();
    }

    public interface IDestroyCom : IBehaviourCom
    {
        void OnDestroy();
    }

    public interface IApplicationFocusCom : IBehaviourCom
    {
        void OnApplicationFocus(bool focus);
    }

    public interface IApplicationPauseCom : IBehaviourCom
    {
        void OnApplicationPause(bool pause);
    }

    public class BehaviourCom : MonoBehaviour
    {
        private IBehaviourCom com;

        public static void Reg(IBehaviourCom com, GameObject go)
        {
            if (!go) return;
            var c= go.AddComponent<BehaviourCom>();
            c.com = com;

        }

        private void OnDisable()
        {
            (com as IDisableCom)?.OnDisable();
        }

        private void OnEnable()
        {
            (com as IEnableCom)?.OnEnable();
        }

        private void OnDestroy()
        {
            (com as IDestroyCom)?.OnDestroy();
        }

        private void OnApplicationFocus(bool focus)
        {
            (com as IApplicationFocusCom)?.OnApplicationFocus(focus);
        }

        private void OnApplicationPause(bool pause)
        {
            (com as IApplicationPauseCom)?.OnApplicationPause(pause);
        }

    }
}
