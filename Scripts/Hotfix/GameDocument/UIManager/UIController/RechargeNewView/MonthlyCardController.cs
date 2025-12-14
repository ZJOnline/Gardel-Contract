using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class MonthlyCardController : UIControllerBase
    {
        [UIFieldInit("CardItem1")]
        public ETHotfix.MonthlyCardItem CardItem1;
        [UIFieldInit("CardItem2")]
        public ETHotfix.MonthlyCardItem CardItem2;

        protected override void OnShow()
        {
            EventManager.Regist(HotfixEventId.OnPurchaseCompleteAction, MonthlyCardManager_InitMonthCardAction);
            GameDocument.Instance.MonthlyCardManager.InitMonthCardAction += MonthlyCardManager_InitMonthCardAction;
            GameDocument.Instance.MonthlyCardManager.RequestClaimMonthCard();
        }
        protected override void OnHide()
        {
            EventManager.UnRegist(HotfixEventId.OnPurchaseCompleteAction, MonthlyCardManager_InitMonthCardAction);
            GameDocument.Instance.MonthlyCardManager.InitMonthCardAction -= MonthlyCardManager_InitMonthCardAction;
        }

        private void MonthlyCardManager_InitMonthCardAction()
        {
            CardItem1.SetData(GameDocument.Instance.MonthlyCardManager.MonthCardList[0]);
            CardItem2.SetData(GameDocument.Instance.MonthlyCardManager.MonthCardList[1]);
        }
    }
}
