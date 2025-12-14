using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    [UIViewModel("PetGemTip", EnumUIType.Window)]
    public partial class PetGemTip : UIViewModelBase
    {
        public override bool Topmonst => true;
        protected override void OnAwake()
        {
        }

        protected override void OnClickMask()
        {
            Hide();
        }
        public void SetData(RewardView reward)
        {
            var petGemInfo = new PetGemInfo(new Gem() { Id="1",GemConfigId = reward.Id });
            SetData(petGemInfo);
        }
        public void SetData(PetGemInfo petGemInfo)
        {
            CurPetGemItem.SetData(petGemInfo);
            CurName.text = petGemInfo.Name.SetNameByQuality(petGemInfo.petGemConfig.rarity_hight);
            lv.text = $"{petGemInfo.petGemConfig.lv}/{petGemInfo.petGemConfig.maxlv}";
            var allbaseproperties = petGemInfo.petGemConfig.baseproperties.GetPetPropertyData();
            for (int i = 0; i < propertyNameNumber_PetGemPropertyNameNumber.Count; i++)
            {
                propertyNameNumber_PetGemPropertyNameNumber[i].gameObject.SetActive(i < allbaseproperties.Count&& allbaseproperties[i].Number>0);
                if (i < allbaseproperties.Count)
                {
                    propertyNameNumber_PetGemPropertyNameNumber[i].SetData(allbaseproperties[i]);
                }
            }
            var advanceproperties = petGemInfo.AdvancesConfig.advanceproperties.GetPetPropertyData();
            PropertyParent_UIControlPool.UpdateList<PetPropertyData, PetGemPropertyNameNumber>(advanceproperties);
        }
    }
}
