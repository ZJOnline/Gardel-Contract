using UnityEngine;
using ETModel;
using GameClass;
using ETHotfix.GameManager;
using System.Collections.Generic;
using System;

namespace ETHotfix
{
    /// <summary>
    /// 宠物商城
    /// </summary>
    [UIViewModel("LuckRichManDiscountStore", EnumUIType.Window)]
    public partial class LuckRichManDiscountStore : UIViewModelBase
    {
        LuckRichManManager mgr;
        List<ActivityBuyItem> items;

        bool isCanBuy;
        protected override void OnAwake()
        {
            mgr = GameDocument.Instance.LuckRichManManager;

            Btn_Close.onClick.Add(Hide);
        }

        protected override void OnShow()
        {
            //RefreshItems();
            //mgr.GetActivity().OnUpdateBuyActivityGoods += OnUpdateBuyActivityGoods;
        }
        protected override void OnHide()
        {
            //mgr.GetActivity().OnUpdateBuyActivityGoods -= OnUpdateBuyActivityGoods;
        }

        private void OnUpdateBuyActivityGoods()
        {
            //RefreshItems();
        }

        public void SetData(int curPoint)
        {
            mgr.GetActivity().SetBuyItems(curPoint);
            //items = mgr.GetDiscountStoreByPoint(curPoint);
            //isCanBuy = curPoint == mgr.RichManInfo.CurPoint;
            RefreshItems();
        }
        private void RefreshItems()
        {
            LoopListView_LoopListView.UpdateList<ActivityBuyItem, LuckRichManDiscountStore_Item>(this, mgr.GetActivity().GetBuyItems(), (it) =>
            {
                it.recvAction = OnBuyItem;
                it.UpdateDataAction = OnItemUpdateAction;
            });
        }

        private void OnItemUpdateAction()
        {
            RefreshItems();
        }
        private async void OnBuyItem(ActivityBuyItem obj, int count)
        {
            //mgr.GetActivity().ReqBuyActivityGoods(obj.Id, count);
            var response = await obj.ClaimBuyAsync(count);
            if (response.RetCode_ != Proto.RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.RetCode_,response.Params);
                return;
            }
        }
    }
}