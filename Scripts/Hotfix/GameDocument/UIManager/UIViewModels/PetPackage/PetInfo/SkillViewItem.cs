using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using GameClass;
using ETHotfix.GameManager;
using FightLogic_Hotfix.Scripts.Skill;
using UnityEngine.UI;

namespace ETHotfix
{
    public enum SkillPos
    {
        Left,
        Right
    }
    /// <summary>
    /// 技能界面
    /// </summary>
    public partial class SkillViewItem : UIControllerBase
    {
        [UIFieldInit("skillName")]
        public GameClass.UI.LocalizationText skillName_LocalizationText;
        [UIFieldInit("skillName")]
        public UnityEngine.UI.LayoutElement skillName_LayoutElement;
        [UIFieldInit("skillDesc")]
        public GameClass.UI.LocalizationText skillDesc;
        [UIFieldInit("skillBg")]
        public UnityEngine.UI.Image skillBg_Image;
        [UIFieldInit("skillBg")]
        public UnityEngine.UI.VerticalLayoutGroup skillBg_VerticalLayoutGroup;
        [UIFieldInit("skillBg")]
        public UnityEngine.UI.ContentSizeFitter skillBg_ContentSizeFitter;
        [UIFieldInit("skillLevels")]
        public UnityEngine.UI.VerticalLayoutGroup skillLevels;
        [UIFieldInit("line")]
        public UnityEngine.GameObject line;
        [UIFieldInit("cd")]
        public GameClass.UI.LocalizationText cd_LocalizationText;
        [UIFieldInit("cd")]
        public UnityEngine.UI.LayoutElement cd_LayoutElement;

        string parameterColor = "#1DB527";
        string redColor = "#FF0000";
        private PetViewManager manager;
        List<SkillLevelItem> skillLevelItems = new List<SkillLevelItem>();
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.PetViewManager;
        }

        private bool IsPlayerSkill(int skillId)
        {
            foreach (Excel.Playerskill it in GameDocument.Instance.PrepareWarManager.AllSkillConfig)
            {
                if (it.id == skillId)
                {
                    return true;
                }
            }
            return false;
        }

        public void SetSkill(int skillId, int lvl, int evolveLv)
        {
            if (manager.PetSkillByIdFindId(skillId) != null)
            {
                Excel.PetSkillConfig skillConfig = manager.PetSkillByIdFindId(skillId);
                int level = lvl;
                bool isPlayerSkill = IsPlayerSkill(skillId);
                if (!isPlayerSkill)
                {
                    level = SkillUtil.GetSkillLvl(skillId, lvl, evolveLv);
                }
                skillName_LocalizationText.text = GameDocument.Instance.StrLib[skillConfig.skillname] + (level > 0 ? "(" + CommonTools.GetLvlString(level) + ")" : ("(" + GameDocument.Instance.StrLib[3003] + ")").SetColorByForamt(redColor));
                int cd = 0;
                if (level > 0)
                {
                    Excel.PetSkillLevelConfig skillLvlCfg = manager.GetSkillLvlCfg(skillId, level);
                    if (skillLvlCfg != null)
                    {
                        cd = skillLvlCfg.cd;
                    }
                }
                else
                {
                    level = 1;
                    Excel.PetSkillLevelConfig skillLvlCfg = manager.GetSkillLvlCfg(skillId, level);
                    if (skillLvlCfg != null)
                    {
                        cd = skillLvlCfg.cd;
                    }
                }
                int showSkillLvl = isPlayerSkill ? level : 1;//由于人物技能和宠物技能显示规则不一样。（人物技能显示的是每级的描述，宠物技能显示的是第一级的描述）

                if (skillConfig.kind == (int)SkillKindEnum.Ultimate)//如果是必杀技，显示特殊说明
                {
                    cd_LocalizationText.text = GameDocument.Instance.StrLib[4181];
                }
                else
                {
                    cd_LocalizationText.text = cd > 0 ? string.Format(GameDocument.Instance.StrLib[1026], cd.ToString().SetColor(Color.green)) : "";
                }

                skillDesc.text = SkillUtil.GetSkillDesc(skillId, showSkillLvl, parameterColor);//等级1表示技能描述
                List<Excel.PetSkillLevelConfig> configs = manager.GetPetLevelSkillsBySkillId(skillId);
                foreach (SkillLevelItem item in skillLevelItems)
                {
                    item.gameObject.SetActive(false);
                }
                if (isPlayerSkill)
                {
                    line.gameObject.SetActive(false);
                }
                else
                {
                    if (configs.Count > 1)
                    {
                        for (int i = 1; i < configs.Count; i++)
                        {
                            int index = i - 1;
                            if (skillLevelItems.Count <= index)
                            {
                                skillLevelItems.Add(CreateChildController<SkillLevelItem>("skillLevelItem", skillLevels.transform));
                            }
                            skillLevelItems[index].SetInfo(configs[i], lvl, evolveLv);
                        }
                    }
                    line.gameObject.SetActive(configs.Count > 1);
                }
                LayoutRebuilder.ForceRebuildLayoutImmediate(skillBg_Image.rectTransform);
            }
            else
            {
                skillName_LocalizationText.text = string.Empty;
                skillDesc.text = string.Empty;
            }
        }
    }
}