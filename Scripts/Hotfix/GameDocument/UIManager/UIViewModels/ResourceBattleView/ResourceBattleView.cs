using ETHotfix.GameManager;
using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using Excel;

namespace ETHotfix
{
    [UIViewModel("ResourceBattleView", EnumUIType.Page)]
    public partial class ResourceBattleView : UIViewModelBase
    {
        public override CommonTools.BroadcastType broadcastType => base.broadcastType | CommonTools.BroadcastType.EMS_ResourceCopy;
        List<ResourceBattleItem> resourceBattleItems;
        protected override void OnAwake()
        {
            resourceBattleItems = new List<ResourceBattleItem>();
            goldCurrencyBar.SetType(MoneyType.Gold);
            diamondCurrencyBar.SetType(MoneyType.Diamond);
            back_ButtonEx.onClick.Add(() => { Hide(); });
            foreach (var item in GameDocument.Instance.ResourceBattleManager.CustomResourceCopyDic.Keys)
            {
                var battleItem = CreateChildController<ResourceBattleItem>(ResourceBattleItem.AssetList.ResourceBattleItem, Layout.transform);
                battleItem.SetData(item);
                resourceBattleItems.Add(battleItem);
            }
        }

        protected override void OnShow()
        {
            ResourceBattleManager_OnResourceBattleUpdate();
            GameDocument.Instance.ResourceBattleManager.OnResourceBattleUpdate += ResourceBattleManager_OnResourceBattleUpdate;
        }
        private void ResourceBattleManager_OnResourceBattleUpdate()
        {
            foreach (var item in resourceBattleItems)
            {
                item.UpdataShow();
            }
        }
        protected override void OnHide()
        {
            GameDocument.Instance.ResourceBattleManager.OnResourceBattleUpdate -= ResourceBattleManager_OnResourceBattleUpdate;
        }
    }


}
