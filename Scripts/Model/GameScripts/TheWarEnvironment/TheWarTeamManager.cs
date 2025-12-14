using ETModel;
using ETModel.Proto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace ETModel
{
    /// <summary> 管理和维护远征队伍相关信息 </summary>
    public class TheWarTeamManager
    {
        private Dictionary<Vector2Int, TheWarStationTroopsData> m_stationDict = new Dictionary<Vector2Int, TheWarStationTroopsData>();

        public TheWarEnvironment m_env;
        /// <summary> 队伍->宠物实例ID map </summary>
        public Dictionary<WarTeamType, TheWarTeamData> m_teamDict = new Dictionary<WarTeamType, TheWarTeamData>();
        public bool m_isInitialized;

        /// <summary> 设置或获取当前使用的队伍 </summary>
        public TheWarTeamData CurrentUse { get; set; }

        public TheWarTeamManager(TheWarEnvironment env)
        {
            m_env = env;
            foreach (WarTeamType enumValue in Enum.GetValues(typeof(WarTeamType)))
            {
                if (enumValue == WarTeamType.WttNull) continue;

                m_teamDict.Add(enumValue, new TheWarTeamData(m_env, enumValue));
            }
            foreach (var team in m_teamDict.Values)
            {
                CurrentUse = team;
                break;
            }
        }

        /// <summary> 获取进攻队伍信息 </summary>
        /// <returns></returns>
        public async ETTask<List<TheWarTeamData>> BeginGetAttackTeamDataList()
        {
            if (!m_isInitialized)
            {
                await Awaiters.Until(() => m_isInitialized);
            }

            List<TheWarTeamData> res = new List<TheWarTeamData>();
            foreach (var teamData in m_teamDict.Values)
            {
                if (teamData.AttackTeam) res.Add(teamData);
            }
            return res;
        }

        public IDictionary<WarTeamType, TheWarTeamData> GetTeamDataList()
        {
            if (!m_isInitialized) return default;

            return m_teamDict;
        }

        /// <summary> 查询指定宠物所在队伍 </summary>
        /// <param name="petInfo"></param>
        /// <returns></returns>
        public WarTeamType GetPetInTeam(TheWarPetInfo petInfo)
        {
            if (!petInfo.HasPetData) return WarTeamType.WttNull;

            foreach (var item in m_teamDict)
            {
                if (item.Value.CheckIsInTeam(petInfo))
                {
                    return item.Key;
                }
            }

            return WarTeamType.WttNull;
        }


        public void RemovePetFromAllTeam(long petIdx)
        {
            foreach (var team in m_teamDict.Values)
            {
                team.RemovePet(petIdx);
            }
        }

        /// <summary> 获得指定格子的驻扎信息 </summary>
        /// <param name="cellPos"></param>
        /// <returns></returns>
        public TheWarStationTroopsData GetStationTroopInfo(Vector2Int cellPos)
        {
            m_stationDict.TryGetValue(cellPos, out TheWarStationTroopsData value);
            if (value == null)
            {
                value = new TheWarStationTroopsData(cellPos, m_env);
                m_stationDict[cellPos] = value;
            }
            return value;
        }

        /// <summary> 获得指定格子的驻扎信息 </summary>
        /// <param name="cellPos"></param>
        /// <returns></returns>
        public TheWarStationTroopsData GetStationTroopInfo(Position cellPos)
        {
            return GetStationTroopInfo(new Vector2Int(cellPos.X, cellPos.Y));
        }
    }

    public class TheWarTeamData
    {
        public bool AttackTeam => TeamType == WarTeamType.WttAttackTeam;
        /// <summary> 队伍类型 </summary>
        public WarTeamType TeamType { get; private set; }
        /// <summary> 队伍序号 </summary>
        public int IndexInTeamList => (int)TeamType - 1;
        /// <summary> 队伍名称 </summary>
        public int TeamName
        {
            get
            {
                switch (TeamType)
                {
                    case WarTeamType.WttAttackTeam: return 3624;
                    //case WarTeamType.WttDefenseTeam1: return 3625;
                    //case WarTeamType.WttDefenseTeam2: return 3626;
                    //case WarTeamType.WttDefenseTeam3: return 3627;
                    default: return 0;
                }
            }
        }
        /// <summary> 队伍已解锁格子数量 </summary>
        public int CurrentSlotUnlock => m_env.PlayerJobTileManul.CurrentConf.teammaxpetcount;
        /// <summary> 队伍最大格子数量 </summary>
        public int MaxSlot => m_petSlotList.Count;

        public List<TeamSlot> m_petSlotList = new List<TeamSlot>();
        public List<TeamSkill> m_skillInsideList = new List<TeamSkill>() { null, null };
        private TheWarEnvironment m_env;

        public TheWarTeamData(TheWarEnvironment env, WarTeamType teamType)
        {
            m_env = env;
            TeamType = teamType;
            for (int i = 0; i < m_env.PlayerJobTileManul.FinalTeamSlotCountLimit; i++)
            {
                var teamSlot = new TeamSlot(env, i);
                m_petSlotList.Add(teamSlot);
            }
        }


        /// <summary> 判断指定宠物是否在队伍中 </summary>
        /// <param name="petInfo"></param>
        /// <returns></returns>
        public bool CheckIsInTeam(TheWarPetInfo petInfo)
        {
            foreach (var slot in m_petSlotList)
            {
                if (slot.PetIdx == petInfo.InsIdLong)
                    return true;
            }

            return false;
        }

        /// <summary> 获取指定位置的技能ID,未装备技能返回null </summary>
        /// <para>slotIndex 范围[0-1]</para>
        /// <returns></returns>
        public TeamSkill GetSkillIdBySlotId(int slotIndex)
        {
            if (slotIndex < 0) return null;
            if (slotIndex > m_skillInsideList.Count) return null;

            return m_skillInsideList[slotIndex];
        }
        public int GetOnlySkillIdBySlotId(int slotIndex)
        {
            TeamSkill skillIdBySlotId = GetSkillIdBySlotId(slotIndex);
            return skillIdBySlotId == null ? 0 : skillIdBySlotId.SkillId;
        }
        /// <summary> 获取队伍中的位置对象 </summary>
        /// <returns></returns>
        public List<TeamSlot> GetTeamSlotList()
        {
            return m_petSlotList;
        }


        public System.Action SkillEquipUpdate;


        public void RemovePet(long petIdx)
        {
            foreach (var slot in m_petSlotList)
            {
                if (slot.PetIdx == petIdx)
                {
                    slot.PetIdx = 0; return;
                }
            }
        }

        public class TeamSlot
        {
            public TheWarEnvironment m_env;

            /// <summary> 当前位置宠物实例id </summary>
            public long PetIdx { get; set; }
            /// <summary> 指示该位置是否已解锁 </summary>
            public bool IsLocked => m_env.PlayerJobTileManul.JobTileLevel < UnlockJobLevel;
            /// <summary> 解锁位置所需职位等级 </summary>
            public int UnlockJobLevel { get; private set; }
            /// <summary> 位置序号 </summary>
            public int SlotIndex { get; private set; }

            public TeamSlot(TheWarEnvironment env, int slotIndex)
            {
                m_env = env;
                SlotIndex = slotIndex;
                UnlockJobLevel = m_env.PlayerJobTileManul.GetTeamSlotUnlockJobLevel(SlotIndex);
            }

            public void SetPet(long petIdx)
            {
                PetIdx = petIdx;
            }
        }

        public class TeamSkill
        {
            public int SkillId { get; private set; }
            public int SkillLevel { get; private set; }

            public TeamSkill(int skillId, int skillLevel)
            {
                SkillId = skillId;
                SkillLevel = skillLevel;
            }
        }
    }

    /// <summary>
    /// 驻扎相关宠物数据
    /// </summary>
    public class TheWarStationTroopsData
    {
        public Vector2Int CellPos { get; }
        private readonly TheWarEnvironment m_env;

        TheWarPetInfo stationPet;

        /// <summary> 指示该位置是否有任意宠物驻扎 </summary>
        public bool IsAnyPetStation { get; private set; }

        public TheWarStationTroopsData(Vector2Int cellPos, TheWarEnvironment env)
        {
            CellPos = cellPos;
            m_env = env;
        }

        private bool checkAnyPetStation()
        {
            return stationPet != null;
        }

        /// <summary> 获取格子上驻扎得宠物,null表示该位置为空 </summary>
        /// <returns></returns>
        public TheWarPetInfo GetStationPet()
        {
            return stationPet;
        }

        /// <summary> 更新驻扎信息 </summary>
        /// <param name="index"></param>
        /// <param name="petIdx"></param>
        public void ChangeStationPet(TheWarPetInfo petInfo)
        {
            stationPet = petInfo;

            if (petInfo == null && IsAnyPetStation)
            {
                IsAnyPetStation = checkAnyPetStation();
            }
            else if (petInfo != null && !IsAnyPetStation)
            {
                IsAnyPetStation = true;
            }

            if (m_env.GetLogicCell(CellPos) is LogicCell_FootHold fh)
            {
                fh.UpdateSelfCellStationState();
            }

            EventManager.Dispatch(EventId.StationTroopsInfoChanged, this);
        }
    }
}
