using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using static ETHotfix.LoopListViewHelper;
using SuperScrollView;
using System;

namespace ETHotfix
{
    public class GiftPackController : UIControllerBase
    {
        [UIFieldInit("ScrollView")]
        public UnityEngine.UI.ScrollRect ScrollView_ScrollRect;
        [UIFieldInit("ScrollView")]
        public SuperScrollView.LoopListView ScrollView_LoopListView;
        [UIFieldInit("LeftBtn")]
        public UnityEngine.UI.Image LeftBtn_Image;
        [UIFieldInit("LeftBtn")]
        public ButtonEx LeftBtn_ButtonEx;
        [UIFieldInit("RightBtn")]
        public UnityEngine.UI.Image RightBtn_Image;
        [UIFieldInit("RightBtn")]
        public Coffee.UIExtensions.UIFlip RightBtn_UIFlip;
        [UIFieldInit("RightBtn")]
        public ButtonEx RightBtn_ButtonEx;

        private LoopListOption listOption;
        protected override void OnAwake()
        {
            LeftBtn_ButtonEx.onClick.Add(() => { listOption.RollToLastPage(); });
            RightBtn_ButtonEx.onClick.Add(() => { listOption.RollToNextPage(); });
            ScrollView_LoopListView.mOnSnapNearestChanged += OnSnapNearestChanged;
        }

        private void OnSnapNearestChanged(LoopListView arg1, LoopListViewItem arg2)
        {
            int curNearestItemIndex = ScrollView_LoopListView.CurSnapNearestItemIndex;
            LeftBtn_ButtonEx.gameObject.SetActive(curNearestItemIndex >= 1);
            RightBtn_ButtonEx.gameObject.SetActive(curNearestItemIndex + 1 < ScrollView_LoopListView.ItemTotalCount);
        }

        protected override void OnShow()
        {
            GameDocument.Instance.NewBeeGiftManager.OnNewBeeGiftUpdate += NewBeeGiftManager_OnNewBeeGiftUpdate;
            NewBeeGiftManager_OnNewBeeGiftUpdate();
        }

        protected override void OnHide()
        {
            GameDocument.Instance.NewBeeGiftManager.OnNewBeeGiftUpdate -= NewBeeGiftManager_OnNewBeeGiftUpdate;
        }

        private void NewBeeGiftManager_OnNewBeeGiftUpdate()
        {
            var inofs = GameDocument.Instance.NewBeeGiftManager.NewBeeGiftInfos;
            listOption = ScrollView_LoopListView.UpdateList<NewBeeGiftInfo, RechargeGiftItem>(this, inofs, (tem) =>
            {
                tem.Action = ClickBuy;
            });
            listOption.SetPageMode();
        }

        private void ClickBuy(NewBeeGiftInfo giftinfo, bool isBuy)
        {
            if (giftinfo != null)
            {
                GameDocument.Instance.NewBeeGiftManager.BuyNewBeeGift(giftinfo.GiftId);
            }
        }
    }
}
