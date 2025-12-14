using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    [UIViewModel("TheWarBuyPowerView", EnumUIType.Window)]
    public partial class TheWarBuyPowerView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(() => Hide());

            OkBtn_ButtonEx.onClick.Add(async () =>
            {
                if (GameDocument.Instance.TheWarManager.Environment.SelfExtraInfo.Stamia >= GameDocument.Instance.TheWarManager.Environment.MapConfig.maxenergy)
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[8670]);
                    return;
                }

                var cost = GameDocument.Instance.TheWarManager.GetBuyStamiaCost();
                if (ResUtil.TryUseResNotShowTip((int)cost.Type, cost.Id, cost.Num))
                {
                    bool flag = await GameDocument.Instance.TheWarManager.BuyStamia();
                    if (flag)
                    {
                        TipsView.ShowTipsView(GameDocument.Instance.StrLib[898]);
                    }
                    Hide();
                }
            });
        }

        protected override void OnShow()
        {
            TheWarEnvironment environment = GameDocument.Instance.TheWarManager.Environment;
            var cost = GameDocument.Instance.TheWarManager.GetBuyStamiaCost();
            consumeBar_ConsumeBar.SetRewardView(cost, true, true);
            Tip.text = string.Format(GameDocument.Instance.StrLib[897], environment.SelfExtraInfo.StaminValue);
            Num_Text.text = environment.SelfExtraInfo.StaminValue.ToString();

            int remainBuyStamia = environment.SelfExtraInfo.BuyStamiaMaxTimes - environment.SelfExtraInfo.BuyStamiaTimes;

            Tip2.text = string.Format(GameDocument.Instance.StrLib[1295],
                $"{remainBuyStamia.ColorByCon(remainBuyStamia > 0)}/{environment.SelfExtraInfo.BuyStamiaMaxTimes}");
        }
    }
}
