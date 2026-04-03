using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace GameFramework.SDK
{
    [RequireComponent(typeof(Button))]
    public class ShareButton : MonoBehaviour
    {
        [SerializeField] int shareId;
        [Tooltip("是否在编辑器测试")]
        [SerializeField] bool editorTest = true;
        public UnityEvent<bool> onShareFinished;
        public UnityEvent onClick;
        public Func<bool> match;

        private Button _button;
        private Button button
        {
            get
            {
                if (_button == null)
                    _button = GetComponent<Button>();
                return _button;
            }
        }

        private bool _interactable;
        public bool interactable
        {
            get => _interactable;
            set
            {
                _interactable = value;
                button.interactable = value;
            }
        }

        private void Start()
        {
            button.onClick.AddListener(OnClick);
        }

        private void OnClick()
        {
            try
            {
                onClick?.Invoke();
            }
            catch (Exception e)
            {
                Debug.LogError(e);
            }

            if (match != null && !match())
                return;

#if UNITY_EDITOR
            if (editorTest)
            {
                OnShare(true);
                return;
            }
#endif
            SDKF.Get.Share(shareId, OnShare);
        }

        private void OnShare(bool success)
        {
            if (!success)
                TipsPanel.Show("分享失败");
            onShareFinished?.Invoke(success);
        }
    }
}
