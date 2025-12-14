using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    [UIViewModel("RankActivityRewardView", EnumUIType.Window)]
    public partial class RankActivityRewardView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
        }

        public void SetupData(RankActivity activity)
        {
            RewardList_LoopListView.UpdateList<RankRewardData, MistRankView_RewardItem>(this, activity.RankRewardList);
        }
        public void SetupData(GeneralWithRankActivity activity)
        {
            RewardList_LoopListView.UpdateList<RankRewardData, MistRankView_RewardItem>(this, activity.RankRewardList);
        }
    }
}
