using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using System.Collections.Generic;
using System.Linq;
using Excel;

namespace ETHotfix
{
    [UIViewModel("PetGemAttributesView", EnumUIType.Window)]
    public partial class PetGemAttributesView : UIViewModelBase
    {

        private Action Okaction;
        protected override void OnAwake()
        {
            Btn_Ok_ButtonEx.onClick.Add(() =>
            {
                Okaction?.Invoke();
                Hide();
            });
        }

        protected override void OnShow()
        {

        }

        public void SetData(PetGemInfo petGemInfo, Action action)
        {
            Okaction = action;
            CurPetGemItem.SetData(petGemInfo);
            CurName.text = petGemInfo.Name.SetNameByQuality(petGemInfo.petGemConfig.rarity_hight);
            //基础属性
            var allbaseproperties = petGemInfo.petGemConfig.baseproperties.GetPetPropertyData();
            List<PetPropertyData> nextPropaetryData = new List<PetPropertyData>();
            List<PetPropertyData> nextAdvanceproperties = new List<PetPropertyData>();
            var next = GameDocument.Instance.PetGemManager.FindPetGemConfigByRarityStarNext(petGemInfo.Rarity, petGemInfo.Star, petGemInfo.GemType,petGemInfo.Level);
            if (next != null)
            {
                var nextPetGemInfo = new PetGemInfo(new Gem() { GemConfigId = next.id });
                NextPetGemItem.SetData(nextPetGemInfo);
                NextName.text = nextPetGemInfo.Name.SetNameByQuality(next.rarity_hight);
                nextPropaetryData = next.baseproperties.GetPetPropertyData();
                nextAdvanceproperties = nextPetGemInfo.AdvancesConfig.advanceproperties.GetPetPropertyData();
                var a = GameDocument.Instance.PetGemManager.GetRarityGemType(next);
                Newpropetyy_UIControlPool.UpdateList<PetGemConfig, PetGemLockProperty>(a);
            }
            List<PetGemAttributesData> all = new List<PetGemAttributesData>();
            foreach (var item in allbaseproperties)
            {
                var temp = nextPropaetryData.FirstOrDefault(s => s.PropertyType == item.PropertyType);
                if (temp != null)
                {
                    all.Add(new PetGemAttributesData() { OldpetProperty = item, NewpetProperty = temp });
                }
            }
            for (int i = 0; i < baseProperty_PetGemAttributesItemView.Count; i++)
            {
                if (i < all.Count)
                {
                    baseProperty_PetGemAttributesItemView[i].SetData(all[i]);
                }
            }

            //进阶属性
            var advanceproperties = petGemInfo.AdvancesConfig.advanceproperties.GetPetPropertyData();
            List<PetGemAttributesData> aaa = new List<PetGemAttributesData>();
            foreach (var item in nextAdvanceproperties)
            {
                var temp=advanceproperties.FirstOrDefault(s => s.PropertyType == item.PropertyType);
                if (temp!=null)
                {
                    aaa.Add(new PetGemAttributesData() { OldpetProperty = temp, NewpetProperty = item });
                }
                else
                {
                    aaa.Add(new PetGemAttributesData() { OldpetProperty = null, NewpetProperty = item });
                }
            }
            PropertyParent_UIControlPool.UpdateList<PetGemAttributesData, PetGemAttributesItemView>(aaa);
        }
    }
}
