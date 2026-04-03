using System;
using System.Collections.Generic;

namespace GameFramework
{
    public class ObjectPool<T> where T : class
    {
        private int maxCount;
        private List<T> pools;
        private HashSet<T> objHashSet;
        public Func<T> createFunction; //创建时调用
        public Action<T> releaseFunction;//释放时调用
        public Action<T> getFunction;//获取时调用
        public Func<List<T>, T> findFunction;//pools里面有数据时调用
        public Action<T> releaseOutRangeFunction;//释放时超出大缓存数量时调用

        public int PoolCount
        {
            get
            {
                return pools == null ? 0 : pools.Count;
            }
        }

        public ObjectPool(int maxCount = 1000)
        {
            pools = new List<T>(maxCount);
            objHashSet=new HashSet<T>(maxCount);
            this.maxCount = maxCount;
        }

        private T Create()
        {
            T obj;
            if (createFunction != null)
                obj = createFunction();
            else
                obj = Activator.CreateInstance(typeof(T)) as T;
            if (obj == null) throw new Exception($"创建对象错误:{typeof(T)}");
            return obj;
        }

        public T Get()
        {
            int len = pools.Count;
            T obj;
            if (len == 0)
            {
                obj = Create();
            }
            else
            {
                if (findFunction != null)
                {
                    obj = findFunction(pools);
                    if (obj == null)
                        obj = Create();
                    else
                    {
                        pools.Remove(obj);
                        objHashSet.Remove(obj);
                    }
                }
                else
                {
                    obj = pools[len - 1];
                    pools.RemoveAt(len - 1);
                    objHashSet.Remove(obj);
                }
            }
            if (obj != null)
                getFunction?.Invoke(obj);
            else
                throw new Exception($"获取对象错误:{typeof(T)}");
            return obj;
        }

        public void Release(T obj)
        {
            if (objHashSet.Contains(obj))
                return;
            if (pools.Count >= maxCount)
            {
                releaseFunction?.Invoke(obj);
                releaseOutRangeFunction?.Invoke(obj);
                return;
            }
            pools.Add(obj);
            objHashSet.Add(obj);
            releaseFunction?.Invoke(obj);
        }


        public void Clear()
        {
            pools.Clear();
            objHashSet.Clear();
            createFunction = null;
            releaseFunction = null;
            getFunction = null;
            findFunction = null;
            releaseOutRangeFunction = null;
        }
    }

}