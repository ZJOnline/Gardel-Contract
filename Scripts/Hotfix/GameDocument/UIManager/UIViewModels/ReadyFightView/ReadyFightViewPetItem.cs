using ETHotfix;
using ETHotfix.GameManager;
using ETHotfix.PetUtils;
using ETHotfix.Proto;
using FightLogic_Hotfix.Scripts.Data.LogicData;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
namespace ETHotfix
{
    public class ReadyFightViewPetItem : UIControllerBase, ILoopListItem<PetItemData>
    {
        [UIFieldInit("CommPetItem")]
        public CommPetItem petItem;
        [UIFieldInit("Boss")]
        public Image image;
        [UIFieldInit("Dead")]
        public Image Dead;
        [UIFieldInit("Blood")]
        public Slider Bloodslider;
        public void SetData(LogicPetData logicPet, int blood = -1)
        {
            if (logicPet != null)
            {
                image.gameObject.SetActive(logicPet.isBoss);
                var petCofnig = GameDocument.Instance.PetViewManager.FindPetCfgByBookId(logicPet.petCfgId); ;
                petItem.SetPetConfig(petCofnig, logicPet.petLevel, logicPet.petRarity, logicPet.petEvolutionLvl);
                Bloodslider.gameObject.SetActive(blood != -1);
                Dead.gameObject.SetActive(blood != -1);
                if (blood != -1)
                {
                    Bloodslider.value = blood / 1000f;
                    Dead.gameObject.SetActive(blood == 0);
                }
            }
        }

        public void SetData(PetItemData data)
        {
            if (data != null)
            {
                image.gameObject.SetActive(data.IsBoss);
                var petCofnig = GameDocument.Instance.PetViewManager.FindPetCfgByBookId(data.PetCfgId); ;
                petItem.SetPetConfig(petCofnig, data.PetLevel, data.PetRarity, data.PetEvolveLv);
                Bloodslider.value = data.PetCurrentHP / PropertyUtil.PROPERTY_RATE;
                Dead.gameObject.SetActive(data.PetCurrentHP == 0);
            }
        }
    }

    public class PetItemData
    {
        public readonly bool IsBoss;
        public readonly int PetCfgId;
        public readonly int PetLevel;
        public readonly int PetRarity;
        public readonly long Ability;
        public readonly int PetCurrentHP;
        public readonly long PetMaxHP;
        public readonly int PetEvolveLv;

        public PetItemData(BattlePetData protoData)
        {
            for (int i = 0; i < protoData.PropDict.Keys.Count; i++)
            {
                if (protoData.PropDict.Keys[i] == PetProperty.CurrentHealth)
                    PetCurrentHP = (int)protoData.PropDict.Values[i];
                if (protoData.PropDict.Keys[i] == PetProperty.Health)
                    PetMaxHP = protoData.PropDict.Values[i];
            }
            Ability = protoData.Ability;
            IsBoss = false;
            PetLevel = protoData.PetLevel;
            PetCfgId = protoData.PetCfgId;
            PetRarity = protoData.PetRarity;
            PetEvolveLv = protoData.EvolveLv;
        }

    }
}

