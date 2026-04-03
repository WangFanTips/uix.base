using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace GameFramework.Com
{
    public class AsyncCall : SingletonBehaviour<AsyncCall>
    {
        private List<Action> actionList=new();
        private List<Action> tempList = new();

        public void ToMain(Action action)
        {
            tempList.Add(action);
        }

        private void Update()
        {
            if (tempList.Count > 0)
            {
                actionList.AddRange(tempList);
                tempList.Clear();
                try
                {
                    foreach (var v in actionList) v?.Invoke();
                }
                catch (Exception ex)
                {
                    Debug.LogError(ex.ToString());
                }
                actionList.Clear();
            }
        }

        public void AwaitCall<T>(Task<T> task, Action<T> result)
        {
           System.Threading.Tasks.Task.Run(async () =>
            {
                var t = await task;
                ToMain(() =>
                {
                    result?.Invoke(t);
                });
            });
        }
    }
}
