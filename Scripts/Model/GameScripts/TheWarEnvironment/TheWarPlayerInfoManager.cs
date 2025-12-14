using ETModel;
using ETModel.Proto;
using Google.Protobuf.Collections;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Experimental.UIElements;

namespace ETModel
{
    /// <summary> 记录和更新玩家数据 </summary>
    public class TheWarPlayerInfoManager
    {
        private TheWarEnvironment m_env;
        private Dictionary<long, TheWarPlayerInfo> m_playerInfoDict = new Dictionary<long, TheWarPlayerInfo>();
        private Dictionary<int, TheWarCampInfo> m_campInfos = new Dictionary<int, TheWarCampInfo>();

        /// <summary> 本机玩家信息 </summary>
        public TheWarPlayerInfo SelfInfo
        {
            get
            {
                var selfPlayerId = m_env.SelfPlayerID;
                if (!m_playerInfoDict.ContainsKey(selfPlayerId))
                {
                    var temp = new TheWarPlayerInfo();
                    m_playerInfoDict.Add(selfPlayerId, temp);
                    temp.ExtraInfo = new TheWarPlayerInfo.PlayerExtraInfo(m_env);
                    temp.ExtraInfo.Init();
                }
                m_playerInfoDict.TryGetValue(selfPlayerId, out TheWarPlayerInfo self);
                return self;
            }
        }

        public List<TheWarPlayerInfo> GetAllPlayerInfo()
        {
            return m_playerInfoDict.Values.ToList();
        }

        public void Init(TheWarEnvironment env, TheWarEnvironment.InitData info)
        {
            this.m_env = env;

            _initPlayerInfo(info.RoomMembers);
            _initSelfPlayerExtraData(info.OwnedGrids, info.CollectionPos, info.ExtraInfo, info.BuyBackTime, info.BuyStamiaTime);
            _FillCampInfo(info.CampInfoList);
        }

        private void _FillCampInfo(IList<TheWarCampInfo> campInfoList)
        {
            foreach (var campInfo in campInfoList)
                m_campInfos[campInfo.Index] = campInfo;
        }

        private void _initSelfPlayerExtraData(IList<TheWarGridData> ownedGrids,
            IList<Vector2Int> markedGrids,
            TheWarPlayerDetailInfo playerData,
            int buyBackTime,
            int buyStamiaTime
            )
        {
            SelfInfo.FillExtraData(m_env, ownedGrids, markedGrids, playerData, buyBackTime, buyStamiaTime);
        }

        public List<int> GetAllGroup()
        {
            return m_campInfos.Keys.ToList();
        }

        public long GetCampScore(int groupId)
        {
            m_campInfos.TryGetValue(groupId, out TheWarCampInfo value);
            return value != null ? value.TheWarScore : default;
        }

        private void _initPlayerInfo(IList<TheWarPlayerInfo> roomMembers)
        {
            if (roomMembers == null) return;

            foreach (var memberInfo in roomMembers)
            {
                if (m_playerInfoDict.ContainsKey(memberInfo.PlayerId))
                {
                    m_playerInfoDict[memberInfo.PlayerId].FillData(memberInfo);
                }
                else
                    m_playerInfoDict[memberInfo.PlayerId] = memberInfo;
            }
        }

        public void AddNewPlayerInfo(IList<TheWarPlayerInfo> newJoinMembers)
        {
            if (newJoinMembers == null) return;

            foreach (var memberInfo in newJoinMembers)
            {
                m_playerInfoDict[memberInfo.PlayerId] = memberInfo;
            }

            EventManager.Dispatch(EventId.OnTheWarNewPlayerJoin);
        }

        /// <summary> 获取指定玩家阵营 </summary>
        /// <param name="playerId"></param>
        /// <returns></returns>
        public int GetPlayerGroup(long playerId)
        {
            if (!m_playerInfoDict.ContainsKey(playerId)) return -1;
            else return m_playerInfoDict[playerId].PlayerGroupId;
        }

        /// <summary> 添加玩家占领格子数据 </summary>
        /// <param name="newCellObj"></param>
        public void AddOccCellToPlayerInfo(TheWarLogicCell newCellObj)
        {
            if (newCellObj is LogicCell_FootHold footHoldCell)
            {
                if (footHoldCell.OccupierPlayerId > 0)
                {
                    if (!m_playerInfoDict.ContainsKey(footHoldCell.OccupierPlayerId))
                    {
                        return;
                    }

                    m_playerInfoDict[footHoldCell.OccupierPlayerId].OwnedCells.Add(footHoldCell.Position);
                }
            }
        }

        public TheWarPlayerInfo GetPlayerInfo(long playerId)
        {
            m_playerInfoDict.TryGetValue(playerId, out TheWarPlayerInfo value);
            return value;
        }

        public void UpdateCampInfo(SC_UpdateCampInfo msg)
        {
            m_campInfos[msg.CampInfo.Index] = msg.CampInfo;

            if (SelfInfo.ExtraInfo != null)
            {
                if (SelfInfo.ExtraInfo.CampId == msg.CampInfo.Index)
                {
                    SelfInfo.ExtraInfo.UpdateCampInfo(msg.CampInfo);
                }
            }

            EventManager.Dispatch(EventId.OnTheWarCampInfoChanged);
        }
    }

    public class TheWarPlayerInfo
    {
        /// <summary> PlayerId </summary>
        public long PlayerId { get; set; }
        /// <summary> 玩家所在阵营ID </summary>
        public int PlayerGroupId { get; set; }
        /// <summary> 玩家头像 </summary>
        public int Avatar { get; set; }
        /// <summary> 玩家头像框 </summary>
        public int AvatarBorder { get; set; }
        /// <summary> 玩家头像框显示排行 </summary>
        public int AvatarBorderRank { get; set; }
        /// <summary> 玩家等级 </summary>
        public int PlayerLevel { get; set; }
        /// <summary> 玩家名称 </summary>
        public string PlayerName { get; set; }
        /// <summary> 玩家VIP等级 </summary>
        public int VIPLevel { get; set; }
        /// <summary> 新称号 </summary>
        public int NewTitle { get; set; }
        /// <summary> 玩家占据的格子列表 </summary>
        public HashSet<Vector2Int> OwnedCells { get; set; } = new HashSet<Vector2Int>();
        /// <summary> 玩家占据的格子数量 </summary>
        public int OwnedCellCount => OwnedCells != null ? OwnedCells.Count : 0;
        /// <summary> 玩家额外信息(本机玩家才有的信息) </summary>
        public PlayerExtraInfo ExtraInfo;
        /// <summary> 玩家出生点 </summary>
        public Vector2Int SpawnPos { get; set; }
        public bool IsSelf => ExtraInfo != null;

        public void FillExtraData(TheWarEnvironment env,
            IList<TheWarGridData> ownedGrids,
            IList<Vector2Int> markedPos,
            TheWarPlayerDetailInfo playerData,
            int buyBackTime,
            int buyStamiaTime
            )
        {
            OwnedCells.Clear();
            foreach (var gridData in ownedGrids)
            {
                OwnedCells.Add(new Vector2Int(gridData.Pos.X, gridData.Pos.Y));
            }

            if (ExtraInfo == null)
                ExtraInfo = new PlayerExtraInfo(env);

            ExtraInfo.Init();
            ExtraInfo.SetData(ownedGrids, markedPos, playerData, buyBackTime, buyStamiaTime);
            ExtraInfo.UpdateCampInfo(playerData.CampInfo);
            ExtraInfo.DefaultMarkPos.Add(SpawnPos);
        }

        public void RemoveOccCell(Vector2Int pos)
        {
            if (OwnedCells.Remove(pos))
            {
                if (IsSelf)
                {
                    ExtraInfo.UpdateIncoming();
                    EventManager.Dispatch(EventId.SelfPlayerOccCellChanged);
                }
            }
        }

        public void AddOccCell(Vector2Int pos)
        {
            if (OwnedCells.Add(pos))
            {
                if (IsSelf)
                {
                    ExtraInfo.UpdateIncoming();
                    EventManager.Dispatch(EventId.SelfPlayerOccCellChanged);
                }
            }
        }

        public void FillData(TheWarPlayerInfo other)
        {
            PlayerId = other.PlayerId;
            PlayerGroupId = other.PlayerGroupId;
            Avatar = other.Avatar;
            AvatarBorder = other.AvatarBorder;
            AvatarBorderRank = other.AvatarBorderRank;
            PlayerLevel = other.PlayerLevel;
            PlayerName = other.PlayerName;
            VIPLevel = other.VIPLevel;
            SpawnPos = other.SpawnPos;
        }

        public class PlayerExtraInfo
        {
            private static readonly Array SUPPORT_INCOMING_ENUM = Enum.GetValues(typeof(SupportIncomingTypeEnum));
            /// <summary> 玩家收藏的格子列表 </summary>
            public HashSet<Vector2Int> MarkedCellPos { get; } = new HashSet<Vector2Int>();
            /// <summary> 默认收藏夹 </summary>
            public HashSet<Vector2Int> DefaultMarkPos { get; } = new HashSet<Vector2Int>();


            private int m_warGold_Amount;
            /// <summary> 玩家远征币数量 </summary>
            public int WarGold_Amount
            {
                get => m_warGold_Amount;
                set
                {
                    if (m_warGold_Amount == value) return;
                    m_warGold_Amount = value;

                    EventManager.Dispatch(EventId.SelfPlayerWarGoldChanged);

                    m_env.PlayerItemPool.UpdateRedNoticeState_CanMerge();
                }
            }
            private int m_warDP_Amount;
            /// <summary> 玩家开门资源数量 </summary>
            public int WarDP_Amount
            {
                get => m_warDP_Amount;
                set
                {
                    if (m_warDP_Amount == value) return;
                    m_warDP_Amount = value;

                    EventManager.Dispatch(EventId.SelfPlayerDPAmountChanged);
                }
            }

            private int m_stamia;
            /// <summary> 玩家体力值 </summary>
            public int Stamia
            {
                get => m_stamia;
                set
                {
                    if (m_stamia == value) return;

                    m_stamia = value;

                    EventManager.Dispatch(EventId.SelfPlayerStamiaChanged);
                }
            }

            public TheWarEnvironment m_env;
            private TheWarCampInfo m_campInfo;

            /// <summary> 玩家职位管理器 </summary>
            public TheWarJobTileManul JobTileManul { get; private set; }
            /// <summary> 玩家宠物库 </summary>
            public TheWarPetPool PetPool { get; private set; }
            /// <summary> 玩家道具库 </summary>
            public TheWarItemPool ItemPool { get; private set; }
            /// <summary> 玩家买活次数 </summary>
            public int BuyBackTimes { get; set; }
            /// <summary> 玩家购买体力次数 </summary>
            public int BuyStamiaTimes { get; set; }
            /// <summary> 玩家购买体力次数限制 </summary>
            public int BuyStamiaMaxTimes => m_env.ConstConfig.buystamiacost.Count;
            /// <summary> 玩家购买体力值</summary>
            public int StaminValue => m_env.ConstConfig.bustamiavalue;
            /// <summary> 阵营积分 </summary>
            public long CampScore => m_campInfo.TheWarScore;
            /// <summary> 阵营ID </summary>
            public int CampId => m_campInfo.Index;

            private DateTime m_lastClaimAFKRewardTime;
            /// <summary> 上次领取挂机资源时间 </summary>
            public DateTime LastClaimAFKRewardTime
            {
                get => m_lastClaimAFKRewardTime;
                set
                {
                    m_lastClaimAFKRewardTime = value;
                    EventManager.Dispatch(EventId.LastClaimAFKRewardTimeChanged);
                }
            }
            /// <summary> 玩家队伍管理器 </summary>
            public TheWarTeamManager TeamManager { get; private set; }

            private Dictionary<SupportIncomingTypeEnum, long> m_inCommingPerHourDict = new Dictionary<SupportIncomingTypeEnum, long>();
            private Dictionary<SupportIncomingTypeEnum, long> m_inCommingBossPlus = new Dictionary<SupportIncomingTypeEnum, long>();

            /// <summary> 更新阵营信息 </summary>
            /// <param name="campInfo"></param>
            public void UpdateCampInfo(TheWarCampInfo campInfo)
            {
                m_campInfo = campInfo;

                m_inCommingBossPlus.Clear();

                if (m_campInfo.BossEfficacymap != null)
                {
                    for (int i = 0; i < m_campInfo.BossEfficacymap.Efficacy.Count; i++)
                    {
                        var efficacyInfo = m_campInfo.BossEfficacymap.Efficacy[i];
                        long temp = default;

                        temp = GetBossEfficacyPlusFactor(SupportIncomingTypeEnum.DoorPoint);
                        SetBossEfficacyPlusFactor(SupportIncomingTypeEnum.DoorPoint, temp + efficacyInfo.DpEfficacy);
                        temp = GetBossEfficacyPlusFactor(SupportIncomingTypeEnum.HolyWater);
                        SetBossEfficacyPlusFactor(SupportIncomingTypeEnum.HolyWater, temp + efficacyInfo.HolyWaterEfficacy);
                        temp = GetBossEfficacyPlusFactor(SupportIncomingTypeEnum.WarGold);
                        SetBossEfficacyPlusFactor(SupportIncomingTypeEnum.WarGold, temp + efficacyInfo.GoldEfficacy);
                    }
                }
            }

            /// <summary> 判断一个位置是否是默认收藏 </summary>
            /// <param name="pos"></param>
            /// <returns></returns>
            public bool IsDefaultMarkPos(Vector2Int pos) => DefaultMarkPos.Contains(pos);

            /// <summary> 设置每分钟收入 </summary>
            /// <param name="type"></param>
            /// <param name="value"></param>
            public void SetIncommingPerhour(SupportIncomingTypeEnum type, long value)
            {
                m_inCommingPerHourDict[type] = value;
                EventManager.Dispatch(EventId.SelfPlayerIncomingPerhour);
            }
            /// <summary> 获取每小时收入(格子收入总和*Boss格子加成) </summary>
            /// <param name="type"></param>
            /// <returns></returns>
            public long GetIncommingPerhour(SupportIncomingTypeEnum type)
            {
                m_inCommingPerHourDict.TryGetValue(type, out long value);
                return value;
            }

            /// <summary> 获得Boss格子奖励加成系数 </summary>
            /// <param name="type"></param>
            /// <returns></returns>
            public long GetBossEfficacyPlusFactor(SupportIncomingTypeEnum type)
            {
                m_inCommingBossPlus.TryGetValue(type, out long value);
                return value;
            }

            /// <summary> 设置Boss格子奖励加成系数 </summary>
            void SetBossEfficacyPlusFactor(SupportIncomingTypeEnum type, long value)
            {
                m_inCommingBossPlus[type] = value;

                UpdateIncoming();
            }

            public PlayerExtraInfo(TheWarEnvironment env)
            {
                m_env = env;
            }

            public void Init()
            {
                if (JobTileManul == null)
                    JobTileManul = new TheWarJobTileManul(m_env);
                if (PetPool == null)
                    PetPool = new TheWarPetPool(m_env);
                if (ItemPool == null)
                    ItemPool = new TheWarItemPool(m_env);
                if (TeamManager == null)
                    TeamManager = new TheWarTeamManager(m_env);

                DefaultMarkPos.Clear();

                UpdateIncoming();
            }

            /// <summary> 更新玩家每小时收入 </summary>
            public void UpdateIncoming()
            {
                foreach (SupportIncomingTypeEnum incomingType in SUPPORT_INCOMING_ENUM)
                {
                    long res = 0;

                    foreach (var pos in m_env.SelfInfo.OwnedCells)
                    {
                        if (m_env.GetLogicCell(pos) is LogicCell_FootHold fh)
                        {
                            res += fh.GetIncomingPerHour(incomingType, out float plusFactor);
                        }
                    }

                    res = (int)(res * (1 + GetBossEfficacyPlusFactor(incomingType).ToFloat()));
                    SetIncommingPerhour(incomingType, res);
                }

            }

            public void SetData(IList<TheWarGridData> ownedGrids, IList<Vector2Int> markedPos, TheWarPlayerDetailInfo playerData, int buyBackTimes, int buyStamiaTimes)
            {
                BuyBackTimes = buyBackTimes;
                BuyStamiaTimes = buyStamiaTimes;
                JobTileManul.JobTileLevel = playerData.JobTileLevel;
                foreach (var taskData in playerData.JobTileTask.TargetGroup)
                {
                    JobTileManul.SetMissionStep(taskData.CfgId, taskData.Progress, taskData.Finished);
                }
                WarGold_Amount = playerData.WarGold;
                WarDP_Amount = playerData.WarDp;
                Stamia = playerData.Stamia;
                MarkedCellPos.Clear();
                foreach (var pos in markedPos)
                {
                    MarkedCellPos.Add(pos);
                }

                ItemPool.InitPool(playerData.ItemData, playerData.TechData);

                if (playerData.LastSettleTime == 0)
                    LastClaimAFKRewardTime = TheWarEnvironment.GetServerTime.Invoke();
                else
                    LastClaimAFKRewardTime = MonoCommonTools.SecTimestampToDateTimeMono(playerData.LastSettleTime);
            }

            public bool HasMarked(Vector2Int pos)
            {
                return MarkedCellPos.Contains(pos) || DefaultMarkPos.Contains(pos);
            }
        }
    }

    public enum SupportIncomingTypeEnum
    {
        /// <summary> 远征币 </summary>
        WarGold,
        /// <summary> 开门资源 </summary>
        DoorPoint,
        /// <summary> 圣水 </summary>
        HolyWater
    }
}
