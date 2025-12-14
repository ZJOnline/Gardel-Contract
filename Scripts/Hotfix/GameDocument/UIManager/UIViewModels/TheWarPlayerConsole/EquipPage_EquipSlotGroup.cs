using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using FightLogic_Hotfix.Scripts.Skill;
using System.Collections.Generic;

namespace ETHotfix
{
    public class EquipPage_EquipSlotGroup : UIControllerBase
    {
        [UIFieldInit("classIcon")]
        public Image ClassIcon;
        [UIFieldInit("SlotList")]
        public List<EquipPage_EquipSlotItem> SlotList;

        public List<TheWarItem.BuffDescribtor> UpdateUI(PetClass petClassType)
        {
            switch (petClassType)
            {
                case PetClass.Shooter: ClassIcon.SetSprite(UISpriteLoader.TheWarPlayerConsole._yz_zhuangbei_yuancheng); break;
                case PetClass.Support: ClassIcon.SetSprite(UISpriteLoader.TheWarPlayerConsole._yz_zhuangbei_fuzhu); break;
                case PetClass.Tank: ClassIcon.SetSprite(UISpriteLoader.TheWarPlayerConsole._yz_zhuangbei_tanke); break;
                case PetClass.Warrior: ClassIcon.SetSprite(UISpriteLoader.TheWarPlayerConsole._yz_zhuangbei_zhanshi); break;
            }

            var equipSlot = GameDocument.Instance.TheWarManager.Environment.PlayerItemPool.GetTechDataByProType(petClassType);
            List<TheWarItem.BuffDescribtor> baseBuffs = equipSlot.GetBaseBuff();
            List<List<TheWarItem.BuffDescribtor>> temp = new List<List<TheWarItem.BuffDescribtor>>();
            temp.Add(baseBuffs);
            foreach (var slotItem in SlotList)
            {
                var buffs = slotItem.UpdateUI(petClassType);
                if (buffs != null) { temp.Add(buffs); }
            }

            return TheWarItem.BuffDescribtor.MergeBuff(temp.ToArray());
        }
    }
}
