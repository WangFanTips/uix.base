using System.IO;
namespace GameFramework.FileSystem
{
    public class FileWarp
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        [System.Runtime.InteropServices.DllImport("__Internal")]
        private static extern void SyncDB();

        private const float saveIntervalTime = 0.5f;
        private float lastSaveTime = -1;
        private int saveTimerId = 0;
#endif

        internal void Save()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            if (saveTimerId != 0) return;
            float time = Time.unscaledTime;
            float timeSinceLastSave = time - lastSaveTime;
            float remainingTime = saveIntervalTime - timeSinceLastSave;

            if (remainingTime <= 0)
            {
                ExecuteSave();
            }
            else
            {
                // 延迟保存：补齐剩余的时间，并额外加 0.1s 缓冲
                saveTimerId = Com.Timer.DelayCall(remainingTime + 0.1f, () =>
                {
                    saveTimerId = 0;
                    ExecuteSave();
                });
            }
#endif
        }

        internal void ExecuteSave()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            if (saveTimerId != 0)
            {
                Com.Timer.StopTimer(saveTimerId);
                saveTimerId = 0;
            }           
            lastSaveTime = Time.unscaledTime;
            Log.log($"Save DB:{lastSaveTime}");
            SyncDB();
#endif
        }

        public virtual void WriteAllText(string path, string content)
        {
            File.WriteAllText(path, content);
            Save();
        }

        public virtual void WriteAllBytes(string path, byte[] bytes)
        {
            File.WriteAllBytes(path, bytes);
            Save();
        }

        public virtual void Delete(string path)
        {
            File.Delete(path);
            Save();
        }

        public virtual string ReadAllText(string path)
        {
            return File.ReadAllText(path);
        }

        public virtual byte[] ReadAllBytes(string path)
        {
            return File.ReadAllBytes(path);
        }

        public virtual bool Exists(string path)
        {
            return File.Exists(path);
        }

        public virtual string[] GetFileList(string dirPath)
        {
            return Directory.GetFiles(dirPath);
        }
    }
}
