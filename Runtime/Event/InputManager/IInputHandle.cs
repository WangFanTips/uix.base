

using System;

namespace GameFramework
{
    public interface IInputHandle
    {

    }

    public class InputHandleBinding : Attribute
    {
        public Type comType;
        public InputHandleBinding(Type component) { comType = component; }
    }
}
