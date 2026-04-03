using System.Collections.Generic;
using UnityEngine;

namespace GameFramework
{
    public class AnimatorGroupCom : MonoBehaviour
    {
        private static Dictionary<string, List<Animator>> map = new();

        [SerializeField] string key;
        [SerializeField] Animator animator;

        private void Awake()
        {
            if (!map.TryGetValue(key, out var list))
            {
                list = new();
                map.Add(key, list);
            }
            list.Add(animator);
        }

        private void OnDestroy()
        {
            if (!map.TryGetValue(key, out var list)) return;
            list.Remove(animator);
            if (list.Count == 0)
                map.Remove(key);
        }

        private static bool CheckAnimator(Animator animator)
        {
            return animator.gameObject.activeInHierarchy && animator.enabled;
        }

        public static void Play(string key, string name, int layer = 0, float normalizedTime = 0)
        {
            if (!map.TryGetValue(key, out var list)) return;
            foreach (var animator in list)
            {
                if (CheckAnimator(animator)) animator.Play(name, layer, normalizedTime);
            }
        }

        public static void SetInt(string key, string stateName, int value)
        {
            if (!map.TryGetValue(key, out var list)) return;
            foreach (var animator in list)
            {
                if (CheckAnimator(animator)) animator.SetInteger(stateName, value);
            }
        }

        public static void SetBool(string key, string stateName, bool value)
        {
            if (!map.TryGetValue(key, out var list)) return;
            foreach (var animator in list)
            {
                if (CheckAnimator(animator)) animator.SetBool(stateName, value);
            }
        }

        public static void SetTrigger(string key, string stateName)
        {
            if (!map.TryGetValue(key, out var list)) return;
            foreach (var animator in list)
            {
                if (CheckAnimator(animator)) animator.SetTrigger(stateName);
            }
        }

        public static void SetFloat(string key, string name, float value)
        {
            if (!map.TryGetValue(key, out var list)) return;
            foreach (var animator in list)
            {
                if (CheckAnimator(animator)) animator.SetFloat(name, value);
            }
        }
    }
}
