using System;
using ETHotfix.GameManager;
using Excel;
using GPCommon;
using UnityEngine;

namespace ETHotfix
{
    public class ContestArenaViewEventIcon : UIControllerBase
    {
        [UIFieldInit("Image")]
        public CImage Image;
        [UIFieldInit("TimeText")]
        public UnityEngine.UI.Text TimeText;
        [UIFieldInit("EventIcon")]
        public CImage EventIcon_Image;
        [UIFieldInit("EventIcon")]
        public ButtonEx EventIcon_ButtonEx;
        [UIFieldInit("RewardNode")]
        public GameObject RewardTipNode;

        private ContestArenaEventType eventType;
        private DateTime tenEndDateTime;
        private Timer tenEndTimer;
        private ContestArenaManager mgr;
        protected override void OnAwake()
        {
            EventIcon_ButtonEx.onClick.AddListener(OnClickIcon);

            mgr = GameDocument.Instance.ContestArenaManager;
        }

        protected override void OnShow()
        {
            mgr.OnCrossArenaActivityTime += OnCrossArenaActivityTime;
        }

        protected override void OnHide()
        {
            mgr.OnCrossArenaActivityTime -= OnCrossArenaActivityTime;
            tenEndTimer?.TryKill();
            tenEndTimer = null;
        }

        private void OnCrossArenaActivityTime()
        {
            RefreshUI();
        }
        private async void OnClickIcon()
        {
            await mgr.ReqCrossArenaWinPanel();
            GameDocument.Instance.UIManager.ShowUI<ContestArenaTenWinningRewardView>();
        }

        public void SetData(ContestArenaEventType eventType)
        {
            this.eventType = eventType;

            RefreshUI();
        }

        public async void RefreshUI()
        {
            if (eventType == ContestArenaEventType.TenWinning)
            {
                tenEndDateTime = CommonTools.BaseTime.AddMilliseconds(mgr.CrossArenaInfo.TenCloseTime > 0
                    ? mgr.CrossArenaInfo.TenCloseTime
                    : mgr.CrossArenaInfo.TenOpenTime);
                
                CheckTenWinningEventTimer();

                //设置奖励图片
                int itemId = GameDocument.Instance.ExcelLoader.GetExcelData<GameConfig>()["id"][1].contestarenaeventshowreward[0];
                string iconStr = GameDocument.Instance.ExcelLoader.GetExcelData<Item>()["id"][itemId].icon;
                Image.SetSprite(iconStr);

                //显示奖励提示
                await mgr.ReqCrossArenaWinPanel();//先更新信息
                RewardTipNode.SetActiveEx(!mgr.IsTenWinningGotReward() && mgr.CrossArenaInfo.DayWinNum > 0);
            }
        }
        
        private void CheckTenWinningEventTimer()
        {
            var timeSpan = tenEndDateTime - CommonTools.ServerTime;
            if (timeSpan < TimeSpan.Zero)
            {
                TimeText.text = string.Empty;
                tenEndTimer?.TryKill();
                tenEndTimer = null;
                mgr.ReqCrossArenaActivityTime();
                return;
            }
            if (TimeText != null)
            {
                if (mgr.CrossArenaInfo.TenCloseTime > 0)
                {
                    //TimeText.text = GameDocument.Instance.StrLib[1800022];
                    TimeText.text = GameDocument.Instance.StrLib[4041].Format(timeSpan.ToStr(ShowTimeType.AutoDayOrHMS));
                }
                else
                {
                    TimeText.text = GameDocument.Instance.StrLib[1800021].Format(timeSpan.ToStr(ShowTimeType.AutoDayOrHMS));
                }
            }

            if (tenEndTimer == null)
            {
                tenEndTimer = Timer_EndlessRepeat(1, CheckTenWinningEventTimer);
            }
        }        
    }
}