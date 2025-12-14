using System.Collections;
using System.Collections.Generic;
using ETHotfix.GameManager;
using FightLogic_Hotfix.Scripts.Data.LogicData;
using UnityEngine;
using UnityEngine.UI;
namespace ETHotfix
{
    public class CouargeItemInfo
    {
        public FightLogic_Hotfix.Scripts.Data.LogicData.LogicPetData data;
        /// <summary>
        /// 剩余血量千分比
        /// </summary>
        public int blood;
    }
    public class CourageEnemyItem : UIControllerBase, ILoopListItem<CouargeItemInfo>
    {
        [UIFieldInit("CommPetItem")]
        public CommPetItem petItem;
        [UIFieldInit("Boss")]
        public Image image;
        [UIFieldInit("Blood")]
        public Slider blood;
        [UIFieldInit("Dead")]
        public GameObject dead;

        public void SetData(CouargeItemInfo logicPet)
        {
            if (logicPet != null)
            {
                image.gameObject.SetActive(logicPet.data.isBoss);
                var petCofnig = GameDocument.Instance.PetViewManager.FindPetCfgByBookId(logicPet.data.petCfgId); ;
                petItem.SetPetConfig(petCofnig, logicPet.data.petLevel, logicPet.data.petRarity, logicPet.data.petEvolutionLvl);
                blood.value = logicPet.blood / 1000f;
                dead.SetActive(logicPet.blood == 0);
            }

        }
    }

}