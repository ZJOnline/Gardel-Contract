using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using GameClass;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETHotfix.PetUtils;

namespace ETHotfix
{
    [UIViewModel("RuneMakeView", EnumUIType.Window)]
    public partial class RuneMakeView : UIViewModelBase
    {
        private Rune m_rune;
        RuneManager runeManager;
        RuneRarityUp rarityUpInfo;
        protected override void OnAwake()
        {
            makeBtm_ButtonEx.onClick.Add(OnMake);
            Btn_Close.onClick.Add(Hide);
            runeManager = GameDocument.Instance.RuneManager;
        }
        protected override void OnClickMask()
        {

        }
        private void OnMake()
        {
            if (ResUtil.TryUseResNotShowTips(rarityUpInfo.Consumes))
                runeManager.ReqMakeRune(new Google.Protobuf.Collections.RepeatedField<string>() { m_rune.Id }, (isSuccess) =>
                {
                    if (isSuccess)
                    {
                        TipsView.ShowTipsView(GameDocument.Instance.StrLib[4527]);
                        Hide();
                    }
                });
        }

        protected override void OnShow()
        {
        }
        public void SetData(Rune petRuneInfo)
        {
            if (!runeManager.CanMakeRune(petRuneInfo.RuneBookId))
            {
                Debug.LogError("该符文不能提升品质");
                Hide();
                return;
            }
            m_rune = petRuneInfo;
            rarityUpInfo = runeManager.GetRarityUpInfo(petRuneInfo.RuneBookId);
            currentRune.SetData(m_rune);
            Rune targetRune = new Rune();
            m_rune.CopyToOtherRune(targetRune);
            targetRune.RuneBookId = rarityUpInfo.TargetRuneId;
            nextRune.SetData(targetRune);


            Dictionary<int, PropertyLvlUpdata> basePropertyDic = new Dictionary<int, PropertyLvlUpdata>();
            List<PropertyLvlUpdata> basePropertyList = new List<PropertyLvlUpdata>();
            var targetBaseProperties = runeManager.GetPetRuneExpCfgByRun(targetRune.RuneBookId, targetRune.RuneLvl).baseproperties;
            foreach (var item in targetBaseProperties)
            {
                var key = item[0];
                var value = item[1];
                if (!basePropertyDic.ContainsKey(key))
                {
                    basePropertyDic.Add(key, new PropertyLvlUpdata() { target = value, type = key });
                }
                else
                {
                    Debug.LogError("符文基础属性不能重复");
                }
            }
            foreach (var item in m_rune.RuneBaseProperty.Property)
            {
                var key = item.PropertyType;
                var value = item.PropertyValue;
                if (!basePropertyDic.ContainsKey(key))
                {
                    basePropertyDic.Add(key, new PropertyLvlUpdata() { current = value, type = key });
                }
                else
                {
                    var property = basePropertyDic[key];
                    property.current = value;
                }
            }
            foreach (var item in basePropertyDic)
            {
                basePropertyList.Add(item.Value);
            }
            baseProperties_UIControlPool.UpdateList<PropertyLvlUpdata, PropertiesLvlUpWithAddItem>(basePropertyList);


            List<PropertyLvlUpdata> exPropertyList = new List<PropertyLvlUpdata>();
            if (m_rune.RuneExProperty != null)
            {
                foreach (var item in m_rune.RuneExProperty.Property)
                {
                    exPropertyList.Add(new PropertyLvlUpdata() { current = item.PropertyValue, type = item.PropertyType });
                }
            }
            exProperties_UIControlPool.UpdateList<PropertyLvlUpdata, PropertiesUnknownUpItem>(exPropertyList);
            consumes_UIControlPool.UpdateList<List<int>, ConsumeBar>(rarityUpInfo.Consumes);
            var currentCfg = runeManager.PetRuneBaseFindId(petRuneInfo.RuneBookId);
            var targetCfg = runeManager.PetRuneBaseFindId(targetRune.RuneBookId);
            currentRuneName.text = GameDocument.Instance.StrLib[currentCfg.runename].SetNameByQuality(currentCfg.runerarity);
            nextRuneName.text = GameDocument.Instance.StrLib[targetCfg.runename].SetNameByQuality(targetCfg.runerarity); ;
        }
    }
}
