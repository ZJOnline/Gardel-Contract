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
    public class CumulativeRechargeView : UIControllerBase
    {
        [UIFieldInit("LoopListView")]
        public UnityEngine.UI.ScrollRect LoopListView_ScrollRect;
        [UIFieldInit("LoopListView")]
        public SimpleRaycast LoopListView_SimpleRaycast;
        [UIFieldInit("LoopListView")]
        public SuperScrollView.LoopListView LoopListView_LoopListView;
        [UIFieldInit("BuyItem")]
        public ETHotfix.CumulativeRechargeItem BuyItem;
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




        private GeneralActivity activityInfo;
        protected override void OnAwake()
        {

        }
        protected override void OnShow()
        {
            if (LoopListView_LoopListView.IsInited)
                LoopListView_LoopListView.MovePanelToItemIndex(0, 0);
        }
        public void SetInfo(GeneralActivity activity)
        {
            activityInfo = activity;
            UpdateView();
        }
        void UpdateView()
        {
            if (activityInfo is Activity activity)
            {
                ActivityIcon_ActivityIconItem.SetData(activity);
                ActivityDesc_ActivityDescItem.SetData(activity);
            }

            LoopListView_LoopListView.UpdateList<IActivityMission, CumulativeRechargeItem>(this, activityInfo.MissionList, (it) =>
             {
                 it.recvAction = OnRecve;
                 it.UpdateDataAction = OnItemUpdateAction;
             });
        }
        private void OnItemUpdateAction()
        {
            UpdateView();
        }

        private async void OnRecve(IActivityMission obj)
        {
            ActivityMission activityMission = (ActivityMission)obj;
            var response = await activityMission.ClaimRewardAsync();
            if (response.RetCode_ == RetCodeEnum.RceSuccess)
            {

            }
            else
            {
                TipsView.ShowTipsView(response.RetCode_);
            }
        }
        private async void OnBuyItem(IActivityBuyItem obj)
        {
            var response = await obj.ClaimBuyAsync();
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