using ETHotfix.GameManager;
using ETModel;
using GameClass;
using System;
using GPCommon;

namespace ETHotfix
{
    [UIViewModel("PointInstanceView", EnumUIType.Page)]
    public partial class PointInstanceView : UIViewModelBase
    {
        private GPCommon.Timer timer;
        public override CommonTools.BroadcastType broadcastType => base.broadcastType | CommonTools.BroadcastType.EMS_PointCopy;
        public PointInstancePlan DataContext { get; private set; }

        protected override async ETTask OnWillHide() { }
        protected override void OnWillShow() { }

        protected override void OnAwake()
        {
            BackBtn_ButtonEx.onClick.Add(OnClickBackBtn);
            CurrencyBar1.SetType(MoneyType.Diamond);
            RewardButton_ButtonEx.onClick.Add(OnClickRewardButton);
        }

        private void OnClickRewardButton()
        {
            GameDocument.Instance.UIManager.ShowUI<PointInstanceRewardView>();
        }

        protected override void OnClickMask() { }

        private void OnClickBackBtn() { Hide(); }

        protected override void OnShow()
        {
            GameDocument.Instance.PoinInstanceManager.OnPointValueChanged += PoinInstanceManager_OnPointValueChanged;
            UpdateUI();
        }

        private void UpdateUI()
        {
            DataContext = GameDocument.Instance.PoinInstanceManager.GetCurrentPlan();
            var costItemId = DataContext.CostTickedId;
            CurrencyBar.SetType(MoneyType.Item, null, costItemId);

            Title_LocalizationText.text = DataContext.PlanName;
            TipDes.text = DataContext.ExtraDescrib;
            ActivityDes_Text.text = DataContext.PlanDescrib;
            ScoreValue_Text.text = GameDocument.Instance.PoinInstanceManager.PointValue.ToString();
            var unlockTask = GameDocument.Instance.PoinInstanceManager.PeekUpUnlockTask();
            StageScroll_LoopListView.UpdateList<PointInstancePlan.StageInfo, PointInstanceView_StageItem>(
                this,
                DataContext.StageList,
                (item) =>
                {
                    if (unlockTask.Contains(item.DataContext.CfgId))
                        item.PlayUnlockAnimation();
                });

            UpdateRemainTime();
            timer.TryKill();
            timer = GPCommon.Timer.EndlessRepeat(1, UpdateRemainTime);

            if (DataContext.PetVisualID == 0)
            {
                PetImage.gameObject.SetActive(false);
            }
            else
            {
                PetImage.gameObject.SetActive(true);
                PetImage.ShowUIModel(DataContext.PetVisualID);
            }
        }

        private void UpdateRemainTime()
        {
            var remain = GameDocument.Instance.ActivityManager.PointInstanceActivity.GetStateRelativeTimeSpan();
            if (remain <= TimeSpan.Zero)
            {
                UpdateUI();
                return;
            }
            remainTime_Text.text =
                string.Format(GameDocument.Instance.StrLib[2483], remain.ToAutoDayOrHMS());
        }

        protected override void OnHide()
        {
            GameDocument.Instance.PoinInstanceManager.OnPointValueChanged -= PoinInstanceManager_OnPointValueChanged;
            timer.TryKill();
        }

        private void PoinInstanceManager_OnPointValueChanged()
        {
            ScoreValue_Text.text = GameDocument.Instance.PoinInstanceManager.PointValue.ToString();
        }
    }
}
