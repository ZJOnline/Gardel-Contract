using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;

namespace ETHotfix
{
    public class PetGemItem : UIControllerBase
    {
        [UIFieldInit("button")]
        public Button Icon_Button;
        [UIFieldInit("equipIng")]
        public GameObject equipIng;
        [UIFieldInit("CommItem")]
        public CommItem CommItem;
        [UIFieldInit("PetLevelStar")]
        public UnityEngine.UI.HorizontalLayoutGroup PetLevelStar_HorizontalLayoutGroup;
        [UIFieldInit("PetHeadItem")]
        public ETHotfix.PetHeadItem PetHeadItem;


        [UISerializable]
        public bool IsShowEquiTag;
        public PetGemInfo itemData;
       
        public System.Action<PetGemInfo> clickAction;
        protected override void OnAwake()
        {
            Icon_Button.onClick.Add(() =>
            {
                if (itemData != null)
                    clickAction?.Invoke(itemData);
            });
        }

        public void SetData(PetGemInfo gemInfo,bool isTemp=false)
        {
            itemData = gemInfo;
            if (gemInfo.petGemConfig != null)
            {
                RewardView rewardView = new RewardView(Proto.RewardTypeEnum.RteGem, gemInfo.petGemConfig.id, 1, new PetGemInfoExtraParameter() { isTemp = isTemp, isShowStart = true });
                CommItem.SetInfo(rewardView);
                //rewardView.Id = gemInfo.petGemConfig.id;
                //rewardView.Icon = string.IsNullOrEmpty(gemInfo.gem.Id)?UISpriteLoader.Common._baoshi_di_tongyong :gemInfo.Icon;
                //rewardView.OverrideName(gemInfo.Name);
                //rewardView.Quality = gemInfo.petGemConfig.rarity;
                //rewardView.Desc = gemInfo.Desc;
            }
            equipIng.SetActive((!string.IsNullOrEmpty(gemInfo.gem.GemPet)) && IsShowEquiTag);

            if (IsShowEquiTag)
            {
                if (!string.IsNullOrEmpty(gemInfo.gem.GemPet))
                {
                    {
                        PetHeadItem.SetPet(gemInfo.gem.GemPet);
                    }
                }
            }

        }
    }
}
