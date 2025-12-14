using Excel;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ETHotfix
{
    public static class SkillUtil
    {
        /// <summary>
        /// 查找进化技能
        /// </summary>
        /// <param name="skills"></param>
        public static int GetEvolutionIndexSkill(List<int> skills)
        {
            int index = 0;
            foreach (var skillId in skills)
            {
                PetSkillConfig skillItem = GameDocument.Instance.PetViewManager.PetSkillByIdFindId(skillId);
                if (skillItem.kind == (int)(FightLogic_Hotfix.Scripts.Skill.SkillKindEnum.Evolution))
                {
                    return index;
                }
                index++;
            }
            return -1;
        }

        public static string GetToNextSkillTip(this PetSkillLevelConfig config, string colorFormat = "")
        {
            return string.Format(GameDocument.Instance.StrLib[config.nextdesc], config.nextdescparam.Select((it) => (colorFormat == "" ? it.ToString() : it.ToString().SetColorByForamt(colorFormat))).ToArray());
        }
        public static string GetSkillDesc(this PetSkillLevelConfig config, string colorFormat = "")
        {
            return string.Format(GameDocument.Instance.StrLib[config.desc], config.descparam.Select((it) => (colorFormat == "" ? it.ToString() : it.ToString().SetColorByForamt(colorFormat))).ToArray());
        }
        public static string GetSkillDesc(int id, int skillLvl, string colorFormat = "")
        {
            string str = string.Empty;
            var config = GameDocument.Instance.PetViewManager.GetSkillLvlCfg(id, skillLvl);
            try
            {
                if (config != null)
                    str = config.GetSkillDesc(colorFormat);
            }
            catch (Exception ex)
            {
                Debug.LogError(string.Format("PetSkillLevelConfig配置出问题 id:{0} level:{1} error:{2}", id, skillLvl, ex));
            }
            return str;

        }

        public static int GetSkillLvl(int id, int petLvl, int evolveLv)
        {
            List<PetSkillLevelConfig> skills = GameDocument.Instance.PetViewManager.GetPetLevelSkillsBySkillId(id);
            int index = -1;
            for (int i = 0; i < skills.Count; i++)
            {
                if (skills[i].unlockevolution > 0)
                {
                    if (evolveLv < skills[i].unlockevolution)
                    {
                        index = i;
                        break;
                    }
                }
                else
                {
                    if (petLvl < skills[i].unlocklvl)
                    {
                        index = i;
                        break;
                    }
                }
            }
            if (index == -1)
            {
                index = skills.Count;
            }
            return index;
        }
        public static PetSkillLevelConfig GetPetSkillLevelCfg(int skillId, int petLvl, int evolveLv)
        {
            int skillLvl = GetSkillLvl(skillId, petLvl, evolveLv);
            var cfg = GameDocument.Instance.PetViewManager.GetSkillLvlCfg(skillId, skillLvl);
            return cfg;
        }
        public static bool TryGetTagSpriteByKind(int kind, out string spriteName)
        {
            FightLogic_Hotfix.Scripts.Skill.SkillKindEnum skillKindEnum = (FightLogic_Hotfix.Scripts.Skill.SkillKindEnum)kind;
            spriteName = string.Empty;
            switch (skillKindEnum)
            {
                case FightLogic_Hotfix.Scripts.Skill.SkillKindEnum.Ultimate:
                    spriteName = UISpriteLoader.PetView._cw_mz_bishaji;
                    break;
                case FightLogic_Hotfix.Scripts.Skill.SkillKindEnum.Born:
                    spriteName = UISpriteLoader.PetView._cw_mz_ruchangji;
                    break;
                case FightLogic_Hotfix.Scripts.Skill.SkillKindEnum.Evolution:
                    spriteName = UISpriteLoader.PetView._cw_mz_jinhuaji;
                    break;
                default:
                    return false;
            }
            return true;
        }
    }
}
