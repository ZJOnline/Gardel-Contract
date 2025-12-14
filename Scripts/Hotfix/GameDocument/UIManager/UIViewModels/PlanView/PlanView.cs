using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;

namespace ETHotfix
{
    [UIViewModel("PlanView", EnumUIType.Window)]
    public partial class PlanView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(() => { Hide(); });

            PlanToggle_Toggle.onValueChanged.Add((isOn)=> { onValueChanged(PlanToggle_Toggle); });
            DayPlanToggle_Toggle.onValueChanged.Add((isOn) => { onValueChanged(DayPlanToggle_Toggle); });

        }
        void  onValueChanged(Toggle toggle)
        {
            PlanScrollView_LoopListView.gameObject.SetActive(toggle == DayPlanToggle_Toggle);
            PlanPlanScrollView_LoopListView.gameObject.SetActive(toggle == PlanToggle_Toggle);
            if (PlanToggle_Toggle== toggle)
            {
                List<NoticeInfo> noticeInfos = GameDocument.Instance.NoticeManager.activityNotice;
                PlanPlanScrollView_LoopListView.UpdateList<NoticeInfo, PlanViewPlanItem>(this, noticeInfos);
            }
            else
            {
                PlanScrollView_LoopListView.UpdateList<PlanInfo, PlanViewItem>(this, GameDocument.Instance.PlanManager.GetInfos());
            }

        }
        private void OnUpdateExchange()
        {
            PlanScrollView_LoopListView.UpdateList<PlanInfo, PlanViewItem>(this, GameDocument.Instance.PlanManager.GetInfos());
        }

        protected override void OnShow()
        {
            GameDocument.Instance.PlayerManager.OnUpdateDailyData += OnUpdateExchange;
            GameDocument.Instance.ExchangeGoldManager.UpdateExchange += OnUpdateExchange;
            GameDocument.Instance.ResourceBattleManager.OnResourceBattleUpdate += OnUpdateExchange;
            DayPlanToggle_Toggle.isOn = true;
            onValueChanged(DayPlanToggle_Toggle);

        }

        protected override void OnHide()
        {
            GameDocument.Instance.PlayerManager.OnUpdateDailyData -= OnUpdateExchange;
            GameDocument.Instance.ExchangeGoldManager.UpdateExchange -= OnUpdateExchange;
            GameDocument.Instance.ResourceBattleManager.OnResourceBattleUpdate -= OnUpdateExchange;
        }

    }
}
