using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using static ETHotfix.GameManager.PointInstancePlan;
using System.Linq;

namespace ETHotfix
{
    [UIViewModel("PointInstanceRewardView", EnumUIType.Window)]
    public partial class PointInstanceRewardView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
        }

        protected override void OnShow()
        {
            ScoreValue_Text.text = GameDocument.Instance.PoinInstanceManager.PointValue.ToString();
            var rewardList = GameDocument.Instance.PoinInstanceManager.GetCurrentPlan().RewardList;
            rewardList = rewardList.OrderBy(reward =>
            {
                if (reward.IsClaimed) return 3;
                if (reward.CanClaim) return 1;
                else return 2;
            }).ToList();
            RewardScroll_LoopListView.UpdateList<PointReward, PointInstanceRewardView_RewardItem>(this, rewardList);
        }
    }
}
