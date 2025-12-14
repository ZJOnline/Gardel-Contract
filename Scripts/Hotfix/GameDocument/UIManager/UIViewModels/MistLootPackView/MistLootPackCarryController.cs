using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class MistLootPackCarryController : UIControllerBase, IUIPool<MistLootPack.LootCarryInfo>
    {
        [UIFieldInit("CommItem")]
        public ETHotfix.CommItem CommItem_CommItem;
        [UIFieldInit("CommItem")]
        public SimpleUIBehaviour CommItem_SimpleUIBehaviour;
        [UIFieldInit("progressSlider2")]
        public UnityEngine.UI.Slider progressSlider2;
        [UIFieldInit("times")]
        public UnityEngine.UI.Text times;
        [UIFieldInit("Icon")]
        public UnityEngine.UI.Image Icon;
        [UIFieldInit("Icon")]
        public FloatTipInvoker Icon_FloatTipInvoker;


        public void PoolSetData(MistLootPack.LootCarryInfo data)
        {
            times.text = $"{data.CarriedAmount.ColorByCon(data.CarriedAmount < data.CarryLimit)}/{data.CarryLimit}";
            var item = new RewardView(data.RewardType, data.RewardId, 0);
            if (CommItem_CommItem != null)
            {
                CommItem_CommItem.SetData(item);
            }
            if (progressSlider2 != null)
            {
                progressSlider2.value = data.CarriedAmount * 1.0f / data.CarryLimit;
            }
            if (Icon != null)
            {
                Icon.SetSprite(item.Icon);
                Icon_FloatTipInvoker.TitleStrID = item.TipTitleId;
                Icon_FloatTipInvoker.ContentStrID = item.TipId;
            }
        }
        protected override void OnShow()
        {
        }
    }
}
