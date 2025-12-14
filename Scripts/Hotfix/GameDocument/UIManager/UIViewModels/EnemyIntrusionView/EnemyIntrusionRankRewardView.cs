using ETHotfix;
using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using ETHotfix.GameManager;
using Excel;

namespace ETHotfix
{
    [UIViewModel("EnemyIntrusionRankRewardView", EnumUIType.Window)]
    public partial class EnemyIntrusionRankRewardView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Close.onClick.Add(() => Hide());
        }
        protected override void OnShow()
        {
            var manager = GameDocument.Instance.EnemyIntrusionManager;
            RewardScrollView_LoopListView.UpdateList<ForeignInvasionRankingReward, EnemyIntrusionRankRewardItem>(this, manager.ForeignInvasionRankingRewards);
            //var item = manager.ForeignInvasionRankingRewards[manager.ForeignInvasionRankingRewards.Count - 1];
            //if (GameDocument.Instance.EnemyIntrusionManager.rankInfo != null && GameDocument.Instance.EnemyIntrusionManager.rankInfo.RankNum != 0)
            //{
            //    foreach (var reward in manager.ForeignInvasionRankingRewards)
            //    {
            //        if (GameDocument.Instance.EnemyIntrusionManager.rankInfo.RankNum>=reward.startranking&&
            //            GameDocument.Instance.EnemyIntrusionManager.rankInfo.RankNum <= reward.endranking)
            //        {
            //            item = reward;
            //            break;
            //        }
            //    }
            //}
            //if (item != null)
            //{
            //    var listReward = CommonTools.GetRewardView(item.rewards);
            //    for (int i = 0; i < CommItem.Count; i++)
            //    {
            //        CommItem[i].gameObject.SetActive(i < listReward.Count);
            //        if (i < item.rewards.Count)
            //        {
            //            CommItem[i].SetRewardView(listReward[i]);
            //        }
            //    }
            //}
        }
    }
}

