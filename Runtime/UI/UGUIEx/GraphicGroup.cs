using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace GameFramework.UGUIEx
{
    public class GraphicGroup : MonoBehaviour
    {
        public enum Transition
        {
            None,
            ColorTint,
            SpriteSwap,
            TextureSwap,
            Animation,
            GraphicGroup
        }

        [Serializable]
        public struct KeyData
        {
            [SerializeField]
            public int key;
            [SerializeField]
            public string name;
        }

        [Serializable]
        public struct GraphicData
        {
            [SerializeField]
            public Transition transition;
            [SerializeField]
            public Color color;
            [SerializeField]
            public Sprite sprite;
            [SerializeField]
            public Texture texture;
            [SerializeField]
            public string animationName;
            [SerializeField]
            public GraphicGroup graphicGroup;
            [SerializeField]
            public int graphicGroupKey;
        }

        [Serializable]
        public struct TransitionData
        {
            [SerializeField]
            public Graphic targetGraphic;
            [SerializeField]
            public List<GraphicData> graphicDatas;

#if UNITY_EDITOR
            [SerializeField]
            public bool isShowProperty;
#endif
        }

        [SerializeField]
        public List<KeyData> keyList;
        [SerializeField]
        public List<TransitionData> transitionList;

        private void Set(int index)
        {
            if (index < 0) return;
            foreach (var data in transitionList)
            {
                if (index >= data.graphicDatas.Count) continue;
                var graphicData = data.graphicDatas[index];
                Graphic graphic = data.targetGraphic;
                switch (graphicData.transition)
                {
                    case Transition.ColorTint:
                        graphic.color = graphicData.color;
                        break;
                    case Transition.SpriteSwap:
                        var img = graphic as Image;
                        if (img) img.sprite = graphicData.sprite;
                        break;
                    case Transition.TextureSwap:
                        var raw = graphic as RawImage;
                        if (raw) raw.texture = graphicData.texture;
                        break;
                    case Transition.Animation:
                        var anim = graphic.GetComponent<Animator>();
                        if (anim) anim.Play(graphicData.animationName, 0, 0);
                        break;
                    case Transition.GraphicGroup:
                        graphicData.graphicGroup?.Switch(graphicData.graphicGroupKey);
                        break;
                }
            }

#if UNITY_EDITOR
            gameObject.SetActive(!gameObject.activeSelf);
            gameObject.SetActive(!gameObject.activeSelf);
#endif

        }

        public void Switch(int key)
        {
            int index = keyList.FindIndex(v => v.key == key);
            Set(index);
        }

        public void Switch(string name)
        {
            int index = keyList.FindIndex(v => string.Equals(name, v.name));
            Set(index);
        }
    }
}
