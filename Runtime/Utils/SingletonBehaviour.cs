using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GameFramework
{
    public class SingletonBehaviour<T> : MonoBehaviour where T : SingletonBehaviour<T>
    {
        private static T mSingleton;
        public static T Instance
        {
            get
            {
                if (!mSingleton)
                {
                    GameObject obj = GameObject.Find("Singleton");
                    if (!obj)
                    {
                        obj = new GameObject("Singleton");
                        DontDestroyOnLoad(obj);
                    }
                    mSingleton = obj.GetComponent<T>();
                    if (!mSingleton)
                        mSingleton = obj.AddComponent<T>();
                    mSingleton.Init();
                }
                return mSingleton;
            }
        }

        protected virtual void Init()
        {
            
        }
    }
}