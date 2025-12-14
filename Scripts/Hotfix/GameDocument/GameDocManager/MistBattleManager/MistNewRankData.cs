using ETModel;
using ETModel.Proto;
using Excel;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using System;
using GameClass;
using static ETHotfix.GameManager.MistBattleRank;
using ETModel.Proto;
using ExcelModelBase;

namespace ETHotfix.GameManager
{
    public class MistNewRankData
    {
        public Dictionary<int, List<RankRewardData>> RankingRewards = new Dictionary<int, List<RankRewardData>>();
        MultiKeyDictionary<MistRankingReward> MistRankingRewardCfg;
        DictionGetter<RewardConfig> rewardConfig;
        public MultiKeyDictionary<MistRankingCfg> MistRankCfg;

        /// <summary> 排行榜刷新周期 </summary>
        public static readonly float UpdateRankInterval = 120;
        public Dictionary<int, float> lastUpdateTime = new Dictionary<int, float>();
        public Dictionary<int, RankData> SelfRanks = new Dictionary<int, RankData>();
        public Dictionary<int, List<RankData>> RankDic = new Dictionary<int, List<RankData>>();
        /// <summary> 指示排行榜数据是否需要刷新 </summary>
        public bool NeedUpdate(int type)
        {
            return Time.time - lastUpdateTime[type] > UpdateRankInterval;
        }
        /// <summary> 赛季结束时间,服务器时间 </summary>
        public DateTime SeasonEndTime { get; set; }
        /// <summary> 赛季开始时间,服务器时间 </summary>
        public DateTime SeasonStartTime { get; set; }

        public MistNewRankData()
        {
            rewardConfig = GameDocument.Instance.ExcelLoader.GetExcelData<RewardConfig>()["rewardid"];
            MistRankCfg = GameDocument.Instance.ExcelLoader.GetExcelData<MistRankingCfg>();
            MistRankingRewardCfg = MistBattleEnvironment.ExcelGetter.GetExcelData<MistRankingReward>();
            foreach (MistRankingReward rankingReward in MistRankingRewardCfg)
            {
                if (!RankingRewards.ContainsKey(rankingReward.type))
                {
                    RankingRewards.Add(rankingReward.type, new List<RankRewardData>());
                }
                List<RewardView> rewardViews = new List<RewardView>();
                RewardConfig reward = rewardConfig[rankingReward.rewardid];
                foreach (var it in reward.showreward)
                {
                    rewardViews.Add(new RewardView(it));
                }
                RankingRewards[rankingReward.type].Add(new RankRewardData() { RankStart = rankingReward.rewardrank[0], RankEnd = rankingReward.rewardrank[1], RewardList = rewardViews });
            }
            foreach (MistRankingCfg cfg in MistRankCfg)
            {
                lastUpdateTime.Add(cfg.type, -UpdateRankInterval);
                SelfRanks.Add(cfg.type, new RankData());
            }
        }

        public MistRankingCfg GetRankingCfg(int type)
        {
            return MistRankCfg["type"][type];
        }

        ///// <summary> 获取跨服排行数据 </summary>
        //public async ETTask<(RankData selfData, List<RankData> RankList)> GetRankListData(int type)
        //{
        //    await BeginUpdateRankData(type);
        //    return (SelfRanks[type], RankDic[type]);
        //}
        ///// <summary> 请求迷雾森林排行榜数据 </summary>
        //async ETTask BeginUpdateRankData(int type)
        //{
        //    if (NeedUpdate(type))
        //    {
        //        lastUpdateTime[type] = Time.time;

        //        var response =
        //            await MessageSendHelper.CsMistrankdata
        //            (new CS_MistRankData { RankType = (EnumMistRankType)type }, 1, true);
        //        var res = ParseRankData(response);
        //        SelfRanks[type] = res.selfData;
        //        RankDic[type] = res.RankList;
        //    }
        //}

        //private (RankData selfData, List<RankData> RankList) ParseRankData(SC_MistRankData rawMsg)
        //{
        //    RankData selfData = new RankData();
        //    selfData.Rank = rawMsg.SelfRank;
        //    selfData.Level = GameDocument.Instance.PlayerManager.PlayerLv;
        //    selfData.Name = GameDocument.Instance.PlayerManager.PlayerName;
        //    selfData.Score = rawMsg.SelfScore;
        //    selfData.Avater = GameDocument.Instance.PlayerManager.AvatarId;
        //    selfData.AvatarBorder = GameDocument.Instance.PlayerManager.AvatarBorderId;
        //    selfData.AvatarRankIndex = GameDocument.Instance.ArenaManager.PlayerRanking;
        //    selfData.BattlePower = GameDocument.Instance.PlayerManager.TotalAbility;
        //    selfData.TitleId = GameDocument.Instance.PlayerManager.PlayerTitle;
        //    List<RankData> rankList = new List<RankData>();
        //    foreach (var rank in rawMsg.RankData)
        //    {
        //        RankData item = new RankData
        //        {
        //            Avater = rank.AvatarId,
        //            AvatarBorder = rank.AvatarBorder,
        //            AvatarRankIndex = rank.AvatarBorderRank,
        //            Level = rank.Level,
        //            Name = rank.Name,
        //            Rank = rank.Rank,
        //            Score = rank.Integral,
        //            BattlePower = rank.FightPower,
        //            TitleId = rank.TitleId
        //        };
        //        rankList.Add(item);
        //    }

        //    return (selfData, rankList);
        //}
        public void Rest() {
            var list = lastUpdateTime.Keys.ToList();
            for (int i = 0; i < list.Count; i++)
            {
                lastUpdateTime[list[i]] = -UpdateRankInterval;
            }
        }
    }
}