using UnityEngine;

namespace GameFramework.Com
{

    public class MonoGameObject
    {
        private static GameObject obj;

        public static GameObject Create(string name = "")
        {
            if (obj == null)
            {
                obj = new GameObject("MonoGameObject");
                Object.DontDestroyOnLoad(obj);
            }
            GameObject go = new GameObject(string.IsNullOrEmpty(name)?Time.time.ToString():name);
            go.transform.SetParent(obj.transform);
            return go;
        }
    }
}