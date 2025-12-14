using ETModel;
using ETModel.Proto;
using Excel;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ETHotfix.GameManager
{
    public class MistBattleRank
    {
        public struct RankData
        {
            public string PlayerIdx;
            public int Rank;
            public string Name;
            public int Level;
            public long Score;
            public int Avater;
            public int AvatarBorder;
            public int AvatarRankIndex;
            /// <summary>
            /// 战力
            /// </summary>
            public long BattlePower;
            /// <summary>
            /// 称号
            /// </summary>
            public int TitleId;
        }

        /// <summary> 排行榜刷新周期 </summary>
        public static readonly float UpdateRankInterval = 120;

        /// <summary> 本服排行 </summary>
        private List<RankData> regionServerRankList = new List<RankData>();
        /// <summary> 本服自身排行数据 </summary>
        private RankData regionSelfRank;

        /// <summary> 跨服排行 </summary>
        private List<RankData> globalServerRankList = new List<RankData>();
        /// <summary> 跨服自身排行数据 </summary>
        private RankData globalSelfRank;

        public List<RankRewardData> RegionRankRewardList { get; private set; }
        public List<RankRewardData> GlobalRankRewardList { get; private set; }

        private float lastUpdateTime = -UpdateRankInterval;
        /// <summary> 指示排行榜数据是否需要刷新 </summary>
        public bool NeedUpdate => Time.time - lastUpdateTime > UpdateRankInterval;
        /// <summary> 赛季结束时间,服务器时间 </summary>
        public DateTime SeasonEndTime { get; set; }
        /// <summary> 赛季开始时间,服务器时间 </summary>
        public DateTime SeasonStartTime { get; set; }

        public MistBattleRank()
        {
            //初始化排名奖励数据
            RegionRankRewardList = new List<RankRewardData>();
            GlobalRankRewardList = new List<RankRewardData>();
            var rewardConfList = GameDocument.Instance.ExcelLoader.GetExcelData<MistSeasonReward>();
            var rewardList = rewardConfList.ToList().OrderBy(c => c.id);
            var rewards = GameDocument.Instance.ExcelLoader.GetExcelData<RewardConfig>()["rewardid"];
            foreach (MistSeasonReward rewardConf in rewardList)
            {
                //本服排行奖励
                var reward = rewards[rewardConf.allserverrewardid];
                var rankrwdData = new RankRewardData()
                {
                    RewardList = CommonTools.GetRewardView(reward.showreward),
                    RankStart = rewardConf.rewardrank[0],
                    RankEnd = rewardConf.rewardrank[1]
                };

                RegionRankRewardList.Add(rankrwdData);
                //跨服排名
                reward = rewards[rewardConf.allserverrewardid];
                rankrwdData = new RankRewardData()
                {
                    RewardList = CommonTools.GetRewardView(reward.showreward),
                    RankStart = rewardConf.rewardrank[0],
                    RankEnd = rewardConf.rewardrank[1]
                };
                GlobalRankRewardList.Add(rankrwdData);
            }
        }

        public void Reset()
        {
            SeasonEndTime = default;
            SeasonStartTime = default;
            regionServerRankList?.Clear();
            regionSelfRank = default;
            globalServerRankList?.Clear();
            globalSelfRank = default;
            lastUpdateTime = -UpdateRankInterval;
        }

        ///// <summary> 获取本服排行数据 </summary>
        ///// <returns></returns>
        //public async ETTask<(RankData selfData, List<RankData> RankList)> GetRegionRankData()
        //{
        //    await BeginUpdateRankData();
        //    return (regionSelfRank, regionServerRankList);
        //}

        ///// <summary> 获取跨服排行数据 </summary>
        //public async ETTask<(RankData selfData, List<RankData> RankList)> GetGlobalRankData()
        //{
        //    await BeginUpdateRankData();
        //    return (globalSelfRank, globalServerRankList);
        //}

        ///// <summary> 请求迷雾森林排行榜数据 </summary>
        //async ETTask BeginUpdateRankData()
        //{
        //    if (NeedUpdate)
        //    {
        //        lastUpdateTime = Time.time;

        //        var response =
        //            await MessageSendHelper.CsMistrankdata
        //            (new CS_MistRankData { RankType = EnumMistRankType.EmrtLocalServerRank }, 1, true);
        //        var res = ParseRankData(response);
        //        regionSelfRank = res.selfData;
        //        regionServerRankList = res.RankList;

        //        response =
        //            await MessageSendHelper.CsMistrankdata
        //            (new CS_MistRankData { RankType = EnumMistRankType.EmrtTransServerRank }, 1, true);
        //        res = ParseRankData(response);
        //        globalSelfRank = res.selfData;
        //        globalServerRankList = res.RankList;

        //    }
        //}

        //private (RankData selfData, List<RankData> RankList) ParseRankData(SC_MistRankData rawMsg)
        //{
        //    RankData selfData = new RankData();
        //    selfData.Rank = rawMsg.SelfRank;
        //    selfData.Level = GameDocument.Instance.PlayerManager.PlayerLv;
        //    selfData.Name = GameDocument.Instance.PlayerManager.PlayerName;
        //    selfData.Score = GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.PlayerScore;
        //    selfData.Avater = GameDocument.Instance.PlayerManager.AvatarId;
        //    selfData.AvatarBorder = GameDocument.Instance.PlayerManager.AvatarBorderId;
        //    selfData.AvatarRankIndex = GameDocument.Instance.ArenaManager.PlayerRanking;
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
        //            TitleId = rank.TitleId
        //        };
        //        rankList.Add(item);
        //    }

        //    return (selfData, rankList);
        //}
    }

    public class RankRewardData
    {
        public List<RewardView> RewardList = new List<RewardView>();
        public int RankStart;
        public int RankEnd;
    }
}
