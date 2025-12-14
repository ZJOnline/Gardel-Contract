using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class FightControlEnemyItemInfo
    {
        public FightLogic_Hotfix.Scripts.Data.LogicData.LogicPetData data;
        /// <summary>
        /// Ê£ÓàÑªÁ¿Ç§·Ö±È
        /// </summary>
        public int blood;
        public BattleSubTypeEnum battleSubTypeEnum;
    }
    public class ReadyFightControlEnemyItem : UIControllerBase, ILoopListItem<FightControlEnemyItemInfo>
    {
        [UIFieldInit("CommPetItem")]
        public CommPetItem petItem;
        [UIFieldInit("Boss")]
        public Image image;
        [UIFieldInit("Blood")]
        public Slider blood;
        [UIFieldInit("Dead")]
        public GameObject dead;
        public void SetData(FightControlEnemyItemInfo logicPet)
        {
            if (logicPet != null)
            {
                image.gameObject.SetActive(logicPet.data.isBoss);
                var petCofnig = GameDocument.Instance.PetViewManager.FindPetCfgByBookId(logicPet.data.petCfgId); ;
                petItem.SetPetConfig(petCofnig, logicPet.data.petLevel, logicPet.data.petRarity, logicPet.data.petEvolutionLvl);
                blood.gameObject.SetActive(logicPet.battleSubTypeEnum == BattleSubTypeEnum.BsteBreaveChallenge);
                if (logicPet.battleSubTypeEnum == BattleSubTypeEnum.BsteBreaveChallenge)
                {
                    blood.value = logicPet.blood / 1000f;
                    dead.SetActive(logicPet.blood == 0);
                }
                else
                {
                    dead.SetActive(false);
                }
            }

        }
    }
}
