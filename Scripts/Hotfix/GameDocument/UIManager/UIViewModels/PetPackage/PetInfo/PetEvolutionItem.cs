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
    public partial class PetEvolutionItem : UIControllerBase
    {
        [UIFieldInit("evolve")]
        public UnityEngine.UI.Image evolve_Image;
        [UIFieldInit("evolve")]
        public ButtonEx evolve_ButtonEx;
        [UIFieldInit("currentAblity")]
        public UnityEngine.UI.Text currentAblity;
        [UIFieldInit("nextAblity")]
        public UnityEngine.UI.Text nextAblity;
        [UIFieldInit("allProperties")]
        public UnityEngine.UI.GridLayoutGroup allProperties_GridLayoutGroup;
        [UIFieldInit("allProperties")]
        public ETHotfix.UIControlPool allProperties_UIControlPool;
        [UIFieldInit("current")]
        public UnityEngine.UI.Image current_Image;
        [UIFieldInit("current")]
        public ETHotfix.PetSkillIconItem current_PetSkillIconItem;
        [UIFieldInit("current")]
        public UnityEngine.UI.LayoutElement current_LayoutElement;
        [UIFieldInit("next")]
        public UnityEngine.UI.Image next_Image;
        [UIFieldInit("next")]
        public ETHotfix.PetSkillIconItem next_PetSkillIconItem;
        [UIFieldInit("next")]
        public UnityEngine.UI.LayoutElement next_LayoutElement;
        [UIFieldInit("skillItem")]
        public UnityEngine.GameObject skillItem;
        [UIFieldInit("nextLvl")]
        public UnityEngine.UI.Text nextLvl;
        [UIFieldInit("currentLvl")]
        public UnityEngine.UI.Text currentLvl;


        private PetInfo petinfo;
        private RuneManager manager;
        private BagManager bagManager;
        private PlayerManager playerMnager;
        private StrLib strLib;
        public bool resCondition;
        List<int> showProperites;
        List<PropertyLvlUpdata> propertyLvlUpdatas = new List<PropertyLvlUpdata>();
        private bool hasNewSkill;

        protected override void OnAwake()
        {
            manager = GameDocument.Instance.RuneManager;
            showProperites = GameDocument.Instance.GameConfig.petevolutionproperies;
        }
        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
        }
        public void SetInfo(PetInfo petInfo)
        {
            this.petinfo = petInfo;
            propertyLvlUpdatas.Clear();
            var runes = manager.GetPetRunes(petInfo.petProto.Id);
            Dictionary<int, double> currentDic = PropertyTool.GetSumPropety(runes, petInfo.petProto, petInfo.GemCfgId, true, true);

            int rarity = petInfo.petProto.PetRarity;
            int nextPetLvl = petInfo.Level + 1;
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


            hasNewSkill = false;
            for (int i = 0; i < petInfo.PetConfig.skill.Count; i++)
            {
                int lvlUp = SkillUtil.GetSkillLvl(petInfo.PetConfig.skill[i], nextPetLvl, petinfo.EvolveLv);
                int lvl = SkillUtil.GetSkillLvl(petInfo.PetConfig.skill[i], currentPetLvl, petinfo.EvolveLv);
                if (lvlUp > lvl)
                {
                    hasNewSkill = true;
                    current_PetSkillIconItem.SetInfo(petinfo.PetConfig, i, currentPetLvl, petinfo.EvolveLv);
                    next_PetSkillIconItem.SetInfo(petinfo.PetConfig, i, nextPetLvl, petinfo.EvolveLv);
                    break;//只显示一个技能
                }
            }
            skillItem.gameObject.SetActive(hasNewSkill);
        }
    }
}