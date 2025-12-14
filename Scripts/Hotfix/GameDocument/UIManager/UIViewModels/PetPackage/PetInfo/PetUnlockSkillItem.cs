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
    public partial class PetUnlockSkillItem : UIControllerBase, IUIPool<Vector2Int>
    {
        [UIFieldInit("Name")]
        public GameClass.UI.LocalizationText Name;
        [UIFieldInit("Lvl")]
        public GameClass.UI.LocalizationText Lvl_LocalizationText;
        [UIFieldInit("Lvl")]
        public UnityEngine.UI.Outline Lvl_Outline;
        [UIFieldInit("Icon")]
        public UnityEngine.UI.Image Icon;

        PetViewManager manager;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.PetViewManager;
        }
        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
        }
        public void SetSkill(int skillId, int skillLvl)
        {
            PetSkillConfig skillCfg = manager.PetSkillByIdFindId(skillId);
            Name.text = GameDocument.Instance.StrLib[skillCfg.skillname];
            Lvl_LocalizationText.text = CommonTools.GetLvlString(skillLvl);
            Icon.SetSprite(skillCfg.icon);
        }

        public void PoolSetData(Vector2Int data)
        {
            SetSkill(data.x, data.y);
        }
    }
}