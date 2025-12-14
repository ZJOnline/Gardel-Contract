using ETHotfix.Proto;
using ETModel;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ETHotfix.GameManager
{
    public class HonorWallManager : GameDocManagerBase
    {
        private Dictionary<RankInstance.EnumRankKind, List<RankInstance>> m_rankInstanceGroupDict = new Dictionary<RankInstance.EnumRankKind, List<RankInstance>>();
        private Dictionary<EnumRankingType, RankInstance> m_rankInstanceIDDict = new Dictionary<EnumRankingType, RankInstance>();
        private Dictionary<EnumSeasonType, RankEntrySeasonGroupData> m_rankSeasonGroupDict = new Dictionary<EnumSeasonType, RankEntrySeasonGroupData>();
        /// <summary> 是否初始化过 </summary>
        public bool isInit;
        /// <summary> 成功领取榜单奖励后 </summary>
        public Action OnClaimRewardSuccussfully;
        /// <summary> 是否拉取过荣誉墙数据 </summary>
        public bool isRequestedInfo = false;
        public override void Reset()
        {
            foreach (var rankInstance in m_rankInstanceIDDict.Values)
                rankInstance.Reset();

            m_rankInstanceGroupDict.Clear();
            m_rankInstanceIDDict.Clear();
            m_rankSeasonGroupDict.Clear();
            isRequestedInfo = false;
        }

        #region cancel season rank
        //private void CalcSeasonGroupRankDataFromSeasonRankList(List<RankInstance> srcList, IList<SeasonInfo> seasonInfoList)
        //{
        //    if (srcList == null)
        //        return;
        //    m_rankSeasonGroupDict.Clear();
        //    foreach (var ri in srcList)
        //    {
        //        if (ri.RankKind == RankInstance.EnumRankKind.Stable) continue;

        //        EnumSeasonType group = (EnumSeasonType)ri.Config.seasongroup;

        //        if (!m_rankSeasonGroupDict.ContainsKey(group))
        //        {
        //            foreach (var seasonInfo in seasonInfoList)
        //            {
        //                if (seasonInfo.Type == group)
        //                {
        //                    var groupData = new RankEntrySeasonGroupData(group, seasonInfo.StartTime, seasonInfo.EndTime);
        //                    m_rankSeasonGroupDict.Add(group, groupData);
        //                }
        //            }
        //        }

        //        if (!m_rankSeasonGroupDict.ContainsKey(group))
        //        {
        //            UnityEngine.Debug.LogError("缺少赛季信息：" + group);
        //        }
        //        else
        //        {
        //            m_rankSeasonGroupDict[group].RankInstanceList.Add(ri);
        //        }
        //    }
        //}
        #endregion

        /// <summary> 从服务器拉取荣誉墙数据 </summary>
        /// <returns></returns>
        public async ETTask UpdateHonorWallInfo()
        {
            var response = await MessageSendHelper.CsClaimrankingentrancelist(new CS_ClaimRankingEntranceList());
            foreach (var rankData in response.RankingEntrance)
            {
                if (!m_rankInstanceIDDict.ContainsKey(rankData.RankType))
                {
                    var newRankIns = new RankInstance((int)rankData.RankType);
                    m_rankInstanceIDDict[rankData.RankType] = newRankIns;

                    if (!m_rankInstanceGroupDict.ContainsKey(newRankIns.RankKind))
                        m_rankInstanceGroupDict.Add(newRankIns.RankKind, new List<RankInstance>());

                    m_rankInstanceGroupDict[newRankIns.RankKind].Add(newRankIns);
                }

                m_rankInstanceIDDict[rankData.RankType].UpdateEntryInfo(rankData);
            }
            isRequestedInfo = true;
            //CalcSeasonGroupRankDataFromSeasonRankList(GetRankInstanceListByRankKind(RankInstance.EnumRankKind.Season), response.SeasonInfo);
        }

        /// <summary> 根据排行榜类型获取排行榜列表 </summary>
        public List<RankInstance> GetRankInstanceListByRankKind(RankInstance.EnumRankKind rankKind)
        {
            m_rankInstanceGroupDict.TryGetValue(rankKind, out List<RankInstance> value);

            return value;
        }

        public RankInstance GetRankInstanceByRankDataType(EnumRankingType rankType)
        {
            m_rankInstanceIDDict.TryGetValue(rankType, out RankInstance value);
            return value;
        }
        /// <summary>
        /// 若没有拉取过排行榜数据会先请求数据
        /// </summary>
        /// <param name="rankType"></param>
        /// <param name="forceUpdate">是否强制拉取服务器消息</param>
        /// <returns></returns>
        public async ETTask<RankInstance> GetRankInstanceByRankDataTypeAsync(EnumRankingType rankType, bool forceUpdate = false)
        {
            if (!isRequestedInfo || forceUpdate)
            {
                await UpdateHonorWallInfo();
            }
            m_rankInstanceIDDict.TryGetValue(rankType, out RankInstance value);
            return value;
        }

        public List<RankEntrySeasonGroupData> GetRankGroupData()
        {
            return m_rankSeasonGroupDict.Values.ToList();
        }

        public RankEntrySeasonGroupData GetRankGroupData(EnumSeasonType seasonType)
        {
            m_rankSeasonGroupDict.TryGetValue(seasonType, out RankEntrySeasonGroupData value);
            return value;
        }

        public List<RankEntryStableGroupData> GetRankStableGroupData()
        {
            List<RankEntryStableGroupData> notPetRankInstance = new List<RankEntryStableGroupData>();
            List<RankEntryStableGroupData> petRankInstance = new List<RankEntryStableGroupData>();

            var rankInstanceList = GetRankInstanceListByRankKind(RankInstance.EnumRankKind.Stable);
            var index = 0;
            for (int i = 0; i < rankInstanceList.Count; i++)
            {
                var rankInstance = rankInstanceList[i];
                if (rankInstance.PresentForPet)
                {
                    if (petRankInstance.Count == 0 || petRankInstance[petRankInstance.Count - 1].RankInstanceList.Count == 4)
                    {
                        var groupData = new RankEntryStableGroupData() { ForPet = true };
                        groupData.Index = index++;
                        petRankInstance.Add(groupData);
                    }
                    petRankInstance[petRankInstance.Count - 1].RankInstanceList.Add(rankInstance);
                }
                else
                {
                    if (notPetRankInstance.Count == 0 || notPetRankInstance[notPetRankInstance.Count - 1].RankInstanceList.Count == 2)
                    {
                        var groupData = new RankEntryStableGroupData() { ForPet = false };
                        groupData.Index = index++;
                        notPetRankInstance.Add(groupData);
                    }
                    notPetRankInstance[notPetRankInstance.Count - 1].RankInstanceList.Add(rankInstance);
                }
            }

            notPetRankInstance.AddRange(petRankInstance);
            return notPetRankInstance;
        }

        public class RankEntryStableGroupData
        {
            public bool ForPet { get; set; }
            public List<RankInstance> RankInstanceList { get; private set; } = new List<RankInstance>();
            /// <summary>
            /// 数据在listview的下标
            /// </summary>
            public int Index { get; set; }
        }

        public class RankEntrySeasonGroupData
        {
            public List<RankInstance> RankInstanceList { get; private set; } = new List<RankInstance>();
            public string GroupName
            {
                get
                {
                    switch (Group)
                    {
                        case EnumSeasonType.EstMist: return GameDocument.Instance.StrLib[2007];
                        case EnumSeasonType.EstTheWar: return GameDocument.Instance.StrLib[3903];
                        case EnumSeasonType.EstGloryRoad: return GameDocument.Instance.StrLib[9200];
                        default: return GameDocument.Instance.StrLib[637];
                    }
                }
            }
            /// <summary>
            /// 不在活动期间
            /// </summary>
            public bool IsSeasonOutOfTime
            {
                get
                {
                    var svrTime = CommonTools.ServerTime;
                    return !(svrTime >= m_seasonStart && svrTime <= m_seasonEnd);
                }
            }

            public EnumSeasonType Group { get; }

            private DateTime m_seasonStart;
            private DateTime m_seasonEnd;

            public RankEntrySeasonGroupData(EnumSeasonType group, long seasonStartTime, long seasonEndTime)
            {
                Group = group;
                m_seasonStart = CommonTools.TimestampToDateTime(seasonStartTime);
                m_seasonEnd = CommonTools.TimestampToDateTime(seasonEndTime);
            }
            /// <summary>
            /// 数据在listview的下标
            /// </summary>
            public int Index { get; set; }
        }
        
        public void CheckHonorWallRedPoint()
        {
            foreach (var rankInstance in m_rankInstanceIDDict)
            {
                rankInstance.Value.UpdateRedPoint();
            }
        }
    }
}
