using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using ETHotfix.UI;

namespace ETHotfix
{
    public class MistLootPackViewItem : UIControllerBase, ILoopListItem<MistLootPack.LootItem>
    {
        [UIFieldInit("Itembg")]
        public SimpleRaycast Itembg;
        [UIFieldInit("CommItem")]
        public ETHotfix.CommItem CommItem_CommItem;
        [UIFieldInit("CommItem")]
        public SimpleUIBehaviour CommItem_SimpleUIBehaviour;

        public MistLootPack.LootItem lootItem;
        protected override void OnAwake()
        {
        }
        public void SetData(MistLootPack.LootItem data)
        {
            lootItem = data;
            if (data != null)
            {
                CommItem_CommItem.gameObject.SetActive(true);
                CommItem_CommItem.SetData(new RewardView(data.RewardType, data.RewardId, data.Amount));
            }
            else
            {
                CommItem_CommItem.gameObject.SetActive(false);
            }
        }

    }
}
