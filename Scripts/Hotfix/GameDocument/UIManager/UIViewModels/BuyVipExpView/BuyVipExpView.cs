using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GameClass;
using ETModel;
using Excel;

namespace ETHotfix
{
    [UIViewModel("BuyVipExpView", EnumUIType.Window)]
    public partial class BuyVipExpView : UIViewModelBase
    {
        protected override void OnAwake()
        {

            Close.onClick.Add(() => { Hide(); });
            Btn_Buy_ButtonEx.onClick.Add(() =>
            {
                if (ResUtil.TryUseResNotShowTip(GameDocument.Instance.GameConfig.buyvipexpcost))
                {
                    GameDocument.Instance.PlayerManager.BuyVipExp(() => { Init(); });
                }
            });
        }

        protected override void OnShow()
        {
            Init();
            ScrollView_LoopListView.UpdateList<BuyVipConfig, BuyVipExpViewItem>(this, GameDocument.Instance.PlayerManager.BuyVips);
        }

        private void Init()
        {

           var res= GameDocument.Instance.GameConfig.vipexpdailybuylimit.TargetColorByConCom(GameDocument.Instance.GameConfig.vipexpdailybuylimit - GameDocument.Instance.PlayerManager.BuyVipExpTimes);
            Btn_Buy_ButtonEx.interactable = GameDocument.Instance.GameConfig.vipexpdailybuylimit - GameDocument.Instance.PlayerManager.BuyVipExpTimes > 0;
            Count_LocalizationText.text = string.Format(GameDocument.Instance.StrLib[292], res);
            var item = new GameManager.RewardView(GameDocument.Instance.GameConfig.buyvipexpgetitem);
            CommItem.SetData(item);
            Name_Text.text = item.Name;
            var cost = new GameManager.RewardView(GameDocument.Instance.GameConfig.buyvipexpcost);
            consumeBar_ConsumeBar.SetRewardView(cost, true, true);
            Desc_LocalizationText.text = string.Format(GameDocument.Instance.StrLib[293], item.Num);
        }
    }
}