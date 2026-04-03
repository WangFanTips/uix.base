

namespace GameFramework
{
    public interface IObjCom
    {

    }

    public interface IUpdate : IObjCom
    {
        void Update();
    }

    public interface IFixedUpdate : IObjCom
    {
        void FixedUpdate();
    }

    public interface ILateUpdate : IObjCom
    {
        void LateUpdate();
    }

    public interface IOnEnable : IObjCom
    {
        void OnEnable();
    }

    public interface IOnDisable : IObjCom
    {
        void OnDisable();
    }

    public interface IOnDestroy : IObjCom
    {
        void OnDestroy();
    }
}
