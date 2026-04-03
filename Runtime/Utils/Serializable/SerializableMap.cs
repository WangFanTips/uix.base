using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GameFramework
{
    public class SerializableMap<K, V> : ISerializationCallbackReceiver, IEnumerable<KeyValuePair<K, V>>
    {
        private Dictionary<K, V> _internalDict = new Dictionary<K, V>();

        // 用于序列化的列表
        [SerializeField] private List<K> keys = new List<K>();
        [SerializeField] private List<V> values = new List<V>();

        #region 序列化回调
        // 在 JsonUtility.ToJson 之前执行：将字典内容存入列表
        public void OnBeforeSerialize()
        {
            keys.Clear();
            values.Clear();
            foreach (var kvp in _internalDict)
            {
                keys.Add(kvp.Key);
                values.Add(kvp.Value);
            }
        }

        // 在 JsonUtility.FromJson 之后执行：将列表内容恢复到字典
        public void OnAfterDeserialize()
        {
            _internalDict.Clear();

            if (keys.Count != values.Count)
            {
                Debug.LogError($"[Map] 数据损坏：Keys({keys.Count}) 与 Values({values.Count}) 长度不匹配！");
                return;
            }

            for (int i = 0; i < keys.Count; i++)
            {
                if (keys[i] == null) continue;

                if (!_internalDict.ContainsKey(keys[i]))
                {
                    _internalDict.Add(keys[i], values[i]);
                }
                else
                {
                    Debug.LogWarning($"[Map] 发现重复键: {keys[i]}，已忽略后续重复项。");
                }
            }
        }
        #endregion

        #region 字典常用方法封装
        public V this[K key]
        {
            get => _internalDict[key];
            set => _internalDict[key] = value;
        }

        public Dictionary<K,V>.KeyCollection Keys => _internalDict.Keys;
        public Dictionary<K,V>.ValueCollection Values => _internalDict.Values;

        public int Count => _internalDict.Count;

        public void Add(K key, V value) => _internalDict.Add(key, value);

        public bool Remove(K key) => _internalDict.Remove(key);

        public bool ContainsKey(K key) => _internalDict.ContainsKey(key);

        public bool TryGetValue(K key, out V value) => _internalDict.TryGetValue(key, out value);

        public bool TryAdd(K key, V value) => _internalDict.TryAdd(key, value);

        public void Clear() => _internalDict.Clear();
        #endregion

        #region 实现遍历接口 (IEnumerator)
        public IEnumerator<KeyValuePair<K, V>> GetEnumerator()
        {
            return _internalDict.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return _internalDict.GetEnumerator();
        }
        #endregion
    }

    [Serializable]
    public class StringStringMap : SerializableMap<string, string> { }
    [Serializable]
    public class IntStringMap : SerializableMap<int, string> { }
    [Serializable]
    public class StringIntMap : SerializableMap<string, int> { }
    [Serializable]
    public class IntIntMap : SerializableMap<int, int> { }

    
}
