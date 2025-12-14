using ETModel.Proto;
using Excel;
using FightLogic_Hotfix.Scripts.Skill;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace ETModel
{
    public class TheWarPetInfo
    {
        public bool HasPetData => m_rawData != null;
        /// <summary> 指示该位置是否未解锁 </summary>
        public bool IsLockedPetSlot
        {
            get
            {
                var index = m_env.PlayerPetPool.GetPetIndex(this);
                var currentMax = m_env.PlayerJobTileManul.CurrentJobtilePetCount;
                return index + 1 > currentMax;
            }
        }
        /// <summary> 指示该位置是否可以添加宠物 </summary>
        public bool EnableAdd => !IsLockedPetSlot && !HasPetData;
        private WarPetData m_rawData;
        private TheWarEnvironment m_env;
        private Dictionary<int, long> m_petPropDict = new Dictionary<int, long>();
        public long InsIdLong { get; private set; }
        /// <summary> 指示是否已驻扎 </summary>
        public bool IsResident => ResidentIndex >= 0 ? true : false;
        /// <summary> 驻扎格子位置 </summary>
        public Vector2Int ResidentPos { get; private set; }
        /// <summary> 驻扎索引 </summary>
        public int ResidentIndex { get; private set; } = -1;

        public TheWarPetInfo(TheWarEnvironment env)
        {
            m_env = env;
        }

        public void FillPetData(WarPetData rawData)
        {
            m_rawData = rawData;
            PetConfig = m_env.ExcelLoader.GetExcelData<Excel.PetBaseProperties>()["petid"][m_rawData.PetCfgId];
            InsIdLong = long.Parse(rawData.PetId);

            m_petPropDict.Clear();
            UpdateProp(m_rawData.PropDict);
            UpdateStationTroopsInfo(m_rawData.StationIndex, m_rawData.StationTroopsPos);
        }

        /// <summary> 获得该位置解锁职位等级 </summary>
        /// <returns></returns>
        public int GetUnLockJobTileLevel()
        {
            var index = m_env.PlayerPetPool.GetPetIndex(this);
            for (int jobLevel = 1; jobLevel <= m_env.JobTileMaxLevel; jobLevel++)
            {
                var conf = m_env.PlayerJobTileManul.FindJobTileConfigByLevel(jobLevel);
                if (index < conf.maxpetcount)
                {
                    return jobLevel;
                }
            }

            return -1;
        }

        public void UpdateProp(WarPetPropertyDict newPropDict)
        {
            for (int i = 0; i < newPropDict.Keys.Count; i++)
            {
                var key = newPropDict.Keys[i];
                var value = newPropDict.Values[i];
                m_petPropDict[key] = value;
            }
        }

        public void UpdateStationTroopsInfo(int index, Position cellPos)
        {
            if (IsResident)
            {
                var stationTroop = m_env.TeamManager.GetStationTroopInfo(ResidentPos);
                if (stationTroop != null)
                {
                    var oldPet = stationTroop.GetStationPet();
                    if (oldPet == this)
                        stationTroop.ChangeStationPet(null);
                }
            }

            ResidentIndex = index;
            if (cellPos != null)
                ResidentPos = new Vector2Int(cellPos.X, cellPos.Y);

            if (index != -1)
            {
                var stationTroop = m_env.TeamManager.GetStationTroopInfo(cellPos);
                stationTroop?.ChangeStationPet(this);

                m_env.TeamManager.RemovePetFromAllTeam(InsIdLong);
            }
        }

        public int HPFactor
        {
            get
            {
                if (m_petPropDict.TryGetValue(1001, out long value)) return (int)value;
                else return 1000;
            }
        }

        public PetClass PetClass => (PetClass)PetConfig.petclass;

        public string InsId => m_rawData.PetId;

        public int Id => m_rawData.PetCfgId;

        public int Level => m_rawData.PetLevel;

        public int UpLvl => m_rawData.Awake;

        public long Ability => m_rawData.Ability;

        public int PetType => PetConfig.pettype;

        public int Rarity => m_rawData.PetQuality;

        public int GemCfgId => m_rawData.VoidStoneId;

        public string GemId => string.Empty;

        public PetBaseProperties PetConfig { get; private set; }

        public int EvolveLv => m_rawData.EvolveLv;
    }
}
