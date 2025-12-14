using ETModel;
using ETModel.Proto;
using Excel;
using Google.Protobuf.Collections;
using GPCommon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace ETModel
{
    /// <summary>
    /// 据点
    /// </summary>
    public class LogicCell_FootHold : TheWarLogicCell
    {
        /// <summary> 缓存格子血量信息 </summary>
        private Dictionary<string, int> m_formPetHpRate = new Dictionary<string, int>();
        /// <summary> 缓存格子Buff信息 </summary>
        private List<Vector2Int> m_buffList = new List<Vector2Int>();

        /// <summary> 当前占领玩家ID </summary>
        public long OccupierPlayerId => GetProperty(TheWarCellPropertyEnum.TwcpOccupierPlayerId);
        /// <summary> 是否是玩家出生点 </summary>
        public bool PlayerSpawn => GetProperty(TheWarCellPropertyEnum.TwcpPlayerSpawn).ToBool();
        /// <summary> 是否可驻扎 </summary>
        public bool CanStationTroop => GetProperty(TheWarCellPropertyEnum.TwcpCanStationTroop).ToBool();
        /// <summary> 表示是否是自己占领的格子 </summary>
        public bool IsSelfCell => OccupierPlayerId == m_env.SelfInfo.PlayerId;
        /// <summary> 驻扎魔灵最低品质要求 </summary>
        public int StationTroopsQualityMinLimit => GetProperty(TheWarCellPropertyEnum.TwcpStationTroopQuality).ToInt();
        /// <summary> 当前FightMakeId </summary>
        public int FightMakeId => GetProperty(TheWarCellPropertyEnum.TwcpFightMakeCfgId).ToInt();
        /// <summary> 指示该据点是否在战斗中 </summary>
        public bool IsBattling => GetProperty(TheWarCellPropertyEnum.TwcpBattlingTarget) > 0;
        /// <summary> 占领格子所需体力(PVE) </summary>
        public int CostStamia_PVE => GetProperty(TheWarCellPropertyEnum.TwcpOccupyMonsterNeedEnergy).ToInt();
        /// <summary> 占领格子所需体力(PVP) </summary>
        public int CostStamia_PVP => GetProperty(TheWarCellPropertyEnum.TwcpOccupyPlayerNeedEnergy).ToInt();
        /// <summary> 表示是否处于移除中状态 </summary>
        public bool IsRemoving => GetProperty(TheWarCellPropertyEnum.TwcpRealClearTimeStamp) > 0;
        /// <summary> 移除时间 </summary>
        public DateTime RemainRemoveTime => MonoCommonTools.SecTimestampToDateTimeMono(GetProperty(TheWarCellPropertyEnum.TwcpRealClearTimeStamp));
        /// <summary> 装备掉落组配置ID </summary>
        public int DropItemConfigId => GetProperty(TheWarCellPropertyEnum.TwcpDropItemCfgId).ToInt();
        /// <summary> 驻扎配置组ID </summary>
        public int StationConfigID => GetProperty(TheWarCellPropertyEnum.TwcpStationTroopBuffCfgIg).ToInt();
        /// <summary> 领地积分奖励 </summary>
        public int TheWarScore => GetProperty(TheWarCellPropertyEnum.TwcpOccCellWarScore).ToInt();
        /// <summary> 占领时间 </summary>
        public DateTime OccupyTime => MonoCommonTools.SecTimestampToDateTimeMono(GetProperty(TheWarCellPropertyEnum.TwcpOccupyTime));
        /// <summary> 占领后保护时间 </summary>
        public long ProtectCD => GetProperty(TheWarCellPropertyEnum.TwcpCellProtectTime);
        /// <summary> 保护时间的结束时间 </summary>
        public DateTime ProtectedEndTime => OccupyTime.AddSeconds(ProtectCD);
        /// <summary> 是否处于保护中 </summary>
        public bool IsInProtected => m_env.ServerTime < ProtectedEndTime;
        /// <summary> 据点类型标记 </summary>
        public WarCellTagFlag CellTag => (WarCellTagFlag)GetProperty(TheWarCellPropertyEnum.TwcpCellTag);
        /// <summary> 是否属于自己的格子并且已驻扎宠物 </summary>
        public bool IsSelfCellStationed
        {
            get => GetProperty(TheWarCellPropertyEnum.TwcpIsSelfCellStationed).ToBool();
            set => ChangeProperty(new WarTileProperty(TheWarCellPropertyEnum.TwcpIsSelfCellStationed) { RawValue = value ? 1 : 0 });
        }
        /// <summary> 关联BOSS格子,如果不为空,表示BOSS被打败时此格子的Block属性会变为False </summary>
        public LogicCell_FootHold SourceBossCell { get; internal set; }
        /// <summary> 表示是否可以领取资源 </summary>
        public bool CanClaimAFKReward
        {
            get
            {
                var conf = m_env.ConstConfig;
                return (m_env.ServerTime - m_env.SelfExtraInfo.LastClaimAFKRewardTime).TotalMinutes >= conf.cooldown_of_claimafkreward;
            }
        }
        /// <summary> 表示格子是否为本阵营占领的格子(自己占领的也返回true) </summary>
        public bool IsSelfGroupOcc
        {
            get
            {
                if (IsSelfCell) return true;

                var occGroup = m_env.PlayerInfoManager.GetPlayerGroup(OccupierPlayerId);
                var selfGroup = m_env.SelfInfo.PlayerGroupId;
                return occGroup == selfGroup;
            }
        }

        /// <summary> 格子上驻扎宠物列表 </summary>
        public TheWarPetInfo StationTroopPet => m_env.TeamManager.GetStationTroopInfo(Position).GetStationPet();

        /// <summary> 记录格子上宠物血量信息 </summary>
        /// <param name="petIndex"></param>
        /// <param name="hpRate"></param>
        public void RecordFormPetHP(string petIndex, int hpRate)
        {
            m_formPetHpRate[petIndex] = hpRate;
        }

        public void SetExtraBuff(List<Vector2Int> buffList)
        {
            m_buffList = buffList;
        }

        public LogicCell_FootHold(TheWarCell cellInfo, TheWarEnvironment env, WarTile tileAsset)
            : base(cellInfo, env, tileAsset)
        {
        }

        public bool HasTag(WarCellTagFlag enumValue)
        {
            return (CellTag & enumValue) == enumValue;
        }

        /// <summary> 获得格子挂机资源每小时产量(包含驻扎加成) </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public long GetIncomingPerHour(SupportIncomingTypeEnum type, out float plusFactor)
        {
            long res = 0;
            switch (type)
            {
                case SupportIncomingTypeEnum.DoorPoint:
                    res = (long)(GetProperty(TheWarCellPropertyEnum.TwcpDpefficacy).ToFloat() * 60f); break;
                case SupportIncomingTypeEnum.HolyWater:
                    res = (long)(GetProperty(TheWarCellPropertyEnum.TwcpHolyWarterEfficacy).ToFloat() * 60f); break;
                case SupportIncomingTypeEnum.WarGold:
                    res = (long)(GetProperty(TheWarCellPropertyEnum.TwcpWarGoldEfficacy).ToFloat() * 60f); break;
            }
            plusFactor = GetStationTroopsPlusFactor(type).ToFloat();

            return (long)(res * (1 + plusFactor));
        }

        /// <summary> 获得格子挂机资源加成系数 </summary>
        public long GetStationTroopsPlusFactor(SupportIncomingTypeEnum type)
        {
            var conf = GetStationConfig();
            if (conf != null)
            {
                switch (type)
                {
                    case SupportIncomingTypeEnum.DoorPoint: return conf.dpplus;
                    case SupportIncomingTypeEnum.HolyWater: return conf.holywaterplus;
                    case SupportIncomingTypeEnum.WarGold: return conf.wargoldplus;
                }
            }

            return default;
        }

        public TheWarGridStationConfig GetStationConfig()
        {
            if (StationTroopPet != null && StationTroopPet.HasPetData)
            {
                return m_env.GetStationConfig(StationConfigID, StationTroopPet.Rarity);
            }
            else return default;
        }

        protected override void GetSubOptions(ref OperationEnum op)
        {
            if (IsBlock) return;

            if (m_env.PlayerInfoManager.SelfInfo.PlayerId == OccupierPlayerId)
            {
                op |= OperationEnum.GiveOcc;

                if (CanStationTroop)
                    op |= OperationEnum.Station;
            }
            else if (m_env.RegionSet.GetGroup(Position) != m_env.SelfInfo.PlayerGroupId)
            {
                op |= OperationEnum.Attack;
            }
        }

        protected override void OnPropertyChanged(long oldValue, long newValue, TheWarCellPropertyEnum propType)
        {
            if (propType == TheWarCellPropertyEnum.TwcpOccupierPlayerId) //掠夺者发生变化时,更新区域信息
            {
                if (oldValue != 0)
                {
                    var group = m_env.PlayerInfoManager.GetPlayerGroup(oldValue);
                    m_env.RegionSet.RemoveCellFromRegion(group, this);

                    TheWarPlayerInfo playerInfo = m_env.PlayerInfoManager.GetPlayerInfo(oldValue);
                    playerInfo?.RemoveOccCell(Position);
                }
                if (newValue != 0)
                {
                    var newGroup = m_env.PlayerInfoManager.GetPlayerGroup(newValue);
                    m_env.RegionSet.AddCellToRegion(newGroup, this);

                    TheWarPlayerInfo playerInfo = m_env.PlayerInfoManager.GetPlayerInfo(newValue);
                    playerInfo?.AddOccCell(Position);
                }

                UpdateSelfCellStationState();
            }
        }

        /// <summary> 更新格子是否有任意宠物驻扎 </summary>
        public void UpdateSelfCellStationState()
        {
            IsSelfCellStationed = IsSelfCell && m_env.TeamManager.GetStationTroopInfo(Position).IsAnyPetStation;
        }

        /// <summary> 获得该格子上的宠物血量比例,返回false表示不需要显示血量 </summary>
        /// <param name="petIndex"></param>
        /// <returns></returns>
        public bool GetFormPetHp(string petIndex, out int value)
        {
            if (petIndex.IsNullOrEmpty())
            {
                value = 1000; return true;
            }

            if (!m_formPetHpRate.TryGetValue(petIndex, out value))
            {
                value = 1000;
            }
            return true;
        }

        public List<Vector2Int> GetFormBuffs()
        {
            return m_buffList;
        }
    }
}
