using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using GPCommon;

namespace ETHotfix
{
    [UIViewModel("PointInstanceEnterView", EnumUIType.Window)]
    public partial class PointInstanceEnterView : UIViewModelBase
    {
        private GPCommon.Timer timer;
        public PointInstancePlan DataContext { get; private set; }
        protected override void OnAwake()
        {
            BtnEnter_ButtonEx.onClick.Add(()=> 
            {
                if (DataContext.PlanState == Activity.EnumActivityState.Activiting)
                {
                    GameDocument.Instance.UIManager.ShowUI<PointInstanceView>();
                }
             
            });
        }

        protected override void OnShow()
        {
            GameDocument.Instance.PoinInstanceManager.ShowEnter();
            DataContext = GameDocument.Instance.PoinInstanceManager.GetCurrentPlan();
            var costItemId = DataContext.CostTickedId;

            smallTitle.text = DataContext.PlanName;
            TipDes.text = DataContext.ExtraDescrib;

            if (DataContext.PetVisualID == 0)
            {
                PetImage.gameObject.SetActive(false);
            }
            else
            {
                PetImage.gameObject.SetActive(true);
                PetImage.ShowUIModel(DataContext.PetVisualID);
            }

            Content_UIControlPool.UpdateList<RewardView,CommItem>(DataContext.ShowRewardList);

            UpdateRemainTime();
            timer.TryKill();
            timer = GPCommon.Timer.EndlessRepeat(1, UpdateRemainTime);
        }


        private void UpdateRemainTime()
        {
            var remain = GameDocument.Instance.ActivityManager.PointInstanceActivity.GetStateRelativeTimeSpan();
            if (remain <= TimeSpan.Zero)
            {
                timer.TryKill();
                return;
            }
            RemainLabel.text =
                string.Format(GameDocument.Instance.StrLib[2483], remain.ToAutoDayOrHMS());
        }
    }
}
