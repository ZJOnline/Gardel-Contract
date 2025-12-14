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
    /// 客户端算的属性
    /// </summary>
    [UIViewModel("PetAdvanceInfoView", EnumUIType.Window)]
    public partial class PetAdvanceInfoView : UIViewModelBase
    {
        private PetInfo petinfo;
        private PetViewManager manager;
        private BagManager bagManager;
        private PetAdvanceManager advanceManager;
        private PlayerManager playerMnager;
        private StrLib strLib;
        public System.Action SendMessageAction;
        public bool resCondition;
        List<int> showProperites;
        List<PropertyLvlUpdata> propertyLvlUpdatas = new List<PropertyLvlUpdata>();
        protected override void OnAwake()
        {
            showProperites = GameDocument.Instance.GameConfig.petadvanceproperies;
            manager = GameDocument.Instance.PetViewManager;
            bagManager = GameDocument.Instance.BagManager;
            playerMnager = GameDocument.Instance.PlayerManager;
            advanceManager = GameDocument.Instance.PetAdvanceManager;
            strLib = GameDocument.Instance.StrLib;
            evolve_ButtonEx.onClick.Add(() =>
            {
                if (PetTools.CanDiscardPet(manager.currentSetting.PetAdvance.AdvanceResourcesList.Where((s) => s.IsPet && !s.IsEmpty).Count()))
                {
                    advanceManager.PetAdvance();
                    SendMessageAction?.Invoke();
                }
                else
                {
                    TipsView.ShowTipsView(string.Format(GameDocument.Instance.StrLib[7607], GameDocument.Instance.PrepareWarManager.UnlockPosition));
                }
                Hide();
            });
            Btn_Close.onClick.Add(() => Hide());
        }
        public void Init(PetInfo petinfo, bool resCondition)
        {
            this.petinfo = petinfo;
            this.resCondition = resCondition;
            propertyLvlUpdatas.Clear();
            List<PetUpProperties> petUpProperty = new List<PetUpProperties>();
            manager.PetUpPropertirs.TryGetValue(PetUpType.rarity, out petUpProperty);


            currentLvl.text = petinfo.petProto.PetRarity.GetPetMaxLvlByRarity().ToString();
            var runes = GameDocument.Instance.RuneManager.GetPetRunes(petinfo.petProto.Id);
            Dictionary<int, double> currentDic = PropertyTool.GetSumPropety(runes, petinfo.petProto, petinfo.GemCfgId, true, true);

            int rarity = petinfo.petProto.PetRarity + 1;
            Dictionary<int, double> nextDic = PropertyTool.GetSumPropety(runes, petinfo.Id, petinfo.Level, rarity, petinfo.UpPropertys, petinfo.GemCfgId, true, true, false);

            maxlvl.text = rarity.GetPetMaxLvlByRarity().ToString();

            foreach (var key in showProperites)
            {
                int current = (int)currentDic[key];
                int next = (int)nextDic[key];
                propertyLvlUpdatas.Add(new PropertyLvlUpdata() { current = current, target = next, type = key });
            }
            allProperties_UIControlPool.UpdateList<PropertyLvlUpdata, PropertiesLvlUpItem>(propertyLvlUpdatas);
            currentPetItem.SetPet(petinfo);
            targetItem.SetPetConfig(petinfo.PetConfig, petinfo.Level, petinfo.Rarity + 1, petinfo.EvolveLv);
            evolve_ButtonEx.interactable = resCondition;
            lackTip_LocalizationText.gameObject.SetActive(!resCondition);
            currentAblity.text = petinfo.Ability.ToKMString();
            var addFightNumber = petinfo.GetAddFihtNumber();
            nextAblity.text = FightPowerUtils.GetFightingValue(petinfo.Id, petinfo.Level, rarity, petinfo.EvolveLv,
                petinfo.UpPropertys, runes, petinfo.GemCfgId, true, false, addFightNumber.x, addFightNumber.y).ToKMString();
        }
    }
}
