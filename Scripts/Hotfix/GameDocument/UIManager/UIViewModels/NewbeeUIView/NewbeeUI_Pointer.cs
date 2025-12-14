using DG.Tweening;
using ETHotfix.UI;
using ETModel;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static UnityEngine.EventSystems.EventTrigger;

namespace ETHotfix
{
    public partial class NewbeeUI_Pointer : UIControllerBase, IUILateUpdator
    {
        private static readonly int SHADERPARAM_HOLLOWLENGTH = Shader.PropertyToID("_HollowLength");
        private static readonly int SHADERPARAM_LIGHTLERP = Shader.PropertyToID("_LightLerp");
        private static readonly int SHADERPARAM_TEXWIDTH = Shader.PropertyToID("_TexWidth");
        private static readonly int SHADERPARAM_TEXHEIGHT = Shader.PropertyToID("_TexHeight");
        private static readonly int SHADERPARAM_LIGHTPOSX = Shader.PropertyToID("_LightPosX");
        private static readonly int SHADERPARAM_LIGHTPOSY = Shader.PropertyToID("_LightPosY");

        [UIFieldInit("MaskNode")]
        public CanvasGroup MaskNode;
        [UIFieldInit("MaskNode")]
        public Button MaskBtnRegion;
        [UIFieldInit("StyleList")]
        public List<NewbeeUI_PointerController> StyleList;
        [UIFieldInit("Left")]
        public RectTransform Left;
        [UIFieldInit("Right")]
        public RectTransform Right;
        [UIFieldInit("Top")]
        public RectTransform Top;
        [UIFieldInit("Bottom")]
        public RectTransform Bottom;
        [UIFieldInit("visual")]
        public Transform root;
        [UIFieldInit("visual")]
        public CanvasGroup rootCanvas;
        [UIFieldInit("Border")]
        public RectTransform Border;
        [UIFieldInit("HollowCraft")]
        public RawImage HollowImg;
        [UIFieldInit("MaskNode")]
        public CurveData MaskShakeCurve;

        public Func<ETTask<GameObject>> TargetFinder { get; private set; }
        Vector2 ScreenRect;
        RectTransform Target;
        float m_hollowRadius;
        private Vector2 m_pointerOffset;

        protected override void OnAwake()
        {
            HollowImg.material = new Material(HollowImg.material);
            ScreenRect = (gameObject.transform as RectTransform).rect.size;
            MaskBtnRegion.onClick.Add(OnClickMask);
        }

        private void OnClickMask()
        {
            EventManager.Dispatch(HotfixEventId.OnClickPointerUIInvalidRegion);
        }

        public async ETTask SetTarget(
            Func<ETTask<GameObject>> targetFinder,
            bool needMask,
            bool clickTarget,
            float maskAlpha,
            int describTxt,
            Vector2 describTxtOffset,
            float pointAngle,
            Vector2 pointerOffset,
            Vector2 ArrowPointerOffset,
            int useStyleIndex,
            bool setMirror,
            bool forceWaitButtonClick,
            float hollowRadius,
            float hollowLerp,
            float effectScale,
            bool disableUIEventUntilFindTarget,
            int audioId,
            float delayShow
            )
        {
            rootCanvas.alpha = 1;

            if (disableUIEventUntilFindTarget && needMask)
                GameDocument.Instance.UIManager.EnableUI = false;

            m_hollowRadius = hollowRadius;
            m_pointerOffset = pointerOffset;
            root.gameObject.SetActive(false);
            TargetFinder = targetFinder;
            var targetGo = await TargetFinder.Invoke();
            Target = targetGo.transform as RectTransform;

            if (disableUIEventUntilFindTarget && needMask && GameDocument.Instance.UIManager.EnableUI == false)
                GameDocument.Instance.UIManager.EnableUI = true;

            if (gameObject == null) return;

            //设置蒙版
            MaskNode.gameObject.SetActive(needMask);
            MaskNode.blocksRaycasts = true;
            MaskNode.alpha = maskAlpha;
            //设置蒙版范围
            UpdateMaskPosition();
            root.gameObject.SetActive(true);
            //设置镂空区域参数
            if (needMask)
            {
                HollowImg.material.SetFloat(SHADERPARAM_HOLLOWLENGTH, hollowRadius);
                HollowImg.material.SetFloat(SHADERPARAM_LIGHTLERP, hollowLerp);
            }

            //设置指针风格
            for (int i = 0; i < StyleList.Count; i++)
            {
                StyleList[i].gameObject.SetActive(false);
            }
            if (StyleList.Count < useStyleIndex) useStyleIndex = 0;
            DelayShow(delayShow);
            await StyleList[useStyleIndex].SetTarget(targetFinder, clickTarget, describTxt, audioId, delayShow, describTxtOffset, pointAngle, pointerOffset+ArrowPointerOffset, setMirror, forceWaitButtonClick, effectScale);
            if (root != null && root.gameObject != null)
                root.gameObject.SetActive(false);
        }

        async void DelayShow(float delayTime)
        {
            if (delayTime == 0) return;

            rootCanvas.alpha = 0;
            await delayTime;
            if (rootCanvas != null && rootCanvas.gameObject != null)
                rootCanvas.alpha = 1;
        }

        private async void UpdateMaskPosition()
        {
            if (!MaskNode.gameObject.activeSelf) return;

            if (Target == null || !Target.gameObject.activeInHierarchy)
            {
                Hide();
                var go = await TargetFinder.Invoke();
                if (gameObject == null) return;
                Target = go.transform as RectTransform;
                Show();
            }

            if (Target != null && Target.gameObject.activeInHierarchy)
            {
                //设置蒙版范围
                var targetWidth = Target.rect.width;
                var targetHeight = Target.rect.height;
                var pos = gameObject.transform.InverseTransformPoint(Target.position);
                var screenPos = (Vector2)pos + ScreenRect / 2;
                float left = screenPos.x - targetWidth / 2f + GameDocument.Instance.UIManager.CutoffRange;
                float right = ScreenRect.x - (screenPos.x + targetWidth / 2f) + GameDocument.Instance.UIManager.CutoffRange;
                float bottom = screenPos.y - targetHeight / 2f;
                float top = ScreenRect.y - (screenPos.y + targetHeight / 2f);
                var fixPivot = (Target.pivot - Vector2.one * 0.5f);
                left -= fixPivot.x * targetWidth; right += fixPivot.x * targetWidth;
                bottom -= fixPivot.y * targetHeight; top += fixPivot.y * targetHeight;

                Left.sizeDelta = new Vector2(left, Left.sizeDelta.y);
                Right.sizeDelta = new Vector2(right, Right.sizeDelta.y);
                Top.offsetMin = new Vector2(left, Top.offsetMin.y);
                Top.offsetMax = new Vector2(-right, Top.offsetMax.y);
                Top.sizeDelta = new Vector2(Top.sizeDelta.x, top);
                Bottom.offsetMin = new Vector2(left, Bottom.offsetMin.y);
                Bottom.offsetMax = new Vector2(-right, Bottom.offsetMax.y);
                Bottom.sizeDelta = new Vector2(Top.sizeDelta.x, bottom);
            }

            if (Border != null && Border.gameObject.activeSelf)
            {
                Border.position = Target.position;
                Border.sizeDelta = Target.sizeDelta;
                Border.pivot = Target.pivot;
            }

            //设置镂空范围相关参数
            var hollowRootRect = new Vector2(HollowImg.rectTransform.rect.width, HollowImg.rectTransform.rect.height);
            HollowImg.material.SetFloat(SHADERPARAM_TEXWIDTH, hollowRootRect.x);
            HollowImg.material.SetFloat(SHADERPARAM_TEXHEIGHT, hollowRootRect.y);
            var localPos = (Vector2)HollowImg.rectTransform.InverseTransformPoint(Target.position);
            localPos.x -= Target.rect.width * (Target.pivot.x - 0.5f);
            localPos.y -= Target.rect.height * (Target.pivot.y - 0.5f);
            localPos += m_pointerOffset;
            localPos += hollowRootRect / 2;
            localPos /= hollowRootRect;
            HollowImg.material.SetFloat(SHADERPARAM_LIGHTPOSX, localPos.x);
            HollowImg.material.SetFloat(SHADERPARAM_LIGHTPOSY, localPos.y);
        }

        public void OnLateUpdate()
        {
            UpdateMaskPosition();

            UpdateAutoShow();
        }

        public string ViewModelName { get; set; }
        public List<string> Path { get; set; }
        public bool HideWhenTargetShow { get; set; }
        private void UpdateAutoShow()
        {
            if (string.IsNullOrEmpty(ViewModelName)) return;

            if (GameDocument.Instance.UIManager.GetTopUIViewModelNameInWindowRoot() == ViewModelName)
            {
                if (Path != null && Path.Count > 0)
                {
                    var targetGo = GameDocument.Instance.NewbeeGuideManager.GetUIObjectByPath(ViewModelName, Path);
                    if (targetGo != null && HideWhenTargetShow != targetGo.activeInHierarchy)
                        gameObject.transform.localScale = Vector3.one;
                    else
                        gameObject.transform.localScale = Vector3.zero;
                }
                else
                {
                    gameObject.transform.localScale = Vector3.one;
                }
            }
            else
            {
                gameObject.transform.localScale = Vector3.zero;
            }
        }
    }
}
