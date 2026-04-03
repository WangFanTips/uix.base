using GameFramework.FileSystem;
using UnityEngine;

namespace GameFramework.Base
{
    public class Game : MonoBehaviour
    {
        public void Init()
        {
            FileUtil.Register(new FileWarp());
        }

    }
}