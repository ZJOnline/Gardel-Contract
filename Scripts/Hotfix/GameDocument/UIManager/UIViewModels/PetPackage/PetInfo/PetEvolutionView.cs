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
using FightLogic_Hotfix.Scripts.Skill;

namespace ETHotfix
{
    /// <summary>
    /// 宠物突破
    /// </summary>
    [UIViewModel("PetEvolutionView", EnumUIType.Window)]
    public partial class PetEvolutionView : UIViewModelBase
    {
        private PetInfo petinfo;
        private PetViewManager manager;
        private BagManager bagManager;
        private PlayerManager playerMnager;
        private StrLib strLib;
        public bool resCondition;
        private bool hasNewSkill;
        private List<List<int>> currentLvlUpConsume;
        public System.Action SendMessageAction;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.PetViewManager;
            bagManager = GameDocument.Instance.BagManager;
            playerMnager = GameDocument.Instance.PlayerManager;
            strLib = GameDocument.Instance.StrLib;
            evolve_ButtonEx.onClick.Add(() =>
            {
                SendMessageAction?.Invoke();
                Hide();
            });
            Btn_Close.onClick.Add(() => Hide());
        }
        protected override void OnShow()
        {
            manager.OnPetLvlUpdate += Manager_OnPetLvlUpdate; ;
        }


        protected override void OnHide()
        {
            manager.OnPetLvlUpdate -= Manager_OnPetLvlUpdate; ;
        }
        private void Manager_OnPetLvlUpdate(string obj)
        {
            if (petinfo.InsId == obj)
            {
                var newPet = manager.FindPetInfoByIdx(obj);
                currentLvlUpConsume = PetTools.GetPetUpConsume(PetUpType.level, newPet);//防止数据错误
                if (currentLvlUpConsume.FirstOrDefault((it) => it[1] == GameDocument.Instance.GameConfig.petbreakresid) == null)
                {
                    Debug.Log("发现模拟升级错误");
                    Hide();
                }
            }
        }

        public void SetInfo(PetInfo petInfo, System.Action onfinsh)
        {
            SendMessageAction = onfinsh;
            this.petinfo = petInfo;
            currentLvlUpConsume = PetTools.GetPetUpConsume(PetUpType.level, petInfo);

            var runes = GameDocument.Instance.RuneManager.GetPetRunes(petInfo.petProto.Id);
            Dictionary<int, double> currentDic = PropertyTool.GetSumPropety(runes, petInfo.petProto, petInfo.GemCfgId, true, true);

            int rarity = petInfo.petProto.PetRarity;
            int nextPetLvl = petInfo.Level + 1;
            int currentPetLvl = petInfo.Level;
            Dictionary<int, double> nextDic = PropertyTool.GetSumPropety(runes, petInfo.Id, nextPetLvl, rarity, petInfo.UpPropertys, petInfo.GemCfgId, true, true, false);

            foreach (var item in ConsumeBars_ConsumeBar)
            {
                item.Hide();
            }
            for (int i = 0; i < currentLvlUpConsume.Count; i++)
            {
                int type = currentLvlUpConsume[i][0];
                if (i < ConsumeBars_ConsumeBar.Count)
                {
                    ConsumeBars_ConsumeBar[i].Show();
                    ConsumeBars_ConsumeBar[i].SetCfgInfo(currentLvlUpConsume[i], true, true);
                }
            }
            hasNewSkill = false;
            for (int i = 0; i < petInfo.PetConfig.skill.Count; i++)
            {
                int lvlUp = SkillUtil.GetSkillLvl(petInfo.PetConfig.skill[i], nextPetLvl, petInfo.EvolveLv);
                int lvl = SkillUtil.GetSkillLvl(petInfo.PetConfig.skill[i], currentPetLvl, petInfo.EvolveLv);
                if (lvlUp > lvl)
                {
                    hasNewSkill = true;
                    break;//只显示一个技能
                }
            }
            if (hasNewSkill)
            {
                HasSkillPetEvolutionItem.Show();
                NotSkillPetEvolutionItem.Hide();
                HasSkillPetEvolutionItem.SetInfo(petinfo);
            }
            else
            {
                HasSkillPetEvolutionItem.Hide();
                NotSkillPetEvolutionItem.Show();
                NotSkillPetEvolutionItem.SetInfo(petinfo);
            }
        }
    }
}