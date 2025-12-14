using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using FightLogic_Hotfix.Scripts.Skill;
using GPCommon;
using System.Collections.Generic;
using System;

namespace ETHotfix
{
    public class EquipPage_SkillItem : UIControllerBase
    {
        [UIFieldInit("skillIcon")]
        public Image SkillIcon;
        [UIFieldInit("SkillSlot")]
        public ButtonEx ClickBtn;
        [UIFieldInit("skillName")]
        public Text SkillName;
        [UIFieldInit("LockFlag")]
        public GameObject LockFlag;

        public TheWarSkill DataContext { get; private set; }

        protected override void OnAwake()
        {
            ClickBtn.onClick.Add(OnClick);
        }

        private void OnClick()
        {
            if (DataContext.IsActivity)
            {
                FloatTipView.PopText(Input.mousePosition, TextAnchor.UpperCenter, new Vector2(0, 10),
                    GameDocument.Instance.StrLib[DataContext.SkillDescrib],
                    $"{GameDocument.Instance.StrLib[DataContext.SkillName]} ({CommonTools.GetLvlString(DataContext.SkillLevel).SetColor(Color.gray)})");
            }
            else
            {
                FloatTipView.PopText(Input.mousePosition, TextAnchor.UpperCenter, new Vector2(0, 10),
                    GameDocument.Instance.StrLib[DataContext.SkillDescrib],
                    $"{GameDocument.Instance.StrLib[DataContext.SkillName]} ({GameDocument.Instance.StrLib[3003].SetColor(Color.red)})");
            }
        }

        public void SetData(TheWarSkill data)
        {
            DataContext = data;
            SkillIcon.SetSprite(data.SkillIcon);
            if (data.IsActivity)
            {
                SkillName.text = string.Empty;//GameDocument.Instance.StrLib[DataContext.SkillName];
                SkillIcon.color = Color.white;
                SkillName.color = (0xfaac05ff).Hex2Color();
                LockFlag.SetActiveEx(false);
            }
            else
            {
                SkillName.text = string.Format(GameDocument.Instance.StrLib[3632], data.ActiveTechLevel);
                SkillIcon.color = new Color(0.5f, 0.5f, 0.5f, 1);
                SkillName.color = Color.red;
                LockFlag.SetActiveEx(true);
            }
        }
    }
}
