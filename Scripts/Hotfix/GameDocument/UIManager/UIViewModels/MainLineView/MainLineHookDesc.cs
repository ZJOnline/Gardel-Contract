using ETHotfix;
using ETHotfix.GameManager;
using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix;
using ETModel;
using GPCommon;
using GameClass.UI;

namespace ETHotfix
{
    [UIViewModel("MainLineHookDesc", EnumUIType.Window)]
    public partial class MainLineHookDesc : UIViewModelBase,IRevertableUI
    {
        private GPCommon.Timer timer;
        protected override void OnAwake()
        {
            MainLineHookRewardViewItem2_MainLineHookRewardViewItem.SetType(Proto.RewardTypeEnum.RteGold);
            MainLineHookRewardViewItem22_MainLineHookRewardViewItem.SetType(Proto.RewardTypeEnum.RteItem);
            MainLineHookRewardViewItem23_MainLineHookRewardViewItem.SetType(Proto.RewardTypeEnum.RteExp);
            //MainLineHookRewardViewItem23_MainLineHookRewardViewItem.gameObject.SetActive(false);
            Btn_Close.onClick.Add(() => { Hide();});

            Button_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.MainLineManager.SettleOnHookReward();
                Hide();
            });

            Button_FunctionType.onClick.Add(() =>
            {
                CommonTools.FunctionUnLcokTips(Button_FunctionType.enumType);
            });
            Button_FunctionType.SetLockStatus(CommonTools.FunctionUnLcokStatus(Button_FunctionType.enumType, GameDocument.Instance.PlayerManager.FunctionUnlockAnimation));


            RewardBtn_ButtonEx.onClick.Add(()=> 
            {
                GameDocument.Instance.UIManager.ShowUI<MainLineHookReward>();
            });
        }
        //protected override void OnShow()
        //{
        //    var Config = GameDocument.Instance.MainLineManager.GetConfigByNodePointId(GameDocument.Instance.MainLineManager.MainLineHookCheckNode);
        //    List<RewardView> RewardList = new List<RewardView>();
        //    if (Config != null)
        //    {
        //        var resRewardList = CommonTools.GetRewardView(Config.onhookresourceoutput);
        //        RewardList = CommonTools.GetRewardView(Config.onhookrandompool);
        //    }
        //    ScrollView_LoopListView.UpdateList<RewardView, RewardViewItem>(this, RewardList);
        //    ScrollView_LoopListView.MovePanelToItemIndex(0, 0);
        //}
        protected override void OnShow()
        {
            GameDocument.Instance.MainLineManager.ClaimOnHookInfo();
            GameDocument.Instance.MainLineManager.OnHookrewardUpdate += MainLineManager_OnHookrewardUpdate;
            GameDocument.Instance.MainLineManager.OnSettleOnHookRewardUpdate += MainLineManager_OnSettleOnHookRewardUpdate;
            MainLineManager_OnHookrewardUpdate();
            MainLineManager_OnSettleOnHookRewardUpdate();
        }

        private void MainLineManager_OnHookrewardUpdate()
        {
            List<RewardView> rewardViews = new List<RewardView>();

            var addition = CommonTools.GetRewardView(GameDocument.Instance.PlayerManager.VipAddition.onhookexaddtion);

            foreach (var item in GameDocument.Instance.MainLineManager.Hookrewards)
            {
                rewardViews.Add(new RewardView(item));
            }
            //RewardNode.gameObject.SetActive(rewardViews.Count > 0);
            NoPanleTip.gameObject.SetActive(rewardViews.Count == 0);
            ScrollView_LoopListView.UpdateList<RewardView, RewardViewItem>(this, rewardViews);
            ScrollView_LoopListView.MovePanelToItemIndex(0, 0);
            Button_ButtonEx.interactable = !GameDocument.Instance.PlayerManager.FunctionLockStatus(Proto.EnumFunction.AutoOnHook)&&  rewardViews.Count > 0;
            EventManager.Dispatch(HotfixEventId.OnHookRewardViewUpdate);
        }
        protected override void OnHide()
        {
            GameDocument.Instance.MainLineManager.OnHookrewardUpdate -= MainLineManager_OnHookrewardUpdate;
            GameDocument.Instance.MainLineManager.OnSettleOnHookRewardUpdate -= MainLineManager_OnSettleOnHookRewardUpdate;
            timer.TryKill();
        }

        private void MainLineManager_OnSettleOnHookRewardUpdate()
        {
            if (!GameDocument.Instance.PlayerManager.FunctionLockStatus( Proto.EnumFunction.AutoOnHook))
            {
                var timeSpace = CommonTools.ServerTime - GameDocument.Instance.MainLineManager.StartOnHookTime;
                var Maxhour = GameDocument.Instance.PlayerManager.VipAddition.onhooktime;
                timer.TryKill();
                if (timeSpace.TotalHours < Maxhour)
                {
                    var totalSpan = new System.TimeSpan(Maxhour, 0, 0);
                    timer = GPCommon.Timer.Repeat((float)totalSpan.TotalSeconds, 1f, ShowTime);
                }
                ShowTime();
            }

        }

        private void ShowTime()
        {
            var Maxhour = GameDocument.Instance.PlayerManager.VipAddition.onhooktime;
            var timeSpace = CommonTools.ServerTime - GameDocument.Instance.MainLineManager.StartOnHookTime;

            if (timeSpace.TotalHours < Maxhour)
            {
                Time.text = timeSpace.ToStr(ShowTimeType.AutoHourMinuteSecond).ColoredByUse(ByUseColor.Sufficient);
                GameDocument.Instance.RedNoticeManager.SetNodeStateFalse(RedTreeNodeName.MAINLINEQUICKHOOK_LEAF);
            }
            else
            {
                Time.text = ($"{Maxhour:00}:00").ColoredByUse(ByUseColor.Insufficient);
            }
        }

        public void RevertUI()
        {
            GameDocument.Instance.MainLineManager.ClaimOnHookInfo();
        }
    }


}
