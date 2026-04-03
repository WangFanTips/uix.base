using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace GameFramework.SDK
{
    public class TipsPanel : MonoBehaviour
    {
        private class TipsItem
        {
            public GameObject go;
            public Animator animator;
            public Text txt_desc;
        }

        private static TipsPanel _instance;
        private static TipsPanel Instance
        {
            get
            {
                if (_instance == null)
                {
                    var go = Resources.Load<GameObject>("SDK/UI/TipsPanel");
                    if (go == null) return null;
                    var parent = GameObject.Find("Canvas").transform;
                    go = Instantiate(go, parent);
                    _instance = go.GetComponent<TipsPanel>();
                }
                return _instance;
            }
        }

        private Queue<TipsItem> itemPools = new();

        [SerializeField] Transform t_tips;
        private WaitForSeconds wait = new WaitForSeconds(1.5f);
        private WaitForSeconds waitEnd = new WaitForSeconds(0.5f);
        private TipsItem curItem;
        private Coroutine playCor;

        public static void Show(string desc)
        {
            if (Instance == null) return;
            Instance._Show(desc);
        }

        private void _Show(string desc)
        {
            if (playCor != null && curItem != null)
            {
                StopCoroutine(playCor);
                playCor = null;
                StartCoroutine(PlayEnd(curItem));
            }

            TipsItem item = null;
            if (itemPools.Count > 0)
                item = itemPools.Dequeue();
            if (item == null)
            {
                item = new TipsItem();
                var t = Instantiate(t_tips, t_tips.parent);
                item.go = t.gameObject;
                item.animator = t.GetComponent<Animator>();
                item.txt_desc = t.GetComponentInChildren<Text>();
            }
            item.txt_desc.text = desc;
            curItem = item;
            playCor = StartCoroutine(Play(item));
        }

        IEnumerator Play(TipsItem item)
        {
            item.go.SetActive(true);
            item.animator.Play("anim");
            yield return wait;
            yield return PlayEnd(item);
            playCor = null;
        }

        IEnumerator PlayEnd(TipsItem item)
        {
            item.animator.Play("end");
            yield return waitEnd;
            item.go.SetActive(false);
            itemPools.Enqueue(item);
        }
    }
}