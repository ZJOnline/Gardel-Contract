using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using ETModel;
using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    [UIViewModel("FloatTipView", EnumUIType.Window)]
    public partial class FloatTipView : UIViewModelBase, IUIUpdator
    {
        private int popupFrame;
        private TweenerCore<Vector2, Vector2, VectorOptions> moveAni;
        public override bool Topmonst => true;

        protected override void OnAwake()
        {
            Mask.EnableRaycast = false;
            Mask.Visible = false;
            TipContentNode_VerticalLayoutGroup.gameObject.SetActive(false);
        }

        protected override async ETTask OnWillHide() { }
        protected override void OnWillShow() { }
        #region 文字提示
        public static void PopText(Vector3 screenPos, TextAnchor aligment, Vector2 offset, string content, string title = null)
        {
            Vector2 pivot = AnchorToPivot(aligment);
            GameDocument.Instance.UIManager.ShowUI<FloatTipView>().PopupTextTip(screenPos, pivot, offset, content, title);
        }

        public static void PopText(Vector3 screenPos, TextAnchor aligment, Vector2 offset, int contentStrId, int titleStrId = 0)
        {
            if (contentStrId == 0)
                return;

            //if (titleStrId == -1)//由于ilruntime 5个参数的委托有bug，暂时用TitleStrID = -1表示称号
            //{
            //    TitleFloatTipView.PopView(screenPos, aligment, offset, contentStrId);
            //    return;
            //}
            //if (titleStrId == -2)
            //{
            //    InscriptionFloatTipView.PopView(screenPos, aligment, offset, contentStrId);
            //    return;
            //}

            string content = GameDocument.Instance.StrLib[contentStrId];
            string title = titleStrId != 0 ? GameDocument.Instance.StrLib[titleStrId] : null;
            PopText(screenPos, aligment, offset, content, title);
        }

        public void PopupTextTip(Vector3 screenPos, Vector2 pivot, Vector2 offset, string content, string title = null)
        {
            var contentRect = TipContentNode_VerticalLayoutGroup.transform as RectTransform;
            bool needAnimation = contentRect.gameObject.activeSelf;

            TipContentNode_VerticalLayoutGroup.gameObject.SetActive(false);

            var pos = GameDocument.Instance.UIManager.ScreenToWorldPos(screenPos);

            popupFrame = Time.frameCount;

            contentRect.gameObject.SetActive(true);

            TitleTxt.gameObject.SetActive(!string.IsNullOrEmpty(title));
            TitleTxt.text = title;
            ContentTxt.text = content;
            pivot.x = 1 - pivot.x;
            pivot.y = 1 - pivot.y;
            contentRect.pivot = pivot;
            var startpos = contentRect.anchoredPosition;
            contentRect.position = pos;
            contentRect.anchoredPosition += offset;
            ClampToScreenRect(gameObject.transform as RectTransform, contentRect);
            var endPos = contentRect.anchoredPosition;

            if (moveAni != null)
            {
                moveAni.Kill();
                moveAni = null;
            }
            if (needAnimation)
            {
                contentRect.anchoredPosition = startpos;
                moveAni = ILDotween.To(
                    () => contentRect.anchoredPosition,
                    (value) => contentRect.anchoredPosition = value,
                    endPos,
                    0.2f).SetEase(Ease.InOutQuart);
            }
        }

        #endregion



        public static void ClampToScreenRect(RectTransform viewRect, RectTransform rectTrans)
        {
            Canvas.ForceUpdateCanvases();
            TransObjUtil.FixPositionInView(viewRect, rectTrans);
        }

        public void OnUpdate()
        {
            if (popupFrame != Time.frameCount)//当前帧为弹出帧时,不响应关闭逻辑
            {
                if (Input.GetMouseButtonUp(0))
                {
                    TipContentNode_ContentSizeFitter.gameObject.SetActive(false);
                }
            }
        }

        public static Vector2 AnchorToPivot(TextAnchor anchor)
        {
            switch (anchor)
            {
                case TextAnchor.LowerCenter:
                    return new Vector2(.5f, 0);
                case TextAnchor.LowerLeft:
                    return new Vector2(0, 0);
                case TextAnchor.LowerRight:
                    return new Vector2(1, 0);
                case TextAnchor.MiddleCenter:
                    return new Vector2(.5f, .5f);
                case TextAnchor.MiddleLeft:
                    return new Vector2(0, .5f);
                case TextAnchor.MiddleRight:
                    return new Vector2(1, .5f);
                case TextAnchor.UpperCenter:
                    return new Vector2(.5f, 1);
                case TextAnchor.UpperLeft:
                    return new Vector2(0, 1);
                case TextAnchor.UpperRight:
                    return new Vector2(1, 1);
                default:
                    return new Vector2(.5f, .5f);
            }
        }
    }
}
