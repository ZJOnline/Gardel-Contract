using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using FightLogic_Hotfix.Scripts.Data.LogicData;

namespace ETHotfix
{
    public class ORRBossItem : UIControllerBase, IUIPool<OfferRewardMonster>
    {
        [UIFieldInit("PBPetItem")]
        public ETHotfix.CommPetItem PBPetItem;
        [UIFieldInit("ImageSelect")]
        public CImage ImageSelect;
        [UIFieldInit("BossItem")]
        public CImage BossItem_Image;
        [UIFieldInit("BossItem")]
        public ButtonEx BossItem_ButtonEx;

        public OfferRewardMonster data { get; private set; }

        protected override void OnAwake()
        {
            BossItem_ButtonEx.onClick.Add(() =>
            {
                ImageSelect.gameObject.SetActive(true);
                GameDocument.Instance.OfferRewardManager.action_ReleaseBossSelect?.Invoke(this);
            });
        }

        protected override void OnShow()
        {
            HideSelect();
        }

        public void PoolSetData(OfferRewardMonster _data)
        {
            data = _data;
            LogicPetData petdata = GameDocument.Instance.FightConfigManager.GetBossOrFirstEnemy(data.FightMakeId);
            PBPetItem.SetPet(petdata, true);
        }

        public void ShowSelect()
        {
            ImageSelect.gameObject.SetActive(true);
        }

        public void HideSelect()
        {
            ImageSelect.gameObject.SetActive(false);
        }
    }
}
