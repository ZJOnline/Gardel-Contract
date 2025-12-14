using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;

namespace ETHotfix
{
    [UIViewModel("AncientTempleView", EnumUIType.Page)]
    public partial class AncientTempleView : UIViewModelBase
    {
        private AncientTempleManager manager;
        public bool IsUseItem;

        protected override void OnAwake()
        {
            manager = GameDocument.Instance.AncientTempleManager;
            BackBtn_ButtonEx.onClick.Add(() => { Hide(); });
            CurrencyBar1.SetType(MoneyType.Coupon);
            CurrencyBar2.SetType(MoneyType.Item, null, (int)ItemIDEnum.AdvancedCallReel);//暂时显示这个召唤券
            drawBtnOne_ButtonEx.onClick.Add(() => { DrawCard(AncientTempleManager.DrawCount.One); });
            drawBtnTen_ButtonEx.onClick.Add(() => { DrawCard(AncientTempleManager.DrawCount.Ten); });
        }

        protected override void OnShow()
        {
            manager.RefreshViewHandle += RefreshView;
            manager.DrawCardHandle += OnDrawCard;

            manager.RequestRollCardPanel();
        }

        protected override void OnHide()
        {
            manager.RefreshViewHandle -= RefreshView;
            manager.DrawCardHandle -= OnDrawCard;

        }


        private void RefreshView()
        {
            CardPoolScrollView_LoopListView.UpdateList<RollCard, AncientTempleCardPoolItem>(this, manager.listCardPoolInfo);
            long nextTimeStamp = manager.NextRefreshTime == default(long) ? CommonTools.WeeklyRefreshTime.DateTimeToTimestamp() : manager.NextRefreshTime;//后面会改
            countDownPlayer_CountDownPlayerCtrl.SetEndTime(nextTimeStamp, (timeCount) =>
             {
                 string showString = String.Empty;
                 if (timeCount >= 0)
                 {
                     showString = TimeSpan.FromMilliseconds(timeCount).ToAutoDHMS();
                 }
                 return showString;
             });
        }

        /// <summary>
        /// 抽卡
        /// </summary>
        /// <param name="count"></param>
        private void DrawCard(AncientTempleManager.DrawCount count)
        {
            manager.isOnlyUseReplaceRes = useItemToggle_CommToggle.IsOn ? false : true;
            manager.RequestDrawCard(count);
        }

        private void OnDrawCard(List<Reward> rewards)
        {
            foreach (var reward in rewards)
            {
                Debug.Log("recieve pet :" + reward.Id);
            }
            if (!GameDocument.Instance.UIManager.IsUIViewShowing<BigDrawCardPanel>())
            {
                GameDocument.Instance.UIManager.ShowUI<BigDrawCardPanel>().PlayAnimation(rewards, DrawCardType.AncientTemple, false);
            }
        }
    }
}
