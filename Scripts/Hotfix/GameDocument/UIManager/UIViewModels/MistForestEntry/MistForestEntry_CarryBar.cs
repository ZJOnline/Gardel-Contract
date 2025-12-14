using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using GPCommon;
using System;
using System.Linq;

namespace ETHotfix
{
    public class MistForestEntry_CarryBar : UIControllerBase
    {
        [UIFieldInit("Grid")]
        public UIControlPool Grid;

        protected override void OnShow()
        {
            var manager = GameDocument.Instance.MistBattleManager;
            var lootPack=manager.RuleLoader.CommonRule.LootPack;            
            if (lootPack != null)
            {
                var listcarryInfo = lootPack.GetCarryInfos();
                var carryInfoList = listcarryInfo.OrderByDescending(c => c.RewardType == (int)RewardTypeEnum.RteItem && c.RewardId == (int)ItemIDEnum.GemStone).ToList();
                Grid.UpdateList<MistLootPack.LootCarryInfo, MistLootPackCarryController>(carryInfoList);
            }
        }
    }
}
