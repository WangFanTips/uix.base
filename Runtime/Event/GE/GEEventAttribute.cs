using System;

namespace GameFramework
{
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
    public class GEEventAttribute : Attribute
    {
        public int id { get; protected set; }
        public Type[] paramArr;

        public virtual void Clear()
        {
            paramArr = null;
        }
    }
}
