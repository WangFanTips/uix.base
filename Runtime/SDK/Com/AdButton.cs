using UnityEngine;
using UnityEngine.UI;
using System;
using System.Globalization;
using UnityEngine.Events;

namespace GameFramework.SDK
{
    [RequireComponent(typeof(Button))]
    public class AdButton : MonoBehaviour, IAdNotice
    {
        [SerializeField] int adId;
        [SerializeField] int maxCount = 0;
        [SerializeField] Text txt_adLimitCount;
        [SerializeField] Text txt_freeCount;
        [SerializeField] GameObject[] obj_free;
        [SerializeField] GameObject[] obj_ad;
        [Tooltip("是否在编辑器测试")]
        [SerializeField] bool editorTest = true;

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

        private int freeCount;//免广告次数
        public UnityEvent<int> onPlayComplete;
        public UnityEvent onClick;
        public Func<bool> match;

        private void Start()
        {
            var button = GetComponent<Button>();
            button.onClick.AddListener(OnClick);

            if (maxCount > 0)
            {
                int playCount = PlayerPrefs.GetInt($"play_ad_{adId}");
                if (playCount > 0)
                {
                    string lastPlayDate = PlayerPrefs.GetString($"play_ad_{adId}");
                    if (!string.IsNullOrEmpty(lastPlayDate))
                    {
                        var lastDate = DateTime.ParseExact(lastPlayDate, "yyyy-MM-dd", CultureInfo.InvariantCulture);
                        if (!IsSameDay(lastDate, DateTime.Now))//是否是同一天
                        {
                            playCount = 0;
                            PlayerPrefs.SetInt($"play_ad_{adId}", 0);
                        }
                    }
                }

                interactable = playCount >= maxCount;
                if (txt_adLimitCount)
                    txt_adLimitCount.text = $"{maxCount - playCount}/{maxCount}";
            }
        }

        private bool IsSameDay(DateTime time1, DateTime time2)
        {
            return time1.Year == time2.Year && time1.Month == time2.Month && time1.Day == time2.Day;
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

            if (freeCount > 0)
            {
                freeCount--;
                UpdateFreeCount(freeCount);
                onPlayComplete?.Invoke(1);
                return;
            }
#if UNITY_EDITOR
            if (editorTest)
            {
                onPlayComplete?.Invoke(1);
                return;
            }
#endif
            if (adId == 0)
            {
                onPlayComplete?.Invoke(1);
                return;
            }

            WaitPanel.Show("正在加载广告...");
            SDKF.Get.PlayRewardAds(adId, this);
        }

        public void UpdateFreeCount(int freeCount)
        {
            bool isFree = freeCount > 0;
            for (int i = 0; i < obj_free.Length; i++)
            {
                obj_free[i].SetActive(isFree);
            }
            for (int i = 0; i < obj_ad.Length; i++)
            {
                obj_ad[i].SetActive(!isFree);
            }
            if (isFree)
                txt_freeCount.text = $"{freeCount}";
            this.freeCount = freeCount;
        }

        void IAdNotice.OnAdPlayComplete(int count)
        {
            WaitPanel.Close(0);
            onPlayComplete?.Invoke(count);
        }

        void IAdNotice.OnAdError(string err)
        {
            WaitPanel.Close(0);
            TipsPanel.Show("广告播放未完成");
        }
    }
}
