using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace GameFramework.SDK
{
    public class WaitPanel : MonoBehaviour
    {
        private static WaitPanel _instance;
        private static WaitPanel Instance
        {
            get
            {
                if (_instance == null)
                {
                    var go = Resources.Load<GameObject>("SDK/UI/WaitPanel");
                    if (go == null) return null;
                    var parent = GameObject.Find("Canvas").transform;
                    go = Instantiate(go, parent);
                    _instance = go.GetComponent<WaitPanel>();
                }
                return _instance;
            }
        }
        private static int startId;

        [SerializeField] GameObject obj_visual;
        [SerializeField] Text txt_desc;
        [SerializeField] GameObject mask;
        private int curId;
        private Coroutine coroutine;

        private void Awake()
        {
            _instance = this;
        }

        public static int Show(string desc, float delay = 0.5f, float delayClose = 5f)
        {
            var wait = Instance;
            if (wait == null) return -1;
            return wait._Show(desc, delay, delayClose);
        }

        public static void Close(int id)
        {
            var wait = Instance;
            if (wait == null) return;
            wait._Close(id);
        }

        private void _Close(int id)
        {
            if (id != 0)
            {
                if (id != curId) return;
            }
            if (coroutine != null)
            {
                StopCoroutine(coroutine);
                coroutine = null;
            }
            SetActive(false);
        }

        private int _Show(string desc, float delay, float delayClose)
        {
            if (coroutine != null)
            {
                StopCoroutine(coroutine);
                coroutine = null;
            }
            curId = ++startId;
            txt_desc.text = desc;
            coroutine = StartCoroutine(WaitShow(delay, delayClose));
            return curId;
        }

        private void SetActive(bool active)
        {
            if (obj_visual.activeSelf != active)
                obj_visual.SetActive(active);
        }

        private IEnumerator WaitShow(float delay, float delayClose)
        {
            mask.gameObject.SetActive(true);
            if (delay >= 0.1f)
                yield return new WaitForSeconds(delay);
            SetActive(true);
            yield return new WaitForSeconds(delayClose);
            SetActive(false);
            mask.gameObject.SetActive(false);
            coroutine = null;
        }
    }
}