using System;
using UnityEngine;
namespace GameFramework
{
    public class WaitComplete : CustomYieldInstruction
    {
        public bool IsDone { get; private set; }
        public Action onUpdate;
        public Action onFinished;

        public override bool keepWaiting
        {
            get
            {
                if (onUpdate != null)
                    onUpdate();
                return !IsDone;
            }
        }

        public override void Reset()
        {
            IsDone = false;
            onUpdate = null;
            onFinished = null;
        }

        public virtual void Finished()
        {
            IsDone = true;
            onFinished?.Invoke();
        }
    }
}