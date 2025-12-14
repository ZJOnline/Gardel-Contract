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
    [UIViewModel("TreasureChestFloatTipView", EnumUIType.Window)]
    public partial class TreasureChestFloatTipView : UIViewModelBase
    {
        private int popupFrame;
        //private TweenerCore<Vector2, Vector2, VectorOptions> moveAni;

        public override bool Topmonst => false;

        protected override void OnAwake()
        {
            Mask.Alpha = 0;
            TreasureChestNode_TreasureChestNode.Hide();
        }

        protected override async ETTask OnWillHide() { }
        protected override void OnWillShow() { }

        /// <summary>
        ///  物品配置型宝箱提示(根据id显示title)
        /// </summary>
        /// <param name="screenPos"></param>
        /// <param name="aligment"></param>
        /// <param name="offset"></param>
        /// <param name="id"></param>
        public static void PopTreasureChest(Vector3 screenPos, TextAnchor aligment, Vector2 offset, int id)
        {
            GameDocument.Instance.UIManager.ShowUI<TreasureChestFloatTipView>().SetTip(screenPos, aligment, offset, id, null);
        }
        public void SetTip(Vector3 screenPos, TextAnchor aligment, Vector2 offset, int id, string title)
        {
            Vector2 pivot = FloatTipView.AnchorToPivot(aligment);
            PopTreasureChestTip(screenPos, pivot, offset, () => TreasureChestNode_TreasureChestNode.SetData(id));
        }
        /// <summary>
        /// 自定义组装宝箱提示（根据传入参数显示title）
        /// </summary>
        /// <param name="screenPos"></param>
        /// <param name="aligment"></param>
        /// <param name="offset"></param>
        /// <param name="skillId"></param>
        /// <param name="petStar"></param>
        public static void PopTreasureChest(Vector3 screenPos, TextAnchor aligment, Vector2 offset, List<GameManager.TreasureChestShowItemData> list, int needUseLvl, string title)
        {
            GameDocument.Instance.UIManager.ShowUI<TreasureChestFloatTipView>().SetTip(screenPos, aligment, offset, list, needUseLvl, title);
        }
        public void SetTip(Vector3 screenPos, TextAnchor aligment, Vector2 offset, List<GameManager.TreasureChestShowItemData> list, int needUseLvl, string title)
        {
            Vector2 pivot = FloatTipView.AnchorToPivot(aligment);
            PopTreasureChestTip(screenPos, pivot, offset, () => TreasureChestNode_TreasureChestNode.SetData(list, needUseLvl, title));
        }

        public void PopTreasureChestTip(Vector3 screenPos, Vector2 pivot, Vector2 offset, System.Func<RectTransform> getRectTransform)
        {
            //bool needAnimation = contentRect.gameObject.activeSelf;

            TreasureChestNode_TreasureChestNode.Show();
            var contentRect = getRectTransform?.Invoke();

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

            //if (moveAni != null)
            //{
            //    moveAni.Kill();
            //    moveAni = null;
            //}
            //if (needAnimation)
            //{
            //    contentRect.anchoredPosition = startpos;
            //    moveAni = ILDotween.To(
            //        () => contentRect.anchoredPosition,
            //        (value) => contentRect.anchoredPosition = value,
            //        endPos,
            //        0.2f).SetEase(Ease.InOutQuart);
            //}
        }
    }
}
