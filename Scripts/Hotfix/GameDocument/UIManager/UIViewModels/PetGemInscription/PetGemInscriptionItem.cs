using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class PetGemInscriptionItem : UIControllerBase
    {
        [UIFieldInit("equipIng")]
        public CImage equipIng;
        [UIFieldInit("button")]
        public ButtonEx button_ButtonEx;
        [UIFieldInit("button")]
        public SimpleRaycast button_SimpleRaycast;
        [UIFieldInit("CommItem")]
        public ETHotfix.CommItem CommItem;

        [UISerializable]
        public bool IsShowEquiTag;
        public InscriptionInfo itemData;

        public System.Action<InscriptionInfo> clickAction;
        protected override void OnAwake()
        {
            button_ButtonEx.onClick.Add(() =>
            {
                if (itemData != null)
                    clickAction?.Invoke(itemData);
            });
        }

        public void SetData(InscriptionInfo insInfo, bool isTemp = false)
        {
            itemData = insInfo;
            if (insInfo.Cfg != null)
            {
                RewardView rewardView = new RewardView(Proto.RewardTypeEnum.RteInscription, insInfo.CfgId, insInfo.Number);
                CommItem.SetInfo(rewardView);
            }
            equipIng.gameObject.SetActive((!string.IsNullOrEmpty(insInfo.Guid)) && IsShowEquiTag);
        }
    }
}
