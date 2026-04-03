using UnityEngine;

namespace GameFramework
{
    [InputHandleBinding(typeof(InputTapDown))]
    public interface ITapDown : IInputHandle
    {
        void OnTapDown(Vector2 point);
    }
    [InputHandleBinding(typeof(InputTapUp))]
    public interface ITapUp : IInputHandle
    {
        void OnTapUp(Vector2 point);
    }
    [InputHandleBinding(typeof(InputTapClick))]
    public interface ITapClick : IInputHandle
    {
        void OnTapClick(Vector2 point);
    }
    [InputHandleBinding(typeof(InputPress))]
    public interface ITapPress : IInputHandle
    {
        void OnTapPress(Vector2 point);
    }
    [InputHandleBinding(typeof(InputDrag))]
    public interface IInputOnDrag : IInputHandle
    {
        void OnInputDrag(Vector2 point, Vector2 delta);
    }
    [InputHandleBinding(typeof(InputScrollScale))]
    public interface IInputScrollScale : IInputHandle
    {
        void OnInputScrollScale(float dt);
    }

    public class InputTapDown : BaseInput<ITapDown>
    {
        private Vector2 point;

        protected override void Handle(ITapDown t)
        {
            t.OnTapDown(point);
        }

        protected override bool IsKey()
        {
            if (IsUseTouch)
            {
                if (Input.touchCount != 1) return false;
                var touch = Input.GetTouch(0);
                if (touch.phase == TouchPhase.Began)
                {
                    point = touch.position;
                    return true;
                }
            }
            else
            {
                if (Input.GetMouseButtonDown(0))
                {
                    point = Input.mousePosition;
                    return true;
                }
            }
            return false;
        }
    }

    public class InputTapUp : BaseInput<ITapUp>
    {
        private Vector2 point;
        protected override void Handle(ITapUp t)
        {
            t.OnTapUp(point);
        }

        protected override bool IsKey()
        {
            if (IsUseTouch)
            {
                if (Input.touchCount != 1) return false;
                var touch = Input.GetTouch(0);
                if (touch.phase == TouchPhase.Ended)
                {
                    point = touch.position;
                    return true;
                }
            }
            else
            {
                if (Input.GetMouseButtonUp(0))
                {
                    point = Input.mousePosition;
                    return true;
                }
            }
            return false;
        }
    }

    public class InputTapClick : BaseInput<ITapClick>
    {
        private Vector2 point;
        private int distance;

        public InputTapClick() : base()
        {
            this.distance = InputManager.Instance.clickMaxDistance;
        }

        protected override void Handle(ITapClick t)
        {
            t.OnTapClick(point);
        }

        protected override bool IsKey()
        {
            if (IsUseTouch)
            {
                if (Input.touchCount != 1) return false;
                Touch t = Input.GetTouch(0);
                if (t.phase == TouchPhase.Began)
                    point = t.position;
                if (t.phase == TouchPhase.Ended)
                {
                    if (Vector2.Distance(point, t.position) > this.distance) return false;
                    point = t.position;
                    return true;
                }
            }
            else
            {
                if (Input.GetMouseButtonDown(0))
                    point = Input.mousePosition;
                if (Input.GetMouseButtonUp(0))
                {
                    if (Vector2.Distance(point, Input.mousePosition) > this.distance) return false;
                    point = Input.mousePosition;
                    return true;
                }
            }
            return false;
        }
    }

    public class InputPress : BaseInput<ITapPress>
    {
        private Vector2 point;

        protected override void Handle(ITapPress t)
        {
            t.OnTapPress(point);
        }

        protected override bool IsKey()
        {
            if (IsUseTouch)
            {
                if (Input.touchCount != 1) return false;
                Touch t = Input.GetTouch(0);
                if (t.phase == TouchPhase.Stationary || t.phase == TouchPhase.Moved)
                {
                    point = t.position;
                    return true;
                }
            }
            else
            {
                if (Input.GetMouseButton(0))
                {
                    point = Input.mousePosition;
                    return true;
                }
            }
            return false;
        }
    }

    public class InputDrag : BaseInput<IInputOnDrag>, ITapDown, ITapUp
    {
        private Vector2 point;
        private Vector2 delta;
        private Vector2 lastPoint;
        internal bool start = false;

        public InputDrag() : base()
        {
            InputManager.Instance.RegHandle(this);
        }

        public void OnTapDown(Vector2 point)
        {
            start = true;
            lastPoint = point;
        }

        public void OnTapUp(Vector2 point)
        {
            start = false;
        }

        protected override void Handle(IInputOnDrag t)
        {
            t.OnInputDrag(point, delta);
        }

        protected override bool IsKey()
        {
            if (IsUseTouch)
            {
                if (Input.touchCount != 1 || !start) return false;
                Touch t = Input.GetTouch(0);
                if (t.phase == TouchPhase.Moved)
                {
                    point = t.position;
                    delta = point - lastPoint;
                    if (delta == Vector2.zero) return false;
                    lastPoint = point;
                    return true;
                }
            }
            else
            {
                if (!start) return false;
                if (Input.GetMouseButton(0))
                {
                    point = Input.mousePosition;
                    delta = point - lastPoint;
                    if (delta == Vector2.zero) return false;
                    lastPoint = point;
                    return true;
                }

            }
            return false;
        }
    }

    public class InputScrollScale : BaseInput<IInputScrollScale>
    {
        private float doubleTouchDis = 0;
        private float screenWidth;

        private float scaleDelta;

        public InputScrollScale() : base()
        {
            screenWidth = InputManager.Instance.ScreenWidth;
        }

        protected override void Handle(IInputScrollScale t)
        {
            t.OnInputScrollScale(scaleDelta);
        }

        protected override bool IsKey()
        {
            float dv = 0;
            if (IsUseTouch)
            {
                if (Input.touchCount != 2)
                {
                    doubleTouchDis = 0;
                    return false;
                }
                float touchesDis = Vector2.Distance(Input.GetTouch(0).position, Input.GetTouch(1).position);
                if (doubleTouchDis == 0)
                    doubleTouchDis = touchesDis;
                else
                    dv = (touchesDis - doubleTouchDis) / screenWidth;
                doubleTouchDis = touchesDis;
            }
            else
            {
                dv = Input.GetAxis("Mouse ScrollWheel");
            }
            scaleDelta = dv;
            if (dv > 0 || dv < 0) return true;
            return false;
        }
    }
}
