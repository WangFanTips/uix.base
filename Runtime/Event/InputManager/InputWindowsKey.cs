using UnityEngine;

namespace GameFramework
{
    [InputHandleBinding(typeof(InputWindowsDeleteKeyDown))]
    public interface IInputDeleteKeyDown : IInputHandle
    {
        void OnDeleteKeyDown();
    }
    public class InputWindowsDeleteKeyDown : BaseInput<IInputDeleteKeyDown>
    {
        protected override void Handle(IInputDeleteKeyDown t)
        {
            t.OnDeleteKeyDown();
        }

        protected override bool IsKey()
        {
            return Input.GetKeyDown(KeyCode.Delete);
        }
    }

    [InputHandleBinding(typeof(InputWindowsEscapeKeyDown))]
    public interface IInputEscapeKeyDown : IInputHandle
    {
        void OnEscapeKeyDown();
    }
    public class InputWindowsEscapeKeyDown : BaseInput<IInputEscapeKeyDown>
    {
        protected override void Handle(IInputEscapeKeyDown t)
        {
            t.OnEscapeKeyDown();
        }

        protected override bool IsKey()
        {
            return Input.GetKeyDown(KeyCode.Escape);
        }
    }

    [InputHandleBinding(typeof(InputWindowsSpaceKeyDown))]
    public interface IInputSpaceKeyDown : IInputHandle
    {
        void OnSpaceKeyDown();
    }
    public class InputWindowsSpaceKeyDown : BaseInput<IInputSpaceKeyDown>
    {
        protected override void Handle(IInputSpaceKeyDown t)
        {
            t.OnSpaceKeyDown();
        }

        protected override bool IsKey()
        {
            return Input.GetKeyDown(KeyCode.Space);
        }
    }

    [InputHandleBinding(typeof(InputAKeyDown))]
    public interface IInputAKeyDown : IInputHandle
    {
        void OnAKeyDown();
    }
    public class InputAKeyDown : BaseInput<IInputAKeyDown>
    {
        protected override void Handle(IInputAKeyDown t)
        {
            t.OnAKeyDown();
        }

        protected override bool IsKey()
        {
            return Input.GetKeyDown(KeyCode.A);
        }
    }

    [InputHandleBinding(typeof(InputWKeyDown))]
    public interface IInputWKeyDown : IInputHandle
    {
        void OnWKeyDown();
    }
    public class InputWKeyDown : BaseInput<IInputWKeyDown>
    {
        protected override void Handle(IInputWKeyDown t)
        {
            t.OnWKeyDown();
        }

        protected override bool IsKey()
        {
            return Input.GetKeyDown(KeyCode.W);
        }
    }

    [InputHandleBinding(typeof(InputSKeyDown))]
    public interface IInputSKeyDown : IInputHandle
    {
        void OnSKeyDown();
    }
    public class InputSKeyDown : BaseInput<IInputSKeyDown>
    {
        protected override void Handle(IInputSKeyDown t)
        {
            t.OnSKeyDown();
        }

        protected override bool IsKey()
        {
            return Input.GetKeyDown(KeyCode.S);
        }
    }

    [InputHandleBinding(typeof(InputDKeyDown))]
    public interface IInputDKeyDown : IInputHandle
    {
        void OnDKeyDown();
    }
    public class InputDKeyDown : BaseInput<IInputDKeyDown>
    {
        protected override void Handle(IInputDKeyDown t)
        {
            t.OnDKeyDown();
        }

        protected override bool IsKey()
        {
            return Input.GetKeyDown(KeyCode.D);
        }
    }

    [InputHandleBinding(typeof(InputQKeyDown))]
    public interface IInputQKeyDown : IInputHandle
    {
        void OnQKeyDown();
    }
    public class InputQKeyDown : BaseInput<IInputQKeyDown>
    {
        protected override void Handle(IInputQKeyDown t)
        {
            t.OnQKeyDown();
        }

        protected override bool IsKey()
        {
            return Input.GetKeyDown(KeyCode.Q);
        }
    }

    [InputHandleBinding(typeof(InputEKeyDown))]
    public interface IInputEKeyDown : IInputHandle
    {
        void OnEKeyDown();
    }
    public class InputEKeyDown : BaseInput<IInputEKeyDown>
    {
        protected override void Handle(IInputEKeyDown t)
        {
            t.OnEKeyDown();
        }

        protected override bool IsKey()
        {
            return Input.GetKeyDown(KeyCode.E);
        }
    }

    [InputHandleBinding(typeof(InputZKeyDown))]
    public interface IInputZKeyDown : IInputHandle
    {
        void OnZKeyDown();
    }
    public class InputZKeyDown : BaseInput<IInputZKeyDown>
    {
        protected override void Handle(IInputZKeyDown t)
        {
            t.OnZKeyDown();
        }

        protected override bool IsKey()
        {
            return Input.GetKeyDown(KeyCode.Z);
        }
    }

    [InputHandleBinding(typeof(InputXKeyDown))]
    public interface IInputXKeyDown : IInputHandle
    {
        void OnXKeyDown();
    }
    public class InputXKeyDown : BaseInput<IInputXKeyDown>
    {
        protected override void Handle(IInputXKeyDown t)
        {
            t.OnXKeyDown();
        }

        protected override bool IsKey()
        {
            return Input.GetKeyDown(KeyCode.X);
        }
    }

    [InputHandleBinding(typeof(InputCKeyDown))]
    public interface IInputCKeyDown : IInputHandle
    {
        void OnCKeyDown();
    }
    public class InputCKeyDown : BaseInput<IInputCKeyDown>
    {
        protected override void Handle(IInputCKeyDown t)
        {
            t.OnCKeyDown();
        }

        protected override bool IsKey()
        {
            return Input.GetKeyDown(KeyCode.C);
        }
    }
}
