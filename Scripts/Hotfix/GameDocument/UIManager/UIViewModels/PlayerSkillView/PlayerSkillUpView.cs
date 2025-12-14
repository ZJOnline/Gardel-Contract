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
using ETHotfix.PetUtils;

namespace ETHotfix
{
    [UIViewModel("PlayerSkillUpView", EnumUIType.Window)]
    public partial class PlayerSkillUpView : UIViewModelBase
    {
        PlayerSkill skill;
        PlayerSkillConfig cfg;
        PlayerSkillConfig nextCfg;
        protected override void OnAwake()
        {
            Btn_OneKeyLvUp_ButtonEx.onClick.Add(OnOneKeyLvlUp);
            Btn_LvUp_ButtonEx.onClick.Add(OnLvlUp);
            Btn_Close.onClick.Add(Hide);
        }

        private void OnLvlUp()
        {
            if (nextCfg != null && ResUtil.TryUseResNotShowTip(nextCfg.upconsume))
                GameDocument.Instance.PlayerManager.CSPlayerSkillLvUp(skill.SkillCfgId, false);
        }

        private void OnOneKeyLvlUp()
        {
            if (nextCfg != null && ResUtil.TryUseResNotShowTip(nextCfg.upconsume))
                GameDocument.Instance.PlayerManager.CSPlayerSkillLvUp(skill.SkillCfgId, true);
        }

        private void OnSkillUpdate(int arg1, int arg2)
        {
            if (skill == null) return;
            if (arg1 == skill.SkillCfgId)
            {
                skill.SkillLv = arg2;
                RefreshView();
            }
        }
        protected override void OnShow()
        {
            GameDocument.Instance.PlayerManager.PlayerSkillLvlUpdate += OnSkillUpdate;
        }


        protected override void OnHide()
        {
            GameDocument.Instance.PlayerManager.PlayerSkillLvlUpdate -= OnSkillUpdate;
        }

        public void SetInfo(PlayerSkill playerSkill)
        {
            skill = playerSkill;
            string title = GameDocument.Instance.StrLib[GameDocument.Instance.PrepareWarManager.FindSkillConfigById(skill.SkillCfgId).name];
            Title_LocalizationText.text = title;
            RefreshView();

        }
        private void RefreshView()
        {
            cfg = GameDocument.Instance.PlayerManager.GetPlayerSkillConfig(skill.SkillCfgId, skill.SkillLv);
            var currentLvlCfg = GameDocument.Instance.PetViewManager.GetSkillLvlCfg(skill.SkillCfgId, skill.SkillLv);
            var playerSkillConfigs = GameDocument.Instance.PlayerManager.GetPlayerSkillConfigs(skill.SkillCfgId);
            int maxLvl = playerSkillConfigs.Last().level;

            bool isMax = skill.SkillLv >= maxLvl;
            nextCfg = null;
            if (!isMax)
            {
                nextCfg = GameDocument.Instance.PlayerManager.GetPlayerSkillConfig(skill.SkillCfgId, skill.SkillLv + 1);
                var nextLvlCfg = GameDocument.Instance.PetViewManager.GetSkillLvlCfg(skill.SkillCfgId, skill.SkillLv + 1);
                NextLvl_LocalizationText.text = CommonTools.GetLvlString(skill.SkillLv + 1);
                NextDesc_LocalizationText.text = nextLvlCfg.GetSkillDesc();
                bool playerEnough = nextLvlCfg.unlocklvl <= GameDocument.Instance.PlayerManager.PlayerLv;
                NextLockTip.gameObject.SetActive(!playerEnough);
                if (!playerEnough)
                    NextLockTip.text = string.Format(GameDocument.Instance.StrLib[1439], nextCfg.playerlv);
                Btn_OneKeyLvUp_ButtonEx.interactable = playerEnough;
                Btn_LvUp_ButtonEx.interactable = playerEnough;
                consumeBar_ConsumeBar.SetCfgInfo(nextCfg.upconsume, true, true);
                List<int> oneKeyConsume = new List<int>() { nextCfg.upconsume[0], nextCfg.upconsume[1], nextCfg.upconsume[2] };
                //能够升到的等级
                int canLvl = nextCfg.level;
                foreach (var it in playerSkillConfigs)
                {
                    if (it.level > nextCfg.level)
                    {
                        oneKeyConsume[2] += it.upconsume[2];
                        if ((it.playerlv <= GameDocument.Instance.PlayerManager.PlayerLv) && ResUtil.EnoughRes(oneKeyConsume))
                        {
                            canLvl = it.level;
                        }
                        else {
                            oneKeyConsume[2] -= it.upconsume[2];
                        }
                    }
                }
                OneKeyText.text = string.Format(GameDocument.Instance.StrLib[1437], canLvl);
                OneKeyConsumeBar_ConsumeBar.SetCfgInfo(oneKeyConsume, true, true);
                CurrentLvl_LocalizationText.text = CommonTools.GetLvlString(skill.SkillLv);
                CurrentDesc_LocalizationText.text = currentLvlCfg.GetSkillDesc();
            }
            else
            {
                MaxLvl_LocalizationText.text = CommonTools.GetLvlString(skill.SkillLv);
                MaxDesc_LocalizationText.text = currentLvlCfg.GetSkillDesc();
            }

            Noraml.SetActive(!isMax);
            Max.SetActive(isMax);
        }

    }
}