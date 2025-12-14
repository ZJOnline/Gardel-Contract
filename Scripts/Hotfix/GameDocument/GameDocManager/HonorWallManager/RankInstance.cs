using ETHotfix.Proto;
using ETModel;
using Excel;
using GPCommon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace ETHotfix.GameManager
{
    /// <summary> 排行榜实例 </summary>
    public class RankInstance
    {
        public RankConfig Config => GameDocument.Instance.ExcelLoader.GetExcelData<RankConfig>()["rankid"][RankCfgID];
        RankingEntrance m_entryInfo;
        float m_lastUpdateTimeStamp;
        readonly float m_updateCooldown;
        //GPCommon.Timer updateTimer;

        /// <summary> 指示是否需要更新排行信息 </summary>
        public bool NeedUpdateRankInfo { get; private set; }
        /// <summary> 指示是否需要更新排行奖励信息 </summary>
        public bool NeedUpdateTargetRewardInfo { get; private set; }
        /// <summary> 指示是否正在更新排行榜奖励 </summary>
        public bool IsUpdatingTargetRewardInfo { get; private set; }
        /// <summary> 指示是否正在更新排行榜 </summary>
        public bool IsUpdatingRankInfo { get; private set; }

        /// <summary> 排行榜配置ID </summary>
        public int RankCfgID { get; }
        /// <summary> 排行榜数据类型 </summary>
        public EnumRankingType RankDataType => (EnumRankingType)RankCfgID;
        /// <summary>
        /// 仅限活动排行榜需要.当大于0时，请求会使用
        /// </summary>
        public long ActivityId { get; set; }
        /// <summary> 排行榜分项奖励 </summary>
        List<RankTargetReward> m_targetRewardList = new List<RankTargetReward>();
        /// <summary> 排行榜分段奖励 </summary>
        List<RankRewardData> m_rangeRewardList = new List<RankRewardData>();
        /// <summary> 排行榜数据 </summary>
        SC_ClaimRanking m_rankingData;


        public Action<EnumRankingType> dataChange;

        /// <summary> 排行榜类型 </summary>
        public EnumRankKind RankKind
        {
            get
            {
                switch (Config.ranktype)
                {
                    case 1: return EnumRankKind.Stable;
                    case 2: return EnumRankKind.Season;
                    case 3: return EnumRankKind.Other;
                    default: return EnumRankKind.Null;
                }
            }
        }
        /// <summary> 排行榜名称 </summary>
        public string RankName => GameDocument.Instance.StrLib[Config.rankname];
        /// <summary> 指示是否有奖励可以领取 </summary>
        public bool HasRewardCanClaim => m_entryInfo.CanClaimReward;
        /// <summary> 封面玩家头像框 </summary>
        public int TopPlayerBorder => m_entryInfo.AvatarBorder;
        /// <summary> 封面玩家头像 </summary>
        public int TopPlayerAvator => m_entryInfo.PlayerAvatar;
        /// <summary> 封面玩家头像框排名参数 </summary>
        public int TopPlayerBorderRank => m_entryInfo.AvatarBorderRank;
        /// <summary> 封面玩家排行榜分数 </summary>
        public long TopPlayerRankingScore => m_entryInfo.RankingScore;
        /// <summary> 封面玩家排行榜段位 </summary>
        public string TopPlayerRankTitle
        {
            get
            {
                var areanTitleId = m_entryInfo.TitleId;
                var conf = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.TitleSytemConfig>()["id"][areanTitleId];
                if (conf != null) return GameDocument.Instance.StrLib[conf.name];
                return GameDocument.Instance.StrLib[9012];//默认显示 暂无称号
            }
        }
        /// <summary> 封面玩家魔灵配置ID </summary>
        public int TopPlayerPetBookId => m_entryInfo.PetBookId;
        /// <summary> 封面玩家昵称 </summary>
        public string TopPlayerName => m_entryInfo.PlayerName;
        public bool PresentForPet => Config.rankforpet;
        const float minRefreshTime = 30f;
        public RankInstance(int rankId)
        {
            RankCfgID = rankId;
            if (Config.rankreward_target != null)
                foreach (var cfgId in Config.rankreward_target) m_targetRewardList.Add(new RankTargetReward(cfgId, this));
            if (Config.rankreward_range != null)
                foreach (var cfgId in Config.rankreward_range)
                {
                    var conf = GameDocument.Instance.ExcelLoader.GetExcelData<RankRewardRangeConfig>()["id"][cfgId];
                    if (conf != null)
                    {
                        var rankData = new RankRewardData() { RankEnd = conf.rangemax, RankStart = conf.rangemin };
                        foreach (var rewardData in conf.reward)
                            rankData.RewardList.Add(new RewardView(rewardData));
                        m_rangeRewardList.Add(rankData);
                    }
                }

            m_updateCooldown = Mathf.Max(minRefreshTime, Config.rankrefreshtime);

            //MessageDispatcher.AddListener(MessageId.SC_ClaimOneRankingEntrance, OnRankingEntranceReceived);
            MessageDispatcher.AddListener(MessageId.SC_ClaimRankingEntranceList, OnRankingsEntranceReceived);
        }

        public void SetTopRankingNull()
        {
            if (!m_entryInfo.PlayerName.IsNullOrEmpty() || m_entryInfo.PetBookId != 0 || m_entryInfo.AvatarBorder != 0)
            {
                m_entryInfo.PlayerName = string.Empty;
                m_entryInfo.PlayerAvatar = 0;
                m_entryInfo.PetBookId = 0;
                m_entryInfo.AvatarBorder = 0;
                dataChange?.Invoke(RankDataType);
            }
        }
        public void SetTopRankingInfo(PetRankingInfo itemData)
        {
            if (m_entryInfo.PlayerName.Equals(itemData.PlayerName) || m_entryInfo.PetBookId != itemData.PetBookId)
            {
                m_entryInfo.PlayerName = itemData.PlayerName;
                m_entryInfo.PlayerAvatar = itemData.PlayerAvatar;
                m_entryInfo.AvatarBorder = itemData.AvatarBorder;
                m_entryInfo.AvatarBorderRank = itemData.AvatarBorderRank;
                m_entryInfo.RankingScore = itemData.RankingScore;
                m_entryInfo.PetBookId = itemData.PetBookId;
                dataChange?.Invoke(RankDataType);
            }
        }
        public void SetTopRankingInfo(PlayerRankingInfo itemData)
        {
            if (!m_entryInfo.PlayerName.Equals(itemData.PlayerName) || m_entryInfo.AvatarBorder != itemData.AvatarBorder)
            {
                m_entryInfo.PlayerName = itemData.PlayerName;
                m_entryInfo.PlayerAvatar = itemData.PlayerAvatar;
                m_entryInfo.AvatarBorder = itemData.AvatarBorder;
                m_entryInfo.AvatarBorderRank = itemData.AvatarBorderRank;
                m_entryInfo.RankingScore = itemData.RankingScore;
                dataChange?.Invoke(RankDataType);
            }
        }
        public void SetRangeRewardList(IList<RankingReward> rewards)
        {
            if (rewards == null)
            {
                return;
            }
            m_rangeRewardList.Clear();

            foreach (var item in rewards)
            {
                var rankData = new RankRewardData();
                rankData.RankStart = item.StartRanking;
                rankData.RankEnd = item.EndRanking;
                foreach (var rewardData in item.Rewards)
                    rankData.RewardList.Add(new RewardView(rewardData));
                m_rangeRewardList.Add(rankData);
            }
        }
        //[Obsolete("取消了定时请求单个排行榜")]
        //private void OnRankingEntranceReceived(object obj)
        //{
        //    if (obj is SC_ClaimOneRankingEntrance msg)
        //    {
        //        UpdateEntryInfo(msg.RankingEntrance);
        //        dataChange?.Invoke(msg.RankingEntrance.RankType);
        //    }
        //}

        /// <summary>
        /// 进入荣誉墙拉取每个排行榜的第一名数据后的回调
        /// </summary>
        /// <param name="obj"></param>
        private void OnRankingsEntranceReceived(object obj)
        {
            if (obj is SC_ClaimRankingEntranceList response)
            {
                if (response == null || response.RankingEntrance == null) return;

                var rankEntrance = response.RankingEntrance.FirstOrDefault(rank => { return rank.RankType == RankDataType; });
                if (rankEntrance != null)
                {
                    UpdateEntryInfo(rankEntrance);
                    dataChange?.Invoke(rankEntrance.RankType);
                }

            }
        }

        /// <summary> 更新入口信息 </summary>
        /// <param name="entryInfo"></param>
        public void UpdateEntryInfo(RankingEntrance entryInfo)
        {
            if (RankDataType != entryInfo.RankType) return;

            //updateTimer.TryKill();

            m_entryInfo = entryInfo;
            m_lastUpdateTimeStamp = Time.unscaledTime;
            NeedUpdateRankInfo = true;
            NeedUpdateTargetRewardInfo = true;

            //if (RankKind != EnumRankKind.Season)
            //{
            //    //取消Season荣誉墙
            //    updateTimer = GPCommon.Timer.EndlessRepeat(m_updateCooldown, RequestEntryInfo);
            //}

            UpdateRedPoint();
        }

        public void UpdateRedPoint()
        {
            //取消Season荣誉墙
            // if (!(RankKind == EnumRankKind.Season || RankKind == EnumRankKind.Stable))
            // {
            //     return;
            // }
            // GameDocument.Instance.RedNoticeManager.UpdateNodeState(
            //     RankKind == RankInstance.EnumRankKind.Season ?
            //     RedTreeNodeName.HONORWALL_SEASONREWARD_LEAF :
            //     RedTreeNodeName.HONORWALL_STABLEREWARD_LEAF,
            //     RankCfgID.ToString());
            if (RankKind != EnumRankKind.Stable)
                return;
            GameDocument.Instance.RedNoticeManager.UpdateNodeState(RedTreeNodeName.HONORWALL_STABLEREWARD_LEAF, RankCfgID.ToString());
        }
        /// <summary> 更新是否有可领取奖励状态 </summary>
        public void UpdateRewardClaimedState()
        {
            bool hasRewardCanClaim = false;

            if (m_targetRewardList.Count > 0)
            {
                foreach (var targetReward in m_targetRewardList)
                {
                    if (targetReward.State == BonusStateEnum.BseWaitSignOn)
                    {
                        hasRewardCanClaim = true;
                    }
                }
            }

            if (m_entryInfo.CanClaimReward != hasRewardCanClaim)
            {
                m_entryInfo.CanClaimReward = hasRewardCanClaim;
                GameDocument.Instance.RedNoticeManager.UpdateNodeState(
                RankKind == RankInstance.EnumRankKind.Season ?
                RedTreeNodeName.HONORWALL_SEASONREWARD_LEAF :
                RedTreeNodeName.HONORWALL_STABLEREWARD_LEAF,
                RankCfgID.ToString());
            }
        }

        public void RequestEntryInfo() //拉取最新入口信息
        {
            MessageSendHelper.CsClaimonerankingentrance(new CS_ClaimOneRankingEntrance { RankType = (EnumRankingType)this.RankCfgID });
        }

        /// <summary>
        /// 直接取缓存数据无需拉最新
        /// </summary>
        /// <param name="claimRankingData"></param>
        public void SetRankingData(SC_ClaimRanking claimRankingData)
        {
            NeedUpdateRankInfo = false;
            m_rankingData = claimRankingData;
        }
        /// <summary> 获取排行信息 </summary>
        /// <returns></returns>
        public async ETTask<SC_ClaimRanking> GetRankingInfo(bool forceUpdate = false)
        {
            if (!forceUpdate && !NeedUpdateRankInfo) return m_rankingData;

            if (IsUpdatingRankInfo)
            {
                await Awaiters.Until(() => !IsUpdatingRankInfo);
                return m_rankingData;
            }
            IsUpdatingRankInfo = true;
            var response = await MessageSendHelper.CsClaimranking(new CS_ClaimRanking { RankingType = (EnumRankingType)RankCfgID, ActivityId = ActivityId });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                m_rankingData = response;
                var orderList = m_rankingData.PetRankingInfo.OrderBy(r => r.Ranking).ToList();
                m_rankingData.PetRankingInfo = new Google.Protobuf.Collections.RepeatedField<PetRankingInfo>();
                m_rankingData.PetRankingInfo.AddRange(orderList);

                var orderList2 = m_rankingData.RankingInfo.OrderBy(r => r.Ranking).ToList();
                m_rankingData.RankingInfo = new Google.Protobuf.Collections.RepeatedField<PlayerRankingInfo>();
                m_rankingData.RankingInfo.AddRange(orderList2);

                if (PresentForPet)
                {
                    if (m_rankingData.PetRankingInfo.count > 0)
                    {
                        SetTopRankingInfo(m_rankingData.PetRankingInfo[0]);
                    }
                    else
                    {
                        SetTopRankingNull();
                    }
                }
                else
                {
                    if (m_rankingData.RankingInfo.count > 0)
                    {
                        SetTopRankingInfo(m_rankingData.RankingInfo[0]);
                    }
                    else
                    {
                        SetTopRankingNull();
                    }
                }
                NeedUpdateRankInfo = false;
            }
            IsUpdatingRankInfo = false;
            return m_rankingData;
        }

        /// <summary> 获取目标奖励数据列表 </summary>
        /// <returns></returns>
        public async ETTask<List<RankTargetReward>> GetTargetRewardInfo()
        {
            if (m_targetRewardList.Count == 0) return m_targetRewardList;

            if (!NeedUpdateTargetRewardInfo) return m_targetRewardList;

            if (IsUpdatingTargetRewardInfo)
            {
                await Awaiters.Until(() => !IsUpdatingTargetRewardInfo);
                return m_targetRewardList;
            }

            IsUpdatingTargetRewardInfo = true;

            var request = new CS_ClaimRankingTargetRewardInfo { RankingType = (EnumRankingType)RankCfgID };

            var response = await MessageSendHelper.CsClaimrankingtargetrewardinfo(request);
            for (int i = 0; i < response.TargetReward.count; i++)
            {
                if (i < m_targetRewardList.Count)
                {
                    m_targetRewardList[i].UpdateInfo(response.TargetReward[i]);
                }
                else
                {
                    Debug.LogError($"{(EnumRankingType)RankCfgID}奖励条数不一致");
                }
            }


            NeedUpdateTargetRewardInfo = false;
            IsUpdatingTargetRewardInfo = false;

            return m_targetRewardList;
        }

        /// <summary> 获取分段奖励数据列表 </summary>
        /// <returns></returns>
        public List<RankRewardData> GetRangeRewardInfo()
        {
            return m_rangeRewardList;
        }

        public void Reset()
        {
            //updateTimer.TryKill();
            IsUpdatingTargetRewardInfo = false;
            //MessageDispatcher.RemoveListener(MessageId.SC_ClaimOneRankingEntrance, OnRankingEntranceReceived);
            MessageDispatcher.RemoveListener(MessageId.SC_ClaimRankingEntranceList, OnRankingsEntranceReceived);
        }

        public enum EnumRankKind
        {
            /// <summary> 占位 </summary>
            Null,
            /// <summary> 常时 </summary>
            Stable,
            /// <summary> 赛季 </summary>
            Season,
            /// <summary>
            /// 其他，不显示在荣誉墙列表
            /// </summary>
            Other,
        }
    }
}
