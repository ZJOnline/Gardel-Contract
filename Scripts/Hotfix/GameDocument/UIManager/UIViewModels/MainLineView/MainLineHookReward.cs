using ETHotfix;
using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using ETHotfix.GameManager;

namespace ETHotfix
{

    [UIViewModel("MainLineHookReward", EnumUIType.Window)]
    public partial class MainLineHookReward : UIViewModelBase
    {
        protected override void OnAwake()
        {
            //Button_ButtonEx.onClick.Add(() =>
            //{
            //    GameDocument.Instance.MainLineManager.SettleOnHookReward();
            //    Hide();
            //});
            Btn_Close.onClick.Add(() => { Hide(); });
        }
        protected override void OnShow()
        {
            //GameDocument.Instance.MainLineManager.ClaimOnHookInfo();
            //GameDocument.Instance.MainLineManager.OnHookrewardUpdate += MainLineManager_OnHookrewardUpdate;
            MainLineManager_OnHookrewardUpdate();
        }

        private void MainLineManager_OnHookrewardUpdate()
        {
            //List<RewardView> rewardViews = new List<RewardView>();
            //foreach (var item in GameDocument.Instance.MainLineManager.Hookrewards)
            //{
            //    rewardViews.Add(new RewardView(item));
            //}
            //RewardNode.SetActive(rewardViews.Count > 0);
            //NoPanleTip_NoItemTip.gameObject.SetActive(rewardViews.Count == 0);
            //ScrollView_LoopListView.UpdateList<RewardView, RewardViewItem>(this, rewardViews);
            //ScrollView_LoopListView.MovePanelToItemIndex(0,0);
            //Button_ButtonEx.interactable = rewardViews.Count > 0;
            var Config = GameDocument.Instance.MainLineManager.GetConfigByNodePointId(GameDocument.Instance.MainLineManager.MainLineHookCheckNode);
            List<RewardView> RewardList = new List<RewardView>();
            if (Config != null)
            {
                //var resRewardList = CommonTools.GetRewardView(Config.onhookresourceoutput);
                RewardList = CommonTools.GetRewardView(Config.onhookrandompool);
            }
            ScrollView_LoopListView.UpdateList<RewardView, RewardViewItem>(this, RewardList);
            ScrollView_LoopListView.MovePanelToItemIndex(0, 0);
            NoPanleTip_NoItemTip.gameObject.SetActive(false);
            Button_ButtonEx.gameObject.SetActive(false);
        }



        protected override void OnHide()
        {
            //GameDocument.Instance.MainLineManager.OnHookrewardUpdate -= MainLineManager_OnHookrewardUpdate;
        }
    }


}
