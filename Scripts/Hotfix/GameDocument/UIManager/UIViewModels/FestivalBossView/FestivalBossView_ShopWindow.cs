using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using GameClass;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public class FestivalBossView_ShopWindow : UIControllerBase
    {
        [UIFieldInit("shopCenterScroll")]
        public SuperScrollView.LoopListView shopCenterScroll_LoopListView;
        [UIFieldInit("shopCenterScroll")]
        public UnityEngine.UI.ScrollRect shopCenterScroll_ScrollRect;
        [UIFieldInit("shopCenterScroll")]
        public SimpleRaycast shopCenterScroll_SimpleRaycast;
        [UIFieldInit("CurrencyBar")]
        public ETHotfix.CurrecyBar CurrencyBar;

        FestivalBossManager manager;

        protected override void OnAwake()
        {
            manager = GameDocument.Instance.FestivalBossManager;
        }

        protected override void OnShow()
        {
            shopCenterScroll_LoopListView.UpdateList<ActivityBuyItem, SimpleBuyItemActivityItem>(this, manager.Activity.BuyItemList, (s) => s.recvAction = OnBuyItem);
            CurrencyBar.SetType((MoneyType)manager.Info.ShopCurrency.RewardType, null, manager.Info.ShopCurrency.Id);
        }
        private void OnBuyItem(IActivityBuyItem obj)
        {
            buyShopingItem.InvokeActivity(obj, async (s) =>
            {
                var response = await obj.ClaimBuyAsync(s);
                if (response.RetCode_ == RetCodeEnum.RceSuccess)
                {

                }
                else
                {
                    TipsView.ShowTipsView(response.RetCode_);
                }

            });
        }
    }
}
