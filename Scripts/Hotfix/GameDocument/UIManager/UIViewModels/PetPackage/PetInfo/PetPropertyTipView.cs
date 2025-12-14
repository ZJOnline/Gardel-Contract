using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System;
using GameClass;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;

namespace ETHotfix
{
    [UIViewModel("PetPropertyTipView", EnumUIType.Window)]
    public partial class PetPropertyTipView : UIViewModelBase
    {
        private int popupFrame;
        private TweenerCore<Vector2, Vector2, VectorOptions> moveAni;

        public override bool Topmonst => true;

        protected override void OnAwake()
        {
            Mask.Alpha = 0;
        }

        protected override async ETTask OnWillHide() { }
        protected override void OnWillShow() { }

        /// <summary>
        /// 提示
        /// </summary>
        /// <param name="screenPos"></param>
        /// <param name="aligment"></param>
        /// <param name="offset"></param>
        /// <param name="skillId"></param>
        /// <param name="petStar"></param>
        public static void Pop(Vector3 screenPos, TextAnchor aligment, Vector2 offset, string tip)
        {
            GameDocument.Instance.UIManager.ShowUI<PetPropertyTipView>().SetTip(screenPos, aligment, offset, tip);
        }
        public void SetTip(Vector3 screenPos, TextAnchor aligment, Vector2 offset, string tip)
        {
            ContentTxt.text = tip;
            Vector2 pivot = FloatTipView.AnchorToPivot(aligment);
            PopTip(screenPos, pivot, offset);
        }
        public void PopTip(Vector3 screenPos, Vector2 pivot, Vector2 offset)
        {
            var contentRect = TipContentNode_AudioPlayer.gameObject.transform as RectTransform;
            bool needAnimation = contentRect.gameObject.activeSelf;


            var pos = GameDocument.Instance.UIManager.ScreenToWorldPos(screenPos);

            popupFrame = Time.frameCount;


            contentRect.gameObject.SetActive(true);

            pivot.x = 1 - pivot.x;
            pivot.y = 1 - pivot.y;
            contentRect.pivot = pivot;
            var startpos = contentRect.anchoredPosition;
            contentRect.position = pos;
            contentRect.anchoredPosition += offset;
            FloatTipView.ClampToScreenRect(gameObject.transform as RectTransform, contentRect);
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
    }
}