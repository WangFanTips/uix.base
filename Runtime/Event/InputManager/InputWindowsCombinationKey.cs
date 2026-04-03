using UnityEngine;

namespace GameFramework
{
    [InputHandleBinding(typeof(InputWindowsCombinationKey))]
    public interface IInputLeftCtrlAndS : IInputHandle
    {
        void OnCtrlAndSKey();
    }

    [InputHandleBinding(typeof(InputWindowsLeftCtrlLeftShitfAndS))]
    public interface IInputLeftCtrlLeftShitfAndS : IInputHandle
    {
        void OnCtrlShitfAndSKey();
    }

    public class InputWindowsCombinationKey : BaseInput<IInputLeftCtrlAndS>
    {
        protected override void Handle(IInputLeftCtrlAndS t)
        {
            t.OnCtrlAndSKey();
        }

        protected override bool IsKey()
        {
            return Input.GetKey(KeyCode.LeftControl) && Input.GetKeyDown(KeyCode.S)&&!Input.GetKey(KeyCode.LeftShift);
        }
    }

    public class InputWindowsLeftCtrlLeftShitfAndS : BaseInput<IInputLeftCtrlLeftShitfAndS>
    {
        protected override void Handle(IInputLeftCtrlLeftShitfAndS t)
        {
            t.OnCtrlShitfAndSKey();
        }

        protected override bool IsKey()
        {
            return Input.GetKey(KeyCode.LeftControl) && Input.GetKey(KeyCode.LeftShift) && Input.GetKeyDown(KeyCode.S);
        }
    }
}
