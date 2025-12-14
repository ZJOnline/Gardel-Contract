using ETModel;
using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.Skill;
using System.Collections.Generic;

public static class SummonUtil
{
    public static SummonConfig GetConfig(int configId)
    {
        return LogicConfigManager.Instance.SummonConfig_id[configId];
    }

    /// <summary>
    /// 获取拥有独立技能的召唤物的技能列表
    /// </summary>
    /// <param name="configId"></param>
    /// <returns></returns>
    public static List<PetSkillData> GetSkillList(int configId, int petLvl = 0)
    {
        SummonConfig config = GetConfig(configId);
        List<PetSkillData> skillList = new List<PetSkillData>();
        if (config != null)
        {
            if (config.skillcase == 1)
            {
                for (var i = 0; i < config.skilllist.Count; i++)
                {
                    int skillId = config.skilllist[i];
                    int skillLevel = petLvl <= 0 ? 1 : PetConfigUtil.GetSkillLevel(skillId, petLvl, 0);
                    if (skillLevel > 0)
                    {
                        var skillData = new PetSkillData();
                        skillData.skillId = skillId;
                        skillData.skillLevel = skillLevel;
                        skillList.Add(skillData);
                    }
                }
            }
            else
            {
                Log.Error("此召唤物继承召唤者技能，并没有独立技能：" + configId);
            }
        }
        else
        {
            Log.Error("此召唤未配置：" + configId);
        }
        return skillList;
    }
}
