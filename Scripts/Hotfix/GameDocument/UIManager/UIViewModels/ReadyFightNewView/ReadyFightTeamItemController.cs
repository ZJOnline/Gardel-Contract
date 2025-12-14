using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class ReadyFightTeamItemController : UIControllerBase, IUIPool<ReadyFightPetInfo>
    {
        [UIFieldInit("PetItem")]
        public UnityEngine.GameObject PetItem;
        [UIFieldInit("Boss")]
        public UnityEngine.UI.Image Boss;
        [UIFieldInit("Dead")]
        public UnityEngine.UI.Image Dead;
        [UIFieldInit("Blood")]
        public UnityEngine.UI.Slider Blood;
        [UIFieldInit("TheWarStrength")]
        public UnityEngine.GameObject TheWarStrength;
        [UIFieldInit("TheWarStrengthText")]
        public UnityEngine.UI.Text TheWarStrengthText;
        [UIFieldInit("Help")]
        public UnityEngine.UI.Image Help;
        [UIFieldInit("ResonanceNode")]
        public UnityEngine.GameObject ResonanceNode;

        private CommPetItem commPetItem;

        public ReadyFightPetInfo petInfo;
        protected override void OnAwake()
        {
        }

        protected override void OnShow()
        {
        }

        public void PoolSetData(ReadyFightPetInfo data)
        {
            petInfo = data;
            Boss.gameObject.SetActive(false);
            if (petInfo != null)
            {
                if (commPetItem == null)
                {
                    commPetItem = CreateChildController<CommPetItem>(PrepareWarItem.AssetList.CommPetItem, PetItem.transform);
                }
                commPetItem.SetPet(data.PetDisplay);
                PetItem.gameObject.SetActive(true);
                Dead.gameObject.SetActive(data.BattleSubType == BattleSubTypeEnum.BsteBreaveChallenge && data.Blood <= 0 ||
                    data.BattleSubType == BattleSubTypeEnum.BsteNewForeignInvasion && data.Blood <= 0);
                Blood.gameObject.SetActive(data.Blood >= 0);
                Blood.value = data.Blood / PropertyUtil.PROPERTY_RATE;
                Help.gameObject.SetActive(data.IsHelp);
                if (TheWarStrength != null)
                {
                    TheWarStrength.SetActive(false);
                    //if (data.PetDisplay is TheWarUtils.TheWarPetDisplay info)
                    //{
                    //    //TheWarStrengthText.text = info.Stamina.ToString();
                    //}
                }
            }
            else
            {
                Dead.gameObject.SetActive(false);
                Blood.gameObject.SetActive(false);
                PetItem.gameObject.SetActive(false);
                Help.gameObject.SetActive(false);
                if (TheWarStrength != null)
                    TheWarStrength.SetActive(false);
            }
            ResonanceNode.gameObject.SetActive(false);
        }

        public void SetResonance(bool flag)
        {
            ResonanceNode.gameObject.SetActive(flag);
        }
    }
}
