using ETHotfix.Proto;
using ETModel;
using Google.Protobuf.Collections;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ETHotfix.GameManager
{
    public class TempTeamManager : GameDocManagerBase
    {

        private Dictionary<TeamNumEnum, TempTeamData> tempDic { get; set; }

        public TempTeamManager()
        {
            tempDic = new Dictionary<TeamNumEnum, TempTeamData>();
        }

        public void SaveTempData(TeamNumEnum teamNum, RepeatedField<PositionPetMap> petMap, RepeatedField<SkillMap> skillMap, long power)
        {
            tempDic[teamNum] = new TempTeamData(teamNum, petMap, skillMap, power);
        }

        public async ETTask SaveTeamDataToServer(TeamNumEnum teamNum)
        {
            if (tempDic.ContainsKey(teamNum))
            {
                var data = tempDic[teamNum];
                await GameDocument.Instance.PrepareWarManager.SetTeamInfoPet(data.teamNum, data.petMap, data.skillMap);
                tempDic.Remove(teamNum);
            }
        }

        public void RemoveTempData(TeamNumEnum teamNum)
        {
            if (tempDic.ContainsKey(teamNum))
            {
                tempDic.Remove(teamNum);
            }
        }

        public TempTeamData GetTempTeamData(TeamNumEnum teamNum)
        {
            if (tempDic.ContainsKey(teamNum))
            {
                return tempDic[teamNum];
            }
            return null;
        }

        public TeamInfo GetTempTeamInfo(TeamNumEnum teamNum)
        {
            if (tempDic.ContainsKey(teamNum))
            {
                var data = tempDic[teamNum];
                return GetSaveTeamInfo(data.teamNum, data.petMap, data.skillMap);
            }
            return null;
        }

        public override void Reset()
        {
            tempDic.Clear();
        }

        /// <summary>
        /// 当前编队保存成TeamInfo
        /// </summary>
        public TeamInfo GetSaveTeamInfo(TeamNumEnum teamNum, RepeatedField<PositionPetMap> petMap, RepeatedField<SkillMap> skillMap)
        {
            TeamInfo saveInfo = null;
            if (GameDoc.PrepareWarManager.AllTeams.ContainsKey(teamNum))
            {
                saveInfo = GameDoc.PrepareWarManager.AllTeams[teamNum];
            }
            TeamInfo info = new TeamInfo();
            info.TeamNum = teamNum;
            info.TeamName = saveInfo == null ? "" : saveInfo.TeamName;
            info.PetMap = new RepeatedField<PetMap>();
            foreach (var pet in petMap)
            {
                info.PetMap.Add(new PetMap() { Position = (int)pet.Position, PetIdx = pet.PetIdx });
            }
            info.LinkSkillId1 = 0;
            info.LinkSkillId2 = 0;
            foreach (var skill in skillMap)
            {
                switch (skill.SkillPosition)
                {
                    case TeamSkillPositionEnum.TspePosition1:
                        info.LinkSkillId1 = skill.SkillCfgId;
                        break;
                    case TeamSkillPositionEnum.TspePosition2:
                        info.LinkSkillId2 = skill.SkillCfgId;
                        break;
                    default:
                        break;
                }
            }
            info.IsLock = saveInfo == null ? false : saveInfo.IsLock;
            return info;
        }
    }

    public class TempTeamData
    {
        public TeamNumEnum teamNum;
        public RepeatedField<PositionPetMap> petMap;
        public RepeatedField<SkillMap> skillMap;
        public long power;
        public TempTeamData(TeamNumEnum _teamNum, RepeatedField<PositionPetMap> _petMap, RepeatedField<SkillMap> _skillMap, long _power)
        {
            teamNum = _teamNum;
            petMap = _petMap;
            skillMap = _skillMap;
            power = _power;
        }
    }
}
