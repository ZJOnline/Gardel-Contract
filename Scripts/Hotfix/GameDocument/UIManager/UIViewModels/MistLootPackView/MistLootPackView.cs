using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System.Linq;
using ETHotfix.GameManager.MistRule;

namespace ETHotfix
{
    [UIViewModel("MistLootPackView", EnumUIType.Window)]
    public partial class MistLootPackView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(() => { Hide(); });
        }

        protected override void OnShow()
        {
            List<MistLootPack.LootItem> list = new List<MistLootPack.LootItem>();
            List<MistLootPack.LootCarryInfo> listcarryInfo = new List<MistLootPack.LootCarryInfo>();
            var lootPack = GameDocument.Instance.MistBattleManager.GetCurrentMistLootPack();
            if (lootPack != null)
            {
                list = lootPack.GetAllItems().ToList();
                listcarryInfo = lootPack.GetCarryInfos().ToList();
            }
            addNullBag(list);
            ScrollView_LoopListView.UpdateList<MistLootPack.LootItem, MistLootPackViewItem>(this, list);
            //var item = listcarryInfo.FirstOrDefault(s => s.RewardId == (int)ItemIDEnum.GemStone && s.RewardType == (int)RewardTypeEnum.RteItem);
            //MistLootPackCarryController_MistLootPackCarryController.gameObject.SetActive(item != null);
            //if (item != null)
            //{
            //    MistLootPackCarryController_MistLootPackCarryController.PoolSetData(item);
            //}

            Grid_UIControlPool.gameObject.SetActive(GameDocument.Instance.MistBattleManager.CurrentMapRule != ETModel.Proto.EnumMistRuleKind.EmrkMaze);
            if (GameDocument.Instance.MistBattleManager.CurrentMapRule != ETModel.Proto.EnumMistRuleKind.EmrkMaze)
            {
                //var carryInfoList = listcarryInfo.Where(s => s.RewardId != (int)ItemIDEnum.GemStone).ToList();
                Grid_UIControlPool.UpdateList<MistLootPack.LootCarryInfo, MistLootPackCarryController>(listcarryInfo);
            }
            TipNode.gameObject.SetActive(GameDocument.Instance.MistBattleManager.CurrentMapRule == ETModel.Proto.EnumMistRuleKind.EmrkMaze);
            if (GameDocument.Instance.MistBattleManager.GetCurrentMistRule() is MazeRule mazeRule)
            {
                TipText.text = GameDocument.Instance.StrLib[mazeRule.LootPackTip];
            }
        }

        private void addNullBag(List<MistLootPack.LootItem> lootItems)
        {
            if (lootItems.Count < 21)
            {
                for (int i = lootItems.Count; i < 21; i++)
                    lootItems.Add(null);
            }
            else
            {
                if (lootItems.Count % 21 != 0)
                {
                    var count = lootItems.Count;
                    for (int i = 0; i < (8 - count % 8); i++)
                        lootItems.Add(null);
                }
            }
        }
    }
}
