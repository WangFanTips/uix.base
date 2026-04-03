
using GameFramework.FileSystem;

namespace GameFramework
{
    public static class FileUtil
    {
        private static FileWarp file;

        public static void Register(FileWarp fileWarp)
        {
            file = fileWarp;
        }

        public static void WriteAllText(string path, string content)
        {
            file.WriteAllText(path, content);
        }

        public static void WriteAllBytes(string path, byte[] bytes)
        {
            file.WriteAllBytes(path, bytes);
        }

        public static void Delete(string path)
        {
            file.Delete(path);
        }

        public static string ReadAllText(string path)
        {
            return file.ReadAllText(path);
        }

        public static byte[] ReadAllBytes(string path)
        {
            return file.ReadAllBytes(path);
        }

        public static bool Exists(string path)
        {
            return file.Exists(path);
        }


        public static string[] GetFileList(string dirPath)
        {
            return file.GetFileList(dirPath);
        }
    }
}
