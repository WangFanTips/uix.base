using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameFramework.Com
{
    public class Timer : IUpdate
    {
        private class Item
        {
            public int id;
            public Action func;
            public float endTime { get; private set; }
            public bool stop;
            public int repeat;
            private float delay;

            private float pauseTime;

            public Item(int id, float delay, Action func, int repeat)
            {
                this.delay = delay;
                this.id = id;
                this.func = func;
                this.endTime = Time.time + delay;
                this.repeat = repeat;
            }

            public void Call()
            {
                this.endTime = Time.time + delay;
                func?.Invoke();
            }

            public void Pause()
            {
                pauseTime = Time.time;
            }

            public void Resume()
            {
                float t = Time.time - pauseTime;
                endTime += t;
            }
        }

        private static Timer m_CommonTimer;
        public static Timer CommonTimer
        {
            get
            {
                if(m_CommonTimer==null) m_CommonTimer = new("CommonTimer");
                return m_CommonTimer;
            }
        }

        private static int updateId = -1;
        private int startId = -int.MaxValue;
        private List<Item> itemList;
        private List<Item> stopList;
        private List<Item> addList;
        private bool stop;
        private bool isUpdate;
        private string name;

        private bool mIsPause;
        public bool isPause { get { return mIsPause; } }

        public Timer(string name = "")
        {
            this.name = string.IsNullOrEmpty(name) ? $"Timer:{GetHashCode()}" : $"Timer:{name}";
            updateId = UpdateCom.Register(this, updateId, this.name);
            itemList = new();
            stopList = new();
            addList = new();
        }

        public int Call(float delay, Action func, int repeat = 1)
        {
            if (stop)
            {
                stop = false;
                UpdateCom.Register(this, updateId, name);
            }

            startId++;
            var item = new Item(startId, delay, func, repeat);
            if (isUpdate)
                addList.Add(item);
            else
                itemList.Add(item);
            return startId;
        }

        public void Stop(int id)
        {
            var item = itemList.Find(v => v.id == id);
            if (item == null) return;
            item.stop = true;
        }

        public void StopAll()
        {
            stop = true;
            if (!isUpdate)
            {
                Clear();
            }
        }

        public void Pause()
        {
            if (mIsPause) return;
            mIsPause = true;
            foreach (var item in itemList) item.Pause();
        }

        public void Resume()
        {
            if (!mIsPause) return;
            mIsPause = false;
            foreach (var item in itemList) item.Resume();
        }

        private void Clear()
        {
            stop = true;
            itemList.Clear();
            addList.Clear();
            stopList.Clear();
            UpdateCom.Remove(this);
        }

        public void Update()
        {
            if (stop || (itemList.Count == 0 && addList.Count == 0))
            {
                isUpdate = false;
                Clear();
                return;
            }

            if (mIsPause) return;

            isUpdate = true;
            float time = Time.time;

            foreach (var v in itemList)
            {
                if (v.stop)
                {
                    stopList.Add(v);
                }
                else if (time >= v.endTime)
                {
                    try
                    {
                        if (v.repeat > 0)
                        {
                            v.repeat--;
                            if (v.repeat == 0)
                            {
                                v.stop = true;
                                stopList.Add(v);
                            }
                        }
                        v.Call();
                        if (stop)
                            break;
                    }
                    catch (Exception ex)
                    {
                        v.stop = true;
                        stopList.Add(v);
                        Debug.LogError(ex.ToString());
                    }
                }
            }

            if (stopList.Count > 0 && !stop)
            {
                foreach (var v in stopList)
                {
                    itemList.Remove(v);
                }
                stopList.Clear();
            }
            if (addList.Count > 0 && !stop)
            {
                foreach (var v in addList)
                {
                    itemList.Add(v);
                }
            }

            if (stop) Clear();
            isUpdate = false;

        }

        public static int DelayCall(float delay, Action func, int repeat = 1)
        {
            return CommonTimer.Call(delay, func, repeat);
        }

        public static void StopTimer(int id)
        {
            if (m_CommonTimer == null) return;
            m_CommonTimer.Stop(id);
        }

        public static void StopAllTimer()
        {
            if (m_CommonTimer == null) return;
            m_CommonTimer.StopAll();
        }


    }
}
