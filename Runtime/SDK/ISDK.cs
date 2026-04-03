using System;
using UnityEngine;

namespace GameFramework.SDK
{
    public interface ISDK
    {
        Font font { get; }
        WaitComplete Init();
        void Share(int id, Action<bool> callback);
        void Login(Action<bool> callback);
        void PlayRewardAds(int adId, IAdNotice notice);
    }

    public static class SDKF
    {
        private static ISDK _sdk;
        public static ISDK Get
        {
            get
            {
                return _sdk;
            }
        }

        public static WaitComplete Init(ISDK sdk)
        {
            _sdk = sdk;
           return _sdk.Init();
        }
    }
}