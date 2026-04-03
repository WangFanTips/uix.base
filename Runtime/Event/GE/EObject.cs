using System;
using System.Reflection;
using UnityEngine;

namespace GameFramework
{
    [System.Obsolete("使用GEventDynamic")]
    public abstract class BaseEObject
    {
        public int id { get; private set; }
        public int paramCount { get; private set; }

        public void SetId(int id)
        {
            this.id = id;
        }

        public virtual void Set(object target, MethodInfo methodInfo, int paramCount)
        {
            this.paramCount = paramCount;
        }

        protected T GenDelegete<T>(object target, MethodInfo methodInfo) where T : Delegate
        {
            T action = methodInfo.CreateDelegate(typeof(T), methodInfo.IsStatic ? null : target) as T;
            return action;
        }

        protected void ParamNotMatchError(int index)
        {
            Debug.LogError($"参数{index}类型不匹配 id:{id}");
        }

        protected void ParamCountNotMatchError(int curCount)
        {
            Debug.LogError($"参数数量不匹配 传入数量:{curCount}  接收数量:{paramCount}");
        }

        public virtual void Call()
        {
            ParamCountNotMatchError(0);
        }

        public virtual void Call(object param1)
        {
            ParamCountNotMatchError(1);
        }

        public virtual void Call(object param1, object param2)
        {
            ParamCountNotMatchError(2);
        }

        public virtual void Call(object param1, object param2, object param3)
        {
            ParamCountNotMatchError(3);
        }

        public virtual void Call(object param1, object param2, object param3, object param4)
        {
            ParamCountNotMatchError(4);
        }

        public virtual void Call(object param1, object param2, object param3, object param4, object param5)
        {
            ParamCountNotMatchError(5);
        }
    }
    [System.Obsolete("使用GEventDynamic")]
    public class EObject : BaseEObject
    {
        public Action action;
        public override void Set(object target, MethodInfo methodName, int paramCount)
        {
            base.Set(target, methodName, paramCount);
            action = GenDelegete<Action>(target, methodName);
        }

        public override void Call()
        {

            try
            {
                action?.Invoke();
            }
            catch (Exception ex) { Debug.LogError(ex.ToString()); };
        }
    }
    [System.Obsolete("使用GEventDynamic")]
    public class EObject<T> : BaseEObject
    {
        public Action<T> action;

        public override void Set(object target, MethodInfo methodName, int paramCount)
        {
            base.Set(target, methodName, paramCount);
            action = GenDelegete<Action<T>>(target, methodName);
        }

        public override void Call(object param1)
        {
            if (param1 == null) param1 = default(T);
            else if (param1 is not T)
            {
                ParamNotMatchError(1);
                return;
            }

            try
            {
                action?.Invoke((T)param1);
            }
            catch (Exception ex) { Debug.LogError(ex.ToString()); };
        }
    }
    [System.Obsolete("使用GEventDynamic")]
    public class EObject<T1, T2> : BaseEObject
    {
        public Action<T1, T2> action;

        public override void Set(object target, MethodInfo methodName, int paramCount)
        {
            base.Set(target, methodName, paramCount);
            action = GenDelegete<Action<T1, T2>>(target, methodName);
        }

        public override void Call(object param1, object param2)
        {
            if (param1 == null) param1 = default(T1);
            else if (param1 is not T1)
            {
                ParamNotMatchError(1);
                return;
            }

            if (param2 == null) param2 = default(T2);
            else if (param2 is not T2)
            {
                ParamNotMatchError(2);
                return;
            }

            try
            {
                action?.Invoke((T1)param1, (T2)param2);
            }
            catch (Exception ex) { Debug.LogError(ex.ToString()); };
        }
    }
    [System.Obsolete("使用GEventDynamic")]
    public class EObject<T1, T2, T3> : BaseEObject
    {
        public Action<T1, T2, T3> action;

        public override void Set(object target, MethodInfo methodName, int paramCount)
        {
            base.Set(target, methodName, paramCount);
            action = GenDelegete<Action<T1, T2, T3>>(target, methodName);
        }

        public override void Call(object param1, object param2, object param3)
        {
            if (param1 == null) param1 = default(T1);
            else if (param1 is not T1)
            {
                ParamNotMatchError(1);
                return;
            }


            if (param2 == null) param2 = default(T2);
            else if (param2 is not T2)
            {
                ParamNotMatchError(2);
                return;
            }

            if (param3 == null) param3 = default(T3);
            else if (param3 is not T3)
            {
                ParamNotMatchError(2);
                return;
            }

            try
            {
                action?.Invoke((T1)param1, (T2)param2, (T3)param3);
            }
            catch (Exception ex) { Debug.LogError(ex.ToString()); };
        }
    }
    [System.Obsolete("使用GEventDynamic")]
    public class EObject<T1, T2, T3, T4> : BaseEObject
    {
        public Action<T1, T2, T3, T4> action;

        public override void Set(object target, MethodInfo methodName, int paramCount)
        {
            base.Set(target, methodName, paramCount);
            action = GenDelegete<Action<T1, T2, T3, T4>>(target, methodName);
        }

        public override void Call(object param1, object param2, object param3, object param4)
        {
            if (param1 == null) param1 = default(T1);
            else if (param1 is not T1)
            {
                ParamNotMatchError(1);
                return;
            }


            if (param2 == null) param2 = default(T2);
            else if (param2 is not T2)
            {
                ParamNotMatchError(2);
                return;
            }


            if (param3 == null) param3 = default(T3);
            else if (param3 is not T3)
            {
                ParamNotMatchError(3);
                return;
            }


            if (param4 == null) param4 = default(T4);
            else if (param4 is not T4)
            {
                ParamNotMatchError(4);
                return;
            }

            try
            {
                action?.Invoke((T1)param1, (T2)param2, (T3)param3, (T4)param4);
            }
            catch (Exception ex) { Debug.LogError(ex.ToString()); };
        }
    }
    [System.Obsolete("使用GEventDynamic")]
    public class EObject<T1, T2, T3, T4, T5> : BaseEObject
    {
        public Action<T1, T2, T3, T4, T5> action;

        public override void Set(object target, MethodInfo methodName, int paramCount)
        {
            base.Set(target, methodName, paramCount);
            action = GenDelegete<Action<T1, T2, T3, T4, T5>>(target, methodName);
        }

        public override void Call(object param1, object param2, object param3, object param4, object param5)
        {
            if (param1 == null) param1 = default(T1);
            else if (param1 is not T1)
            {
                ParamNotMatchError(1);
                return;
            }


            if (param2 == null) param2 = default(T2);
            else if (param2 is not T2)
            {
                ParamNotMatchError(2);
                return;
            }


            if (param3 == null) param3 = default(T3);
            else if (param3 is not T3)
            {
                ParamNotMatchError(3);
                return;
            }


            if (param4 == null) param4 = default(T4);
            else if (param4 is not T4)
            {
                ParamNotMatchError(4);
                return;
            }


            if (param5 == null) param5 = default(T5);
            else if (param5 is not T5)
            {
                ParamNotMatchError(5);
                return;
            }

            try
            {
                action?.Invoke((T1)param1, (T2)param2, (T3)param3, (T4)param4, (T5)param5);
            }
            catch (Exception ex) { Debug.LogError(ex.ToString()); };
        }
    }
}