using ETHotfix;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static ETHotfix.GameManager.RankActivity;
namespace ETHotfix.GameManager
{
    public class PetTurntableActivity : Activity, IRequestableActivity
    {
        private static readonly float UPDATE_RANKDATA_COOLDOWN = 60 * 5;
        public override string Name => GameDocument.Instance.StrLib[821];

        private List<RankPlayerData> rankData = new List<RankPlayerData>();
        private float lastUpdateTime = -UPDATE_RANKDATA_COOLDOWN;

        public List<PreviewInfo> DemonDescentsRandom;
        public List<RankRewardData> RankRewardDatas;

        private long activityId;
        public override long ID
        {
            get { return activityId; }
            protected set { activityId = value; }
        }

        /// <summary> 我的排名(-1表示未上榜) </summary>
        public long MyRankIndex { get; private set; }
        /// <summary> 我的排名依据数据值(对应不同类型排行榜) </summary>
        public long MyRankValue { get; set; }
        public async ETTask RequestServerData()
        {
            await GameDocument.Instance.PetTurntableManager.ClaimPetTurntableData();
            await GameDocument.Instance.ActivityManager.PetTurntableActivity.GetRankDataList();
        }

        public RewardView GrandPrize = null;

        public override void Init(ClientActivity activityData)
        {
            base.Init(activityData);

            ID = activityData.ActicityId;

            DemonDescentsRandom = new List<PreviewInfo>();
            var sumOdds = activityData.DemonDescentsRandom.Sum(s => s.RandomRewards.RandomOdds);
            foreach (var item in activityData.DemonDescentsRandom)
            {
                var TemprewardView = new RewardView(item.RandomRewards.RewardType, item.RandomRewards.Id, item.RandomRewards.Count);
                if (item.GrandPrize)
                {
                    GrandPrize = TemprewardView;
                }
                DemonDescentsRandom.Add(new PreviewInfo() { rewardView = TemprewardView, thousand = item.RandomRewards.RandomOdds * 1.0f / sumOdds, RewardLv = item.RewardLv });
            }
            RankRewardDatas = new List<RankRewardData>();
            foreach (var item in activityData.RankingReward)
            {
                var rewardViewList = new List<RewardView>();
                foreach (var reward in item.Rewards)
                {
                    rewardViewList.Add(new RewardView(reward));
                }
                RankRewardDatas.Add(new RankRewardData() { RankStart = item.StartRanking, RankEnd = item.EndRanking, RewardList = rewardViewList });
            }

        }


        public PetTurntableActivity(ClientActivity activityData) : base(activityData)
        {
            MyRankIndex = -1;

        }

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
                    // MyRankValue = response.PlayerRankingScore;

                    rankData.Clear();
                    foreach (var rankInfo in response.RankingInfos)
                    {
                        rankData.Add(new RankPlayerData(rankInfo, EnumRankingType.ErtDemonDescendsScore));
                    }
                }

            }

            return rankData;
        }


        public override void Reset()
        {
            rankData.Clear();
            GrandPrize = null;
            lastUpdateTime = -UPDATE_RANKDATA_COOLDOWN;
            MyRankIndex = -1;
            MyRankValue = 0;
            DemonDescentsRandom.Clear();
            RankRewardDatas.Clear();
        }
    }
}
