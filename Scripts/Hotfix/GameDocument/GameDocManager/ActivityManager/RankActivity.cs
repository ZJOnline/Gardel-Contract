using System.Collections.Generic;
using System.IO;
using System.Linq;
using ETHotfix.Proto;
using ETModel;
using UnityEngine;

namespace ETHotfix.GameManager
{
    public class RankActivity : Activity, IShowActivity
    {
        public string PageNodeName => UIControllerBase.AssetList.RankActivityPage;
        private static readonly float UPDATE_RANKDATA_COOLDOWN = 60 * 5;

        private long activityId;
        public override long ID
        {
            get { return activityId; }
            protected set { activityId = value; }
        }
        private string m_describe;
        /// <summary> 活动描述 </summary>
        public string Describe => m_describe;

        private string m_activityName;
        public override string Name => m_activityName;

        /// <summary> 活动横幅图片 </summary>
        public string BannerName { get; private set; }

        public EnumRankingType RankType { get; private set; }

        /// <summary> 我的排名(-1表示未上榜) </summary>
        public long MyRankIndex { get; private set; }
        /// <summary> 我的排名依据数据值(对应不同类型排行榜) </summary>
        public long MyRankValue { get; private set; }

        /// <summary> 表示是否在活动界面中展示 </summary>
        public bool ShowInActivityView { get; private set; }

        /// <summary> 排名奖励列表 </summary>
        public List<RankRewardData> RankRewardList { get; private set; }

        public RankActivity(ClientActivity activityData) : base(activityData)
        {

        }

        public override void Init(ClientActivity activityData)
        {
            base.Init(activityData);

            BannerName = activityData.PictureName;
            initRankConfigData(activityData);
            ID = activityData.ActicityId;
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
            m_activityName = activityData.Title;
            RankType = activityData.RankingType;

            ShowInActivityView = RankType != EnumRankingType.ErtActivityBossDamage;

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

        public class RankPlayerData
        {
            public RankPlayerData(RankingInfo rankInfo, EnumRankingType rankType)
            {
                RankType = rankType;
                AvatarId = rankInfo.Avatar;
                AvatarBorder = rankInfo.AvatarBorder;
                AvatarRankIndex = rankInfo.AvatarBorderRank;
                PlayerIdx = rankInfo.PlayerIdx;
                RankIndex = rankInfo.Ranking;
                PlayerName = rankInfo.PlayerName;
                RankValue = rankInfo.PrimaryScore;
                TitleId = rankInfo.TitleId;
            }

            public int RankIndex { get; private set; }
            public string PlayerName { get; private set; }
            public int AvatarId { get; private set; }
            public int AvatarBorder { get; private set; }
            public int AvatarRankIndex { get; private set; }
            public EnumRankingType RankType { get; private set; }
            public long RankValue { get; private set; }
            public string PlayerIdx { get; private set; }
            public int TitleId { get; private set; }
        }
    }
}
