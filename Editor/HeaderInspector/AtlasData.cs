using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D;

namespace GameEditor
{
    [System.Serializable]
    public class AtlasItem
    {
        public Object bindFloder;
        public SpriteAtlas atlas;
    }

    public class AtlasData : ScriptableObject
    {
        public List<AtlasItem> atlasList;
    }
}