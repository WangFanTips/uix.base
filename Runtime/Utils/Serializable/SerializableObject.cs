using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameFramework
{
    [Serializable]
    public struct SerializableObject<T>
    {
        public T value;
        public SerializableObject(T value)
        {
            this.value = value;
        }
    }
}
