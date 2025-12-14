using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;

namespace ETHotfix
{
    [UIViewModel("ForeignInvasionRewardView", EnumUIType.Window)]
    public partial class ForeignInvasionRewardView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
        }

        protected override void OnShow()
        {
            RewardScrollView_LoopListView.UpdateList<NewForeignInvasionRankingReward,ForeignInvasionRewardItem>(this,GameDocument.Instance.ForeignInvasionManager.RankingRewardsConfig);
            Value_Text.text=GameDocument.Instance.ForeignInvasionManager.SelfRank != -1 ? GameDocument.Instance.ForeignInvasionManager.SelfRank.ToString() : GameDocument.Instance.StrLib[1068];
        }
    }
}
