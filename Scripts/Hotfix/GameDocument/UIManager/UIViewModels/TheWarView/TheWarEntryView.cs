using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using GPCommon;
using System;

namespace ETHotfix
{
    [UIViewModel("TheWarEntryView", EnumUIType.Page)]
    public partial class TheWarEntryView : UIViewModelBase
    {
        private GPCommon.Timer timer;
        protected override void OnAwake()
        {
            BackBtn_ButtonEx.onClick.Add(() =>
            {
                Hide();
            });

            BtnEnter_ButtonEx.onClick.Add(() =>
            {
                if (GameDocument.Instance.TheWarManager.CurrentPlan.State != TheWarPlan.PlanStateEnum.Activity)
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[8611]);
                }
                else
                {
                    GameDocument.Instance.TheWarManager.RequestEnter();
                    TheWarView.NeedAutoCollection = true;
                }
            });

            Btn_Rank_ButtonEx.onClick.Add(OnClickRank);
            Btn_Shop_ButtonEx.onClick.Add(() => { ShopView.ShowShopByID(ShopTypeEnum.SteTheWar); });

        }

        private void OnClickRank()
        {
            UniversalRankView.Invoke(EnumRankingType.ErtTheWarKillMonster);
            //GameDocument.Instance.UIManager.ShowUI<TheWarRankView>();
        }

        protected override void OnShow()
        {
            var plan = GameDocument.Instance.TheWarManager.CurrentPlan;
            //RemainTimeCounter_RemainTimeCounter.StartCount(plan.EndTime);
            if (plan.MapConfig != null)
            {
                TitleText.text = GameDocument.Instance.StrLib[plan.MapConfig.name];
                queryBtn_IntroImageParam.ImageNams = plan.MapConfig.ruleimage;
                var rewards = CommonTools.GetRewardView(plan.MapConfig.showreward);
                grid_UIControlPool.UpdateList<RewardView, CommItem>(rewards);
                Title_LocalizationImage.SetSprite(plan.MapConfig.titleimage);
                bg_Image.SetSprite(plan.MapConfig.backimage);
            }
            timer.TryKill();
            TimeUpdata();
            timer = GPCommon.Timer.EndlessRepeat(1f, TimeUpdata);
        }

        private void TimeUpdata()
        {
            var plan = GameDocument.Instance.TheWarManager.CurrentPlan;
            switch (plan.State)
            {
                case TheWarPlan.PlanStateEnum.Over:
                    RemainTimeCounter_Text.text = plan.StarTime.ToAutoDayOrHMS();  //plan.MapConfig.name ÏÂ¸öÈü¼¾
                    TimeTips_LocalizationText.text = GameDocument.Instance.StrLib[8423];
                    break;
                case TheWarPlan.PlanStateEnum.Activity:
                    TimeTips_LocalizationText.text = GameDocument.Instance.StrLib[1111];
                    RemainTimeCounter_Text.text = plan.EndTime.ToAutoDayOrHMS();
                    break;
                case TheWarPlan.PlanStateEnum.NotAllowJoin:
                    RemainTimeCounter_Text.text = string.Empty;
                    TimeTips_LocalizationText.text = GameDocument.Instance.StrLib[8424];
                    break;
            }

        }

        protected override void OnHide()
        {
            timer.TryKill();
        }
    }
}
