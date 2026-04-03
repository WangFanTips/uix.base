using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace GameFramework
{
    public delegate void EventAction();
    public delegate void EventAction<in P>(P p);
    public delegate void EventAction<in P1, in P2>(P1 p1, P2 p2);
    public delegate void EventAction<in P1, in P2, in P3>(P1 p1, P2 p2, P3 p3);
    public delegate void EventAction<in P1, in P2, in P3, in P4>(P1 p1, P2 p2, P3 p3, P4 p4);
    public delegate void EventAction<in P1, in P2, in P3, in P4, in P5>(P1 p1, P2 p2, P3 p3, P4 p4, P5 p5);

    public class GEventDynamic<T> : IDisposable where T : GEEventAttribute
    {
        public class EventMethod
        {
            public MethodInfo methodInfo;
            public Type delegeteType;
        }

        private Dictionary<Type, Dictionary<int, EventMethod>> methodCache = new();
        private Dictionary<int, Delegate> eventMap = new();
        private Dictionary<object, Dictionary<int, Delegate>> regEvent = new();

        public virtual void Register(object target)
        {
            if (regEvent.ContainsKey(target))
            {
                Debug.LogError($"重复注册事件 target:{target}");
                return;
            }

            Type type;
            if (target is Type) type = (Type)target;
            else type = target.GetType();

            if (!methodCache.TryGetValue(type, out var map))
            {
                map = new Dictionary<int, EventMethod>();
                var methodInfos = type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly);
                foreach (var item in methodInfos)
                {
                    var att = item.GetCustomAttribute<T>(false);
                    if (att == null) continue;
                    if (map.ContainsKey(att.id))
                    {
                        Debug.LogError($"重复的id:{att.id}  type:{type} method:{item.Name} target:{target}");
                        continue;
                    }

                    Type delegeteType = GetDelegeteType(att.paramArr);
                    if (delegeteType == null) continue;
                    map.Add(att.id, new EventMethod { methodInfo = item, delegeteType = delegeteType });
                }
                methodCache.Add(type, map);
            }
            Dictionary<int, Delegate> targetEventMap = new();
            foreach (var data in map)
            {
                int id = data.Key;
                var method = data.Value;
                if (targetEventMap.ContainsKey(id))
                {
                    Debug.LogError($"重复事件Id:{id} target:{target}");
                    continue;
                }
                try
                {
                    Delegate action = method.methodInfo.CreateDelegate(method.delegeteType, method.methodInfo.IsStatic ? null : target);
                    if (eventMap.ContainsKey(id))
                        eventMap[id] = Delegate.Combine(eventMap[id], action);
                    else
                        eventMap.Add(id, action);
                    targetEventMap.Add(id, action);
                }
                catch (Exception e)
                {
                    Debug.LogError($"{e}  target:{target}  id:{id}");
                    continue;
                }
            }

            if (targetEventMap.Count > 0)
            {
                regEvent.Add(target, targetEventMap);
            }

        }

        private Type GetDelegeteType(Type[] paramArr)
        {
            int len = paramArr == null ? 0 : paramArr.Length;
            switch (len)
            {
                case 0: return typeof(EventAction);
                case 1: return typeof(EventAction<>).MakeGenericType(paramArr);
                case 2: return typeof(EventAction<,>).MakeGenericType(paramArr);
                case 3: return typeof(EventAction<,,>).MakeGenericType(paramArr);
                case 4: return typeof(EventAction<,,,>).MakeGenericType(paramArr);
                case 5: return typeof(EventAction<,,,,>).MakeGenericType(paramArr);
                default:
                    Debug.LogError("Too many parameters. Max is 5.");
                    return null;
            }
        }

        public virtual void Unregister(object target)
        {
            if (!regEvent.TryGetValue(target, out var map)) return;
            foreach (var data in map)
            {
                int id = data.Key;
                var action = data.Value;
                if (eventMap.TryGetValue(id, out var existingDelegate))
                {
                    try
                    {
                        var newDelegate = Delegate.Remove(existingDelegate, action);
                        if (newDelegate == null)
                            eventMap.Remove(id);
                        else
                            eventMap[id] = newDelegate;
                    }
                    catch (Exception e)
                    {
                        Debug.LogError(e.ToString());
                    }
                }
            }
            regEvent.Remove(target);
        }

        public bool IsRegister(object target)
        {
            return regEvent.ContainsKey(target);
        }

        public void Publish(int id)
        {
            if (eventMap.TryGetValue(id, out var action))
            {
                try
                {
                    action?.DynamicInvoke();
                }
                catch (Exception e)
                {
                    Debug.LogError($"Event {id} invocation failed: {e}");
                }
            }
        }

        public void Publish(int id, params object[] args)
        {
            if (eventMap.TryGetValue(id, out var action))
            {
                try
                {
                    action?.DynamicInvoke(args);
                }
                catch (Exception e)
                {
                    Debug.LogError($"Event {id} invocation with args failed: {e}");
                }
            }
        }

        public void Publish<P1>(int id, P1 p1)
        {
            if (eventMap.TryGetValue(id, out var action))
            {
                if (action is EventAction<P1> eventAction)
                {
                    try
                    {
                        eventAction?.Invoke(p1);
                    }
                    catch (Exception e)
                    {
                        Debug.LogError(e.ToString());
                    }
                }
                else
                {
                    Debug.LogError($"Event {id} found but delegate type mismatch.");
                }
            }
        }

        public void Publish<P1, P2>(int id, P1 p1, P2 p2)
        {
            if (eventMap.TryGetValue(id, out var action))
            {
                if (action is EventAction<P1, P2> eventAction)
                {
                    try
                    {
                        eventAction?.Invoke(p1, p2);
                    }
                    catch (Exception e)
                    {
                        Debug.LogError(e.ToString());
                    }
                }
                else
                {
                    Debug.LogError($"Event {id} found but delegate type mismatch.");
                }
            }
        }

        public void Publish<P1, P2, P3>(int id, P1 p1, P2 p2, P3 p3)
        {
            if (eventMap.TryGetValue(id, out var action))
            {
                if (action is EventAction<P1, P2, P3> eventAction)
                {
                    try
                    {
                        eventAction?.Invoke(p1, p2, p3);
                    }
                    catch (Exception e)
                    {
                        Debug.LogError(e.ToString());
                    }
                }
                else
                {
                    Debug.LogError($"Event {id} found but delegate type mismatch.");
                }
            }
        }

        public void Publish<P1, P2, P3, P4>(int id, P1 p1, P2 p2, P3 p3, P4 p4)
        {
            if (eventMap.TryGetValue(id, out var action))
            {
                if (action is EventAction<P1, P2, P3, P4> eventAction)
                {
                    try
                    {
                        eventAction?.Invoke(p1, p2, p3, p4);
                    }
                    catch (Exception e)
                    {
                        Debug.LogError(e.ToString());
                    }
                }
                else
                {
                    Debug.LogError($"Event {id} found but delegate type mismatch.");
                }
            }
        }

        public void Publish<P1, P2, P3, P4, P5>(int id, P1 p1, P2 p2, P3 p3, P4 p4, P5 p5)
        {
            if (eventMap.TryGetValue(id, out var action))
            {
                if (action is EventAction<P1, P2, P3, P4, P5> eventAction)
                {
                    try
                    {
                        eventAction?.Invoke(p1, p2, p3, p4, p5);
                    }
                    catch (Exception e)
                    {
                        Debug.LogError(e.ToString());
                    }
                }
                else
                {
                    Debug.LogError($"Event {id} found but delegate type mismatch.");
                }
            }
        }

        public virtual void Dispose()
        {
            methodCache.Clear();
            eventMap.Clear();
            regEvent.Clear();
        }
    }

}