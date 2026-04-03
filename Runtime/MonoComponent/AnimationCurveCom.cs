using System.Collections.Generic;
using UnityEngine;

namespace GameFramework
{
    public class AnimationCurveCom : MonoBehaviour
    {
        [System.Serializable]
        public class AnimationCurveData
        {
            public string name;
            public int id;
            public AnimationCurve curve;
        }

        public List<AnimationCurveData> list;

        public AnimationCurve GetAnimationCurve(string name)
        {
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].name == name)
                {
                    return list[i].curve;
                }
            }
            return null;
        }

        public AnimationCurve GetAnimationCurve(int id)
        {
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].id == id)
                {
                    return list[i].curve;
                }
            }
            return null;
        }

    }
}
