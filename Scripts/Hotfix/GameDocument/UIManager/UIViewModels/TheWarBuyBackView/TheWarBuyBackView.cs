using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;

namespace ETHotfix
{
    [UIViewModel("TheWarBuyBackView", EnumUIType.Window)]
    public partial class TheWarBuyBackView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
            OkBtn_ButtonEx.onClick.Add(OnClickPay);
        }

        protected override void OnShow()
        {
            var buyBackTimes = GameDocument.Instance.TheWarManager.Environment.SelfExtraInfo.BuyBackTimes;
            var cost = GameDocument.Instance.TheWarManager.GetBuyBackCost();
            consumeBar_ConsumeBar.SetRewardView(cost, true, true);
        }

        private async void OnClickPay()
        {
            var cost = GameDocument.Instance.TheWarManager.GetBuyBackCost();
            if (ResUtil.TryUseResNotShowTip((int)cost.Type, cost.Id, cost.Num))
            {
                var res = await GameDocument.Instance.TheWarManager.BuyBack();
                if (res)
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[4109]);
                    Hide();
                }
            }
        }
    }
}
