using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using GPCommon;
using System.Collections.Generic;
using FightLogic_Hotfix.Scripts.Data.LogicData;

namespace ETHotfix
{
    public class FootHoldInspector_FormPetItem : UIControllerBase
    {
        [UIFieldInit("CommPetItem")]
        public CommPetItem PetItem;
        [UIFieldInit("Blood")]
        public Slider Blood;

        public void SetPet(LogicPetData enemy, LogicCell_FootHold hostCell)
        {
            PetItem.SetPet(enemy);
            if (hostCell.GetFormPetHp(enemy.petIndex, out int hpPer))
            {
                Blood.gameObject.SetActiveEx(true);
                Blood.maxValue = 1;
                Blood.value = hpPer / 1000f;
            }
            else
                Blood.gameObject.SetActiveEx(false);
        }

        public void SetPet(BattlePetData petData, LogicCell_FootHold hostCell)
        {
            PetItem.SetPet(petData);
            if (hostCell.GetFormPetHp(petData.PetId, out int hpPer))
            {
                Blood.gameObject.SetActiveEx(true);
                Blood.maxValue = 1;
                Blood.value = hpPer / 1000f;
            }
            else
                Blood.gameObject.SetActiveEx(false);
        }
    }
}
