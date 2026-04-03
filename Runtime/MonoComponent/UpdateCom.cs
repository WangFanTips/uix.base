using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace GameFramework.Com
{
    public class UpdateCom : MonoBehaviour
    {
        public class UpdateData
        {
            public object obj;
            public string name;
            private IUpdate update;
            private IFixedUpdate fixedUpdate;
            private ILateUpdate lateUpdate;
            public bool isStop;

            public bool Set(object obj)
            {
                this.obj = obj;
                update = obj as IUpdate;
                fixedUpdate = obj as IFixedUpdate;
                lateUpdate = obj as ILateUpdate;
                return update != null || fixedUpdate != null || lateUpdate != null;
            }

            public void Update()
            {
                if (update == null) return;
                try
                {
                    update.Update();
                }
                catch (System.Exception e)
                {
                    update = null;
                    Debug.LogError(e.ToString());
                }
            }

            public void FixedUpdate()
            {
                if (fixedUpdate == null) return;
                try
                {
                    fixedUpdate.FixedUpdate();
                }
                catch (System.Exception e)
                {
                    fixedUpdate = null;
                    Debug.LogError(e.ToString());
                }
            }

            public void LateUpdate()
            {
                if (lateUpdate == null) return;
                try
                {
                    lateUpdate.LateUpdate();
                }
                catch (System.Exception e)
                {
                    lateUpdate = null;
                    Debug.LogError(e.ToString());
                }
            }
        }

        public class UpdateCommond
        {
            public string key;
            public Action action;
        }

        private static int startId = 10000000;
        private static Dictionary<int, UpdateCom> map = new();
        private static Dictionary<object, int> objectMap = new();
        private static List<UpdateCommond> commonds = new();

        private int id;
        private List<UpdateData> updateDatas;

#if UNITY_EDITOR
        public Action onUpdateList;
#endif

        public static int Register(object obj, int id = -1, string name = "")
        {
            if (obj == null) return -1;
            if (objectMap.ContainsKey(obj)) return objectMap[obj];

            UpdateData updateData = new();
            if (!updateData.Set(obj)) return -1;

            if (id == -1)
            {
                startId++;
                id = startId;
            }
            updateData.name = string.IsNullOrEmpty(name) ? "updateCom" : name;
            objectMap.Add(obj, id);

            AsyncCall.Instance.ToMain(() =>
            {
                if (!map.TryGetValue(id, out var com))
                {
                    var go = MonoGameObject.Create($"updateCom_{id}");
                    com = go.AddComponent<UpdateCom>();
                    com.id = id;
                    map.Add(id, com);
                }
                if (com.updateDatas == null) com.updateDatas = new();
                com.updateDatas.Add(updateData);

#if UNITY_EDITOR
                com.onUpdateList?.Invoke();
#endif
            });
            return id;
        }

        public static void Remove(object obj)
        {
            if (obj == null || !objectMap.TryGetValue(obj, out int id)) return;
            objectMap.Remove(obj);
            if (!map.TryGetValue(id, out var com)) return;
            if (com.updateDatas != null)
            {
                var updateData = com.updateDatas.Find(v => v.obj == obj);
                if (updateData != null) updateData.isStop = true;
            }

            AsyncCall.Instance.ToMain(() =>
            {
                if (com.updateDatas == null) return;
                var updateData = com.updateDatas.Find(v => v.obj == obj);
                if (updateData != null)
                    com.updateDatas.Remove(updateData);
                com.CheckEmpty();
#if UNITY_EDITOR
                com.onUpdateList?.Invoke();
#endif
            });

        }

        public static void RemoveById(int id)
        {
            object obj = null;
            foreach (var v in objectMap)
            {
                if (v.Value == id)
                {
                    obj = v.Key;
                    break;
                }
            }
            if (obj == null)
                return;
            Remove(obj);
        }

        public static bool IsRegister(int id)
        {
            return map.ContainsKey(id);
        }

        public static void AddCommond(string key, Action action)
        {
            int index=commonds.FindIndex(x => x.key == key);
            if (index != -1) return;
            commonds.Add(new UpdateCommond() { key = key, action = action });
        }

        private void Update()
        {
            RunCommond();
            if (updateDatas == null) return;
            int count = updateDatas.Count;
            if (count == 0) return;
            for (int i = 0; i < count; i++)
            {
                var v= updateDatas[i];
                if (!v.isStop)
                    v.Update();
            }
        }

        private void RunCommond()
        {
            if (commonds.Count == 0) return;
            for (int i = 0; i < commonds.Count; i++)
            {
                var v = commonds[i];
                try
                {
                    v.action?.Invoke();
                }
                catch (Exception ex)
                {
                    Debug.LogError(ex.ToString());
                }
            }
            commonds.Clear();
        }

        private void FixedUpdate()
        {
            if (updateDatas == null) return;
            int count = updateDatas.Count;
            if (count == 0) return;
            for (int i = 0; i < count; i++)
            {
                var v = updateDatas[i];
                if (!v.isStop)
                    v.FixedUpdate();
            }
        }

        private void LateUpdate()
        {
            if (updateDatas == null) return;
            int count = updateDatas.Count;
            if (count == 0) return;
            for (int i = 0; i < count; i++)
            {
                var v = updateDatas[i];
                if (!v.isStop)
                    v.LateUpdate();
            }
        }

        private void CheckEmpty()
        {
            bool b = updateDatas.Count > 0;
            if (b) return;
            map.Remove(id);
            Destroy(gameObject);
        }
    }
}