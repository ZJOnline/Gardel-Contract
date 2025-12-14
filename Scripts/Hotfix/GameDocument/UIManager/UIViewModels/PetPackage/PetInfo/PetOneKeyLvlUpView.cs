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
    /// <summary>
    /// 宠物一键升级view
    /// </summary>
    [UIViewModel("PetOneKeyLvlUpView", EnumUIType.Window)]
    public partial class PetOneKeyLvlUpView : UIViewModelBase
    {
        PetViewManager manager;
        private List<List<int>> currentLvlUpConsume;
        private List<List<int>> sumLvlUpConsume = new List<List<int>>();
        List<PropertyLvlUpdata> propertyLvlUpdatas = new List<PropertyLvlUpdata>();
        List<int> showProperites;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.PetViewManager;
            showProperites = GameDocument.Instance.GameConfig.petevolutionproperies;
            Btn_Close.onClick.Add(Hide);
            lvlUpBtn_ButtonEx.onClick.Add(() =>
            {

                if (!PetTools.CanPetLvlUpWithTip(petinfo.InsId, targetLvl))
                {
                    return;
                }
                manager.PetLvlUp(petinfo.InsId, 0, targetLvl - petinfo.Level, null);
                Hide();
            });
            PreHot();
        }
        /// <summary>
        /// 预热
        /// </summary>
        void PreHot()
        {
            if (manager.PetDataInfoDic.Count > 0)
            {
                PetTools.GetLvlUpPetMaxLvl(manager.PetDataInfoDic.First().Value, null, sumLvlUpConsume, 20);
            }
            currentLvlUpConsume = new List<List<int>>(sumLvlUpConsume.Count);
        }
        protected override void OnClickMask()
        {
            Hide();
        }
        List<Vector2Int> skillList = new List<Vector2Int>();
        private PetInfo petinfo;
        int targetLvl;
        public void SetPet(PetInfo petInfo, List<List<int>> extraRes)
        {
            this.petinfo = petInfo;
            skillList.Clear();
            propertyLvlUpdatas.Clear();
            targetLvl = PetTools.GetLvlUpPetMaxLvl(petInfo, extraRes, sumLvlUpConsume);

            var runes = GameDocument.Instance.RuneManager.GetPetRunes(petInfo.petProto.Id);
            Dictionary<int, double> currentDic = PropertyTool.GetSumPropety(runes, petInfo.petProto, petInfo.GemCfgId, true, true);

            int rarity = petInfo.petProto.PetRarity;
            int nextPetLvl = targetLvl;
            int currentPetLvl = petInfo.Level;

            currentLvl.text = currentPetLvl.ToString();
            nextLvl.text = nextPetLvl.ToString();

            Dictionary<int, double> nextDic = PropertyTool.GetSumPropety(runes, petInfo.Id, nextPetLvl, rarity, petInfo.UpPropertys, petInfo.GemCfgId, true, true, false);

            foreach (var key in showProperites)
            {
                int current = (int)currentDic[key];
                int next = (int)nextDic[key];
                propertyLvlUpdatas.Add(new PropertyLvlUpdata() { current = current, target = next, type = key });
            }
            allProperties_UIControlPool.UpdateList<PropertyLvlUpdata, PropertiesLvlUpItem>(propertyLvlUpdatas);

            currentAblity.text = petInfo.Ability.ToKMString();
            var addFightNumber = petinfo.GetAddFihtNumber();
            nextAblity.text = FightPowerUtils.GetFightingValue(petInfo.Id, nextPetLvl, rarity, petinfo.EvolveLv, petInfo.UpPropertys, runes, petInfo.GemCfgId, true, false, addFightNumber.x, addFightNumber.y).ToKMString();
            currentLvlUpConsume.Clear();
            for (int i = 0; i < sumLvlUpConsume.Count; i++)
            {
                if (sumLvlUpConsume[i][2] > 0)
                {
                    currentLvlUpConsume.Add(sumLvlUpConsume[i]);
                }
            }
            consumeNode_UIControlPool.UpdateList<List<int>, ConsumeBar>(currentLvlUpConsume);
            bool hasNewSkill = false;
            for (int i = 0; i < petInfo.PetConfig.skill.Count; i++)
            {
                PetSkillConfig skillItem = manager.PetSkillByIdFindId(petInfo.PetConfig.skill[i]);
                if (skillItem.showonui != 1)
                    continue;
                int lvlUp = SkillUtil.GetSkillLvl(petInfo.PetConfig.skill[i], nextPetLvl, petInfo.EvolveLv);
                int lvl = SkillUtil.GetSkillLvl(petInfo.PetConfig.skill[i], currentPetLvl, petInfo.EvolveLv);
                if (lvlUp > lvl)
                {
                    hasNewSkill = true;
                    skillList.Add(new Vector2Int(i, lvl == 0 ? 1 : 0));
                }
            }
            if (hasNewSkill)
            {
                skills.gameObject.SetActive(true);
                skillNode_UIControlPool.UpdateList<Vector2Int, SkillLvlUpItem>(skillList, (s) => s.SetSkill(petInfo.PetConfig, nextPetLvl, petinfo.EvolveLv));
            }
            else
            {
                skills.gameObject.SetActive(false);
            }
        }
    }
}