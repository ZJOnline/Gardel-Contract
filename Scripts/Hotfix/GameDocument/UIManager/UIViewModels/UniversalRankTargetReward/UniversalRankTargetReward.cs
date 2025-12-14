using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPCommon;
using System.Collections.Generic;
using System.Linq;

namespace ETHotfix
{
    [UIViewModel("UniversalRankTargetReward", EnumUIType.Window)]
    public partial class UniversalRankTargetReward : UIViewModelBase
    {
        private List<RankTargetReward> rewardInfo;

        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
        }
        protected override void OnShow()
        {
            GameDocument.Instance.HonorWallManager.OnClaimRewardSuccussfully += ReorderData;
        }
        protected override void OnHide()
        {
            GameDocument.Instance.HonorWallManager.OnClaimRewardSuccussfully -= ReorderData;
        }

        public async void SetData(RankInstance rankInstance)
        {
            TitleText_LocalizationText.text = rankInstance.RankName;

            RewardList_LoopListView.gameObject.SetActiveEx(false);

            rewardInfo = await rankInstance.GetTargetRewardInfo();
            if (gameObject == null) return;
            RewardList_LoopListView.gameObject.SetActiveEx(true);
            ReorderData();
        }
        /// <summary>
        /// 将已领取过的RankTargetReward放到最后，未领取的放到最前；并刷新列表
        /// </summary>
        private void ReorderData()
        {
            //int claimablePtr = 0;
            //int cannotClaimablePtr = 0;
            ////第一个循环交换已领取的item和可领取的item
            ////第二个循环交换已领取的item和不可领取的item
            //for (int claimedPtr = 0, count = rewardInfo.Count; claimedPtr < count; claimedPtr++)
            //{
            //    //寻找已领取的item
            //    if (rewardInfo[claimedPtr].State == BonusStateEnum.BseAlreadySignOn)
            //    {
            //        for (claimablePtr = claimedPtr; claimablePtr < count; claimablePtr++)
            //        {
            //            //寻找排在已领取item后面的可领取item
            //            if (rewardInfo[claimablePtr].State == BonusStateEnum.BseWaitSignOn)
            //            {
            //                var temp = rewardInfo[claimedPtr];
            //                rewardInfo[claimedPtr] = rewardInfo[claimablePtr];
            //                rewardInfo[claimablePtr] = temp;
            //                break;
            //            }
            //        }
            //    }
            //}
            //for (int claimedPtr = 0, count = rewardInfo.Count; claimedPtr < count; claimedPtr++)
            //{
            //    //寻找已领取的item
            //    if (rewardInfo[claimedPtr].State == BonusStateEnum.BseAlreadySignOn)
            //    {
            //        for (cannotClaimablePtr = claimedPtr; cannotClaimablePtr < count; cannotClaimablePtr++)
            //        {
            //            //寻找不可领取的item
            //            if (rewardInfo[cannotClaimablePtr].State == BonusStateEnum.BseCanNotSign)
            //            {
            //                var temp = rewardInfo[claimedPtr];
            //                rewardInfo[claimedPtr] = rewardInfo[cannotClaimablePtr];
            //                rewardInfo[cannotClaimablePtr] = temp;
            //                break;
            //            }
            //        }

            //    }
            //}
            var infos = rewardInfo.OrderBy((rankTargetReward) =>
            {
                if (rankTargetReward.State == BonusStateEnum.BseWaitSignOn)
                    return 0;
                else if (rankTargetReward.State == BonusStateEnum.BseCanNotSign)
                    return 1;
                else
                    return 2;
            }).ToList();
            RewardList_LoopListView.UpdateList<RankTargetReward, RankTargetItem>(this, infos);
        }
    }
}
