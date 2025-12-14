using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;

namespace ETHotfix
{
    public class MistPointGoldStoneItem : UIControllerBase, ILoopListItem<GoldStoneInfo>
    {

        [UIFieldInit("Item")]
        public SimpleRaycast Item_SimpleRaycast;
        [UIFieldInit("Item")]
        public ButtonEx Item_ButtonEx;
        [UIFieldInit("Select")]
        public CImage Select;
        [UIFieldInit("Num")]
        public UnityEngine.UI.Text Num_Text;
        [UIFieldInit("Num")]
        public UnityEngine.UI.Outline Num_Outline;
        [UIFieldInit("BoxImage")]
        public CImage BoxImage;


        public Action<MistPointGoldStoneItem> action;
        public GoldStoneInfo info;
        public void SetData(GoldStoneInfo data)
        {
            info = data;
            var conf = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.MistLootPackCarryConfig>()["id"][info.CarryId];
            if (conf != null)
            {
                var reward = new RewardView(data.lootItem.RewardType, data.lootItem.RewardId, data.lootItem.Amount);
                BoxImage.SetSprite(reward.Icon);
               // Num_Text.text = $"{data.CostNumber.ColorByCon(data.CostNumber < data.lootItem.Amount)}/{data.lootItem.Amount}";
                Num_Text.text = $"{data.lootItem.Amount.ColorByCon(data.lootItem.Amount>= data.CostNumber)}/{data.CostNumber}";

            }
        }

        protected override void OnAwake()
        {
            Item_ButtonEx.onClick.Add(() =>
            {
                action?.Invoke(this);
            });

        }
        public void SelectItem(int itemId)
        {
            var shouldSelect = info.CarryId == itemId;
            Select.gameObject.SetActive(shouldSelect);
            if (shouldSelect)
            {
                action?.Invoke(this);
            }
        }
    }
}
