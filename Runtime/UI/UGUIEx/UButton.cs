using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GameFramework.UGUIEx
{
    public class UButton : Button
    {
        [Serializable]
        public class GraphicData
        {
            public Transition transition;
            public Graphic targetGraphic;
            public Animator targetAnim;

            public ColorBlock colors;
            public SpriteState spriteState;
            public AnimationTriggers animationTriggers;

            private Image mImage;
            public Image image
            {
                get
                {
                    if (!mImage) mImage = targetGraphic as Image;
                    return mImage;
                }
            }

#if UNITY_EDITOR
            public bool isShowProperty;
#endif
        }

        public List<GraphicData> graphicDataList;

        private static bool isSetHoldClick;
        private static ButtonClickedEvent OnHoldClickEvent = new();
        public static void SetHoldClickEvent(UnityAction action)
        {
            isSetHoldClick = true;
            OnHoldClickEvent.RemoveAllListeners();
            OnHoldClickEvent.AddListener(action);
        }
        public static void ClearHoldClickEvent()
        {
            isSetHoldClick = false;
            OnHoldClickEvent.RemoveAllListeners();
        }


        public int intParam;
        public string stringParam;
        public UnityEngine.Object objParam;
        public object anyParam;
        public UButtonGroup buttonGroup;
        [Tooltip("点击事件传递到下一层,不能两个都带穿透的叠加在一起,否则会死循环")]
        public bool isPenetrationNext;
        [Tooltip("是否可以劫持点击事件")]
        public bool isHoldClickEvent = true;
        private bool isUseHoldClick
        {
            get
            {
                return isHoldClickEvent && isSetHoldClick;
            }
        }
        private List<RaycastResult> raycastResults;
        private float clickTime;
        private Action onClickDown;
        private Action onClickUp;
        private bool isClickDown;
       

        protected override void Awake()
        {
            base.Awake();
            if (buttonGroup != null)
                buttonGroup.AddButton(this);

            raycastResults = new();
        }

        protected override void OnDestroy()
        {
            if (buttonGroup != null)
                buttonGroup.RemoveButton(this);
            base.OnDestroy();
        }

        protected override void InstantClearState()
        {
            base.InstantClearState();
            SetGraphicState(SelectionState.Normal);
        }

        protected override void DoStateTransition(SelectionState state, bool instant)
        {
            base.DoStateTransition(state, instant);
            if (!gameObject.activeInHierarchy)
                return;
            SetGraphicState(state, instant);
        }

        private void StartColorTween(SelectionState state, bool instant)
        {
            foreach (var gd in graphicDataList)
            {
                if (gd.targetGraphic == null) continue;
                Color color;
                switch (state)
                {
                    case SelectionState.Pressed:
                        color = gd.colors.pressedColor;
                        break;
                    case SelectionState.Normal:
                        color = gd.colors.normalColor;
                        break;
                    case SelectionState.Highlighted:
                        color = gd.colors.highlightedColor;
                        break;
                    case SelectionState.Selected:
                        color = gd.colors.selectedColor;
                        break;
                    case SelectionState.Disabled:
                        color = gd.colors.disabledColor;
                        break;
                    default:
                        color = Color.black;
                        break;
                }
                gd.targetGraphic.CrossFadeColor(color, instant ? 0f : gd.colors.fadeDuration, true, true);
            }
        }

        void TriggerAnimation(SelectionState state)
        {
            foreach (var gd in graphicDataList)
            {
                var animator = gd.targetAnim;
                if (animator == null || !animator.isActiveAndEnabled || !animator.hasBoundPlayables)
                    continue;
                string triggername;
                switch (state)
                {
                    case SelectionState.Pressed:
                        triggername = gd.animationTriggers.pressedTrigger;
                        break;
                    case SelectionState.Normal:
                        triggername = gd.animationTriggers.normalTrigger;
                        break;
                    case SelectionState.Highlighted:
                        triggername = gd.animationTriggers.highlightedTrigger;
                        break;
                    case SelectionState.Selected:
                        triggername = gd.animationTriggers.selectedTrigger;
                        break;
                    case SelectionState.Disabled:
                        triggername = gd.animationTriggers.disabledTrigger;
                        break;
                    default:
                        triggername = string.Empty;
                        break;
                }
                if (string.IsNullOrEmpty(triggername)) continue;
                animator.ResetTrigger(animationTriggers.normalTrigger);
                animator.ResetTrigger(animationTriggers.highlightedTrigger);
                animator.ResetTrigger(animationTriggers.pressedTrigger);
                animator.ResetTrigger(animationTriggers.selectedTrigger);
                animator.ResetTrigger(animationTriggers.disabledTrigger);
                animator.SetTrigger(triggername);
            }
        }

        void DoSpriteSwap(SelectionState state)
        {
            foreach (var gd in graphicDataList)
            {
                if (gd.image == null) continue;
                Sprite sprite = null;
                switch (state)
                {
                    case SelectionState.Pressed:
                        sprite = gd.spriteState.pressedSprite;
                        break;
                    case SelectionState.Normal:
                        break;
                    case SelectionState.Highlighted:
                        sprite = gd.spriteState.highlightedSprite;
                        break;
                    case SelectionState.Selected:
                        sprite = gd.spriteState.selectedSprite;
                        break;
                    case SelectionState.Disabled:
                        sprite = gd.spriteState.disabledSprite;
                        break;
                }
                gd.image.overrideSprite = sprite;
            }
        }

        private void SetGraphicState(SelectionState state, bool instant = false)
        {
            if (graphicDataList == null) return;

            switch (transition)
            {
                case Transition.Animation:
                    TriggerAnimation(state);
                    break;
                case Transition.ColorTint:
                    StartColorTween(state, instant);
                    break;
                case Transition.SpriteSwap:
                    DoSpriteSwap(state);
                    break;
            }
        }

        public override void OnPointerDown(PointerEventData eventData)
        {
            base.OnPointerDown(eventData);

            if (!IsActive() || !IsInteractable())
                return;
            isClickDown = true;
            onClickDown?.Invoke();
        }

        public override void OnPointerUp(PointerEventData eventData)
        {
            base.OnPointerUp(eventData);

            if (!IsActive() || !IsInteractable())
            {
                if (isClickDown)
                {
                    isClickDown = false;
                    onClickUp?.Invoke();
                }
                return;
            }
            isClickDown = false;
            onClickUp?.Invoke();
        }

        public override void OnPointerClick(PointerEventData eventData)
        {
            ButtonClickedEvent mOnClick = null;
            bool b = isUseHoldClick;
            if (b)
            {
                mOnClick = onClick;
                onClick = OnHoldClickEvent;
            }
            base.OnPointerClick(eventData);

            if (b) onClick = mOnClick;

            if (!isPenetrationNext) return;
            if (Time.time - clickTime < 0.01f) return;
            clickTime = Time.time;

            EventSystem.current.RaycastAll(eventData, raycastResults);
            if (raycastResults.Count < 2)                
                return;
            ExecuteEvents.Execute(raycastResults[1].gameObject, eventData, ExecuteEvents.pointerClickHandler);
        }

        public void OnClickDown(Action on)
        {
            onClickDown = on;
        }

        public void OnClickUp(Action on)
        {
            onClickUp = on;

        }
    }
}
