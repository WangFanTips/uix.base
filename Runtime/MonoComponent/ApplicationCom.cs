using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameFramework.Com
{
    public interface IApplicationFocus
    {
        void OnApplicationFocus(bool focus);
    }

    public interface IApplicationPause
    {
        void OnApplicationPause(bool pause);
    }

    public interface IApplicationQuit
    {
        void OnApplicationQuit();
    }


    public class ApplicationCom : SingletonBehaviour<ApplicationCom>
    {
        private List<IApplicationFocus> focusList=new();
        private List<IApplicationPause> pauseList = new();
        private List<IApplicationQuit> quitList = new();

        public void Reg(object cls)
        {
            var focus = cls as IApplicationFocus;
            if (focus != null&&!focusList.Contains(focus))
            {
                focusList.Add(focus);
            }

            var pause = cls as IApplicationPause;
            if (pause != null && !pauseList.Contains(pause))
            {
                pauseList.Add(pause);
            }

            var quit = cls as IApplicationQuit;
            if (quit != null && !quitList.Contains(quit))
            {
                quitList.Add(quit);
            }
        }

        public void Remove(object cls)
        {
            var focus = cls as IApplicationFocus;
            if (focus != null && focusList.Contains(focus))
            {
                focusList.Remove(focus);
            }

            var pause = cls as IApplicationPause;
            if (pause != null && pauseList.Contains(pause))
            {
                pauseList.Remove(pause);
            }

            var quit = cls as IApplicationQuit;
            if (quit != null && quitList.Contains(quit))
            {
                quitList.Remove(quit);
            }
        }

        private void OnApplicationFocus(bool focus)
        {
            //遍历focusList调用接口并且使用try捕获异常
            foreach (var item in focusList)
            {
                try
                {
                    item.OnApplicationFocus(focus);
                }
                catch (Exception e)
                {
                    Debug.LogError(e);
                }
            }
        }

        private void OnApplicationPause(bool pause)
        {
            //遍历pauseList调用接口并且使用try捕获异常
            foreach (var item in pauseList)
            {
                try
                {
                    item.OnApplicationPause(pause);
                }
                catch (Exception e)
                {
                    Debug.LogError(e);
                }
            }
        }

        private void OnApplicationQuit()
        {
            //遍历quitList调用接口并且使用try捕获异常
            foreach (var item in quitList)
            {
                try
                {
                    item.OnApplicationQuit();
                }
                catch (Exception e)
                {
                    Debug.LogError(e);
                }
            }
        }
    }
}
