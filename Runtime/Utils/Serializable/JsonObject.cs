using System;
using System.Collections;
using UnityEngine;

namespace GameFramework
{
    public static class JsonObject
    {
        public static string SerializeArray<T>(T obj)
        {
            string json = JsonUtility.ToJson(new SerializableObject<T>(obj));
            int len = json.Length;
            int index = json.IndexOf("[");
            if (index == -1)
                return "[]";
            return json.Substring(index, len - index - 1);
        }

        public static string Serialize(object obj)
        {
            return JsonUtility.ToJson(obj);
        }

        /// <summary>
        /// 反序列化数组 "[]"
        /// </summary>
        /// <returns></returns>
        public static T DeserializeArray<T>(string json)
        {
            json = $"{{\"value\":{json}}}";
            return JsonUtility.FromJson<SerializableObject<T>>(json).value;
        }

        public static T Deserialize<T>(string json)
        {
            try
            {
                if (typeof(T).IsAssignableFrom(typeof(IList)))
                {
                    var data = JsonUtility.FromJson<SerializableObject<T>>(json);
                    return data.value;
                }
                return JsonUtility.FromJson<T>(json);
            }
            catch (Exception e)
            {
                Debug.Log(json);
                throw e;
            }
        }

        public static object Deserialize(string json, Type type)
        {
            try
            {
                return JsonUtility.FromJson(json, type);
            }
            catch (Exception e)
            {
                Debug.Log(json);
                throw e;
            }
        }
    }
}
