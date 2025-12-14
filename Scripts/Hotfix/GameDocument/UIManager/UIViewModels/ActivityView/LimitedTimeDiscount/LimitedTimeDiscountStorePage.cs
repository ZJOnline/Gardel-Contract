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
using SuperScrollView;
using GPCommon;

namespace ETHotfix
{
    public class LimitedTimeDiscountStorePage : UIControllerBase
    {
        [UIFieldInit("LoopListView")]
        LoopListView loopListView;

        [UIFieldInit("ActivityIcon")]
        public ETHotfix.ActivityIconItem ActivityIcon_ActivityIconItem;
        [UIFieldInit("ActivityIcon")]
        public UnityEngine.UI.ContentSizeFitter ActivityIcon_ContentSizeFitter;
        [UIFieldInit("ActivityIcon")]
        public UnityEngine.UI.LayoutElement ActivityIcon_LayoutElement;
        [UIFieldInit("ActivityDesc")]
        public UnityEngine.UI.VerticalLayoutGroup ActivityDesc_VerticalLayoutGroup;
        [UIFieldInit("ActivityDesc")]
        public ETHotfix.ActivityDescItem ActivityDesc_ActivityDescItem;
        [UIFieldInit("ActivityDesc")]
        public UnityEngine.UI.ContentSizeFitter ActivityDesc_ContentSizeFitter;
        [UIFieldInit("ActivityDesc")]
        public UnityEngine.UI.LayoutElement ActivityDesc_LayoutElement;
        LimitedTimeDiscountStoreActivity activityInfo;
        protected override void OnAwake()
        {

        }
        protected override void OnShow()
        {
            if (loopListView.IsInited)
                loopListView.MovePanelToItemIndex(0, 0);
        }
        public void SetInfo(LimitedTimeDiscountStoreActivity activity)
        {
            activityInfo = activity;
            UpdateView();
        }
        void UpdateView()
        {
            activityInfo.SortList();
            if (activityInfo is Activity activity)
            {
                ActivityIcon_ActivityIconItem.SetData(activity);
                ActivityDesc_ActivityDescItem.SetData(activity);
            }
            List<ActivityBuyItem> activityBuyItems = activityInfo.GetShopShells();
            loopListView.UpdateList<ActivityBuyItem, LimitedTimeDicountActivityItem>(this, activityBuyItems, (it) =>
            {
                it.recvAction = OnBuyItem;
                it.UpdateDataAction = OnItemUpdateAction;
            });
        }
        private void OnItemUpdateAction()
        {
            UpdateView();
        }
        private async void OnBuyItem(ActivityBuyItem obj,int count)
        {
            var response = await obj.ClaimBuyAsync(count);
            if (response.RetCode_ == RetCodeEnum.RceSuccess)
            {

            }
            else
            {
                TipsView.ShowTipsView(response.RetCode_);
            }
        }
    }
}