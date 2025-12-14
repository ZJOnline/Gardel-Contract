using ETHotfix.GameManager;
using ETHotfix.UI;
using ETModel;
using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ETHotfix
{
    [UIViewModel("MinecraftTipView", EnumUIType.Window)]
    public partial class MinecraftTipView : UIViewModelBase
    {
        public override bool Topmonst => true;

        public List<CommonTipItem> commonTipItems = new List<CommonTipItem>();
        protected override void OnAwake()
        {
            Mask.Visible = false;
        }
        public override string BasedPage { get => string.Empty; set => base.BasedPage = value; }

        protected override void OnWillShow() { }
        protected override async ETTask OnWillHide() { }

        public static void PopUI(MineAttackTip tipInfo)
        {
            GameDocument.Instance.UIManager.ShowUI<MinecraftTipView>().ShowTip(tipInfo);
        }

        public static void PopUI(CommonTipInfo tipInfo)
        {
            GameDocument.Instance.UIManager.ShowUI<MinecraftTipView>().ShowTip(tipInfo);
        }
        public void ShowTip(MineAttackTip tipInfo)
        {
            DisposeItems();
            var tipItem = CreateChildController<MineTipItem>(UIControllerBase.AssetList.MineTipItem, TipGrid.transform);
            tipItem.Setup(tipInfo);
        }

        public void ShowTip(CommonTipInfo tipInfo)
        {
            DisposeItems();
            var tipItem = CreateChildController<CommonTipItem>(UIControllerBase.AssetList.CommonTipItem, TipGrid.transform);
            tipItem.Setup(tipInfo);
            commonTipItems.Add(tipItem);
        }

        private void DisposeItems()
        {
            foreach (var item in commonTipItems)
            {
                if (item != null && item.dataContext.IsHanded ||
                    item != null && (item.dataContext.EndTime - CommonTools.ServerTime).TotalSeconds <= 0)
                {
                    item.Dispose();
                }
            }
        }

        protected override void OnHide()
        {

        }
    }
}
