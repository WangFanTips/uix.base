using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GameFramework.Com
{
    public class CoroutineObject
    {
        private int startId;
        private Func<IEnumerator, Coroutine> start;
        private Action<Coroutine> stop;
        private Dictionary<int, Coroutine> map;

        public CoroutineObject(Func<IEnumerator, Coroutine> start, Action<Coroutine> stop)
        {
            this.start = start;
            this.stop = stop;
            map = new();
        }

        public int StartCoroutine(IEnumerator enumerator)
        {
            startId++;
            int id = startId;
            var cor = start(Cor(enumerator, id));
            map.Add(id, cor);
            return id;
        }

        public int Yield(YieldInstruction wait, Action onWaitFinished)
        {
            return StartCoroutine(YieldCor(wait, onWaitFinished));
        }

        public bool StopCoroutine(int id)
        {
            if (!map.ContainsKey(id)) return false;
            var cor = map[id];
            map.Remove(id);
            stop(cor);
            return true;
        }

        public void StopAll()
        {
            foreach (var v in map)
            {
                if (v.Value != null) stop(v.Value);
            }
            map.Clear();
        }

        private IEnumerator Cor(IEnumerator enumerator, int corId)
        {
            yield return enumerator;
            yield return null;
            map.Remove(corId);
        }

        private IEnumerator YieldCor(YieldInstruction wait, Action onWaitFinished)
        {
            yield return wait;
            onWaitFinished?.Invoke();
        }
    }

    public class Cor : MonoBehaviour
    {
        private static Cor instance;
        public static Cor Get
        {
            get
            {
                if (!instance)
                {
                    instance = MonoGameObject.Create("cor").AddComponent<Cor>();
                }
                return instance;
            }
        }

        private static CoroutineObject main;
        private static CoroutineObject Main
        {
            get
            {
                if (main == null) main = Create();
                return main;
            }
        }

        public static CoroutineObject Create()
        {
            CoroutineObject coroutineObject = new CoroutineObject(Get.StartCor, Get.StopCor);
            return coroutineObject;
        }

        private Coroutine StartCor(IEnumerator enumerator)
        {
            return StartCoroutine(enumerator);
        }

        private void StopCor(Coroutine coroutine)
        {
            StopCoroutine(coroutine);
        }

        public static int Run(IEnumerator enumerator)
        {
            return Main.StartCoroutine(enumerator);
        }

        public static bool Stop(int id)
        {
            return Main.StopCoroutine(id);
        }

        public static int Wait(YieldInstruction wait, Action onWaitFinished)
        {
            return Main.Yield(wait, onWaitFinished);
        }

    }
}