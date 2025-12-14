using ETHotfix.Proto;
using ETModel;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static ETHotfix.GameManager.RankActivity;

namespace ETHotfix.GameManager
{
    /// <summary>
    /// 含有排行榜的活动
    /// </summary>
    public class GeneralWithRankActivity : GeneralActivity
    {

        public GeneralWithRankActivity(ClientActivity activityData) : base(activityData)
        {
        }

        #region 排行榜
        private static readonly float UPDATE_RANKDATA_COOLDOWN = 60 * 5;

        private string m_describe;
        /// <summary> 活动描述 </summary>
        public string Describe => m_describe;

        /// <summary> 活动横幅图片 </summary>
        public string BannerName { get; private set; }

        public EnumRankingType RankType { get; private set; }

        /// <summary> 我的排名(-1表示未上榜) </summary>
        public long MyRankIndex { get; private set; }
        /// <summary> 我的排名依据数据值(对应不同类型排行榜) </summary>
        public long MyRankValue { get; private set; }

        /// <summary> 排名奖励列表 </summary>
        public List<RankRewardData> RankRewardList { get; private set; }


        public override void Init(ClientActivity activityData)
        {
            base.Init(activityData);

            initRankConfigData(activityData);
            MyRankIndex = -1;
        }

        public override void Reset()
        {
            lastUpdateTime = -UPDATE_RANKDATA_COOLDOWN;
            MyRankIndex = -1;
            MyRankValue = 0;
            rankData.Clear();
            RankRewardList.Clear();
        }

        private void initRankConfigData(ClientActivity activityData)
        {
            m_describe = activityData.Desc;
            RankType = activityData.RankingType;
            RankRewardList = new List<RankRewardData>();
            foreach (var rewardInfo in activityData.RankingReward)
            {
                var rewardData = new RankRewardData
                {
                    RankEnd = rewardInfo.EndRanking,
                    RankStart = rewardInfo.StartRanking,
                    RewardList = new List<RewardView>()
                };
                foreach (var reward in rewardInfo.Rewards)
                {
                    rewardData.RewardList.Add(new RewardView(reward));
                }
                RankRewardList.Add(rewardData);
            }
        }

        private List<RankPlayerData> rankData = new List<RankPlayerData>();
        private float lastUpdateTime = -UPDATE_RANKDATA_COOLDOWN;
        public async ETTask<List<RankPlayerData>> GetRankDataList()
        {
            if (Time.time - lastUpdateTime > UPDATE_RANKDATA_COOLDOWN)
            {
                var response = await GameDocument.Instance.ActivityManager.CsClaimactivityranking(ID);
                if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
                {
                    TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                }
                else
                {
                    lastUpdateTime = Time.time;

                    MyRankIndex = response.PlayerRanking;
                    MyRankValue = response.PlayerRankingScore;

                    rankData.Clear();
                    foreach (var rankInfo in response.RankingInfos)
                    {
                        rankData.Add(new RankPlayerData(rankInfo, RankType));
                    }
                }

            }

            return rankData;
        }
        #endregion
    }
}

