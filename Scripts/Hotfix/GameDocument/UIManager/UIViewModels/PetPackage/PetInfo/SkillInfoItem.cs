using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System;
using GameClass;

namespace ETHotfix
{
    public partial class SkillInfoItem : UIControllerBase
    {
        [UIFieldInit("Icon")]
        public UnityEngine.UI.Image Icon_Image;
        [UIFieldInit("Icon")]
        public ButtonEx Icon_ButtonEx;
        [UIFieldInit("skillName")]
        public GameClass.UI.LocalizationText skillName;
        [UIFieldInit("cd")]
        public GameClass.UI.LocalizationText cd_LocalizationText;
        [UIFieldInit("cd")]
        public UnityEngine.UI.LayoutElement cd_LayoutElement;
        [UIFieldInit("skillDesc")]
        public GameClass.UI.LocalizationText skillDesc;
        [UIFieldInit("Cri")]
        public GameClass.UI.LocalizationImage Cri;

        private PetSkillConfig skillCfg;
        private int skillIndex;
        private PetViewManager manager;

        protected override void OnAwake()
        {
            manager = GameDocument.Instance.PetViewManager;
        }

        public void SetInfo(PetSkillConfig skillCfg)
        {
            this.skillCfg = skillCfg;
            SetPetSkillKind(skillCfg);
            if (skillCfg.showonui == 1)
            {
                gameObject.SetActive(true);
                Icon_Image.SetSprite(skillCfg.icon);
            }
            else
            {
                gameObject.SetActive(false);
                return;
            }
            List<Excel.PetSkillLevelConfig> configs = manager.GetPetLevelSkillsBySkillId(skillCfg.skillid);
            if (configs.Count > 0)
            {
                PetSkillLevelConfig skillLvlCfg = configs[0];
                skillDesc.text = SkillUtil.GetSkillDesc(skillCfg.skillid, 1);//等级1表示技能描述
                cd_LocalizationText.text = skillLvlCfg.cd > 0 ? string.Format(GameDocument.Instance.StrLib[1026], skillLvlCfg.cd.ToString().SetColor(Color.green)) : "";
                skillName.text = GameDocument.Instance.StrLib[skillCfg.skillname];
            }
            else
            {
                gameObject.SetActive(false);
            }
        }
        private void SetPetSkillKind(PetSkillConfig skillCfg)
        {
            if (skillCfg.kind == 2)
            {//必杀技
                Cri.gameObject.SetActive(true);
                Cri.SetSprite(UISpriteLoader.PetView._cw_mz_bishaji);
            }
            else if (skillCfg.kind == 3)
            {
                Cri.gameObject.SetActive(true);
                Cri.SetSprite(UISpriteLoader.PetView._cw_mz_ruchangji);
            }
            else
            {
                Cri.gameObject.SetActive(false);
            }
        }
    }
}