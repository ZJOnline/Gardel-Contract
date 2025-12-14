using System;
using System.Collections.Generic;
using ETHotfix.GameManager;
using FightLogic_Hotfix.Scripts.Core.Config;
using GameClass;
using GPCommon;
using UnityEngine;

namespace ETHotfix
{
    [UIViewModel("ContestArenaTenWinningRewardView", EnumUIType.Window)]
    public partial class ContestArenaTenWinningRewardView : UIViewModelBase
    {
        private List<int> winningDatas = new List<int>();
        private ContestArenaManager mgr;
        private DateTime tenEndDateTime;
        private Timer tenEndTimer;
        private ContestArenaTenRewardType currType = ContestArenaTenRewardType.Everyday;
        protected override void OnAwake()
        {
            Btn_Close.onClick.AddListener(Hide);
            Toggle1_Toggle.onValueChanged.AddListener(OnToggleChanged);
            Toggle2_Toggle.onValueChanged.AddListener(OnToggleChanged);
            
            mgr = GameDocument.Instance.ContestArenaManager;
            for (int i = 0; i < 10; i++)
            {
                winningDatas.Add(i + 1);
            }
        }

        protected override void OnShow()
        {
            GameDocument.Instance.ContestArenaManager.OnCrossArenaWinTask += OnCrossArenaWinTask;
            RefreshUI();
        }

        private int GetRewardPercent()
        {
            return Mathf.FloorToInt(mgr.CrossArenaInfo.WinTaskRewardRate / 1000.0f * 100);
        }
        
        private void OnToggleChanged(bool isOn)
        {
            if(isOn == false) return;
            
            if (Toggle1_Toggle.isOn)
            {
                var cfg = LogicConfigManager.Instance.CrossArenaScene_id[mgr.CrossArenaInfo.SceneId];
                currType = ContestArenaTenRewardType.Everyday;
                TipsLocalText.text = GameDocument.Instance.StrLib[100041003]
                    .Format(GameDocument.Instance.StrLib[cfg.name], GetRewardPercent());
            }else if (Toggle2_Toggle.isOn)
            {
                currType = ContestArenaTenRewardType.Everyweek;
                TipsLocalText.text = GameDocument.Instance.StrLib[6614];
            }

            RefreshUI();
        }
        
        private void SetSceneName()
        {
            var cfg = LogicConfigManager.Instance.CrossArenaScene_id[mgr.CrossArenaInfo.SceneId];
            if (cfg == null)
            {
                return;
            }

            SceneNameText_Text.text = GameDocument.Instance.StrLib[cfg.name];

            CurrWeekWin_Text.text = GameDocument.Instance.StrLib[cfg.name] + " " + String.Format(GameDocument.Instance.StrLib[7716], mgr.CrossArenaInfo.CurWeekSerialWin);

            if (currType == ContestArenaTenRewardType.Everyday)
            {
                TipsLocalText.text = GameDocument.Instance.StrLib[100041003]
                    .Format(GameDocument.Instance.StrLib[cfg.name], GetRewardPercent());
            }else if (currType == ContestArenaTenRewardType.Everyweek)
            {
                currType = ContestArenaTenRewardType.Everyweek;
                TipsLocalText.text = GameDocument.Instance.StrLib[6614];
            }            
        }
        
        private void RefreshUI()
        {
            SetSceneName();
            CurrWinningText_Text.text = mgr.CrossArenaInfo.CurrWinNum.ToString();
            TodayBestWinningText_Text.text = mgr.CrossArenaInfo.DayWinNum.ToString();
            
            WinningList_UIControlPool.UpdateList<int,ContestArenaTenWinningRewardViewItem>(winningDatas, item =>
            {
                item.SetType(currType);
            });

            tenEndDateTime = CommonTools.BaseTime.AddMilliseconds(mgr.CrossArenaInfo.TenCloseTime > 0
                ? mgr.CrossArenaInfo.TenCloseTime
                : mgr.CrossArenaInfo.TenOpenTime);
            
            CheckTenWinningEventTimer();
        }
        private void OnCrossArenaWinTask()
        {
            RefreshUI();
        }

        protected override void OnHide()
        {
            GameDocument.Instance.ContestArenaManager.OnCrossArenaWinTask -= OnCrossArenaWinTask;
            tenEndTimer?.TryKill();
            tenEndTimer = null;
        }

        private void CheckTenWinningEventTimer()
        {
            TimeSpan timeSpan = tenEndDateTime - CommonTools.ServerTime;
            if (timeSpan < TimeSpan.Zero)
            {
                //CountDownText.text = String.Empty;
                Countdown_Text.text = String.Empty;
                tenEndTimer?.TryKill();
                tenEndTimer = null;
                return;
            }
            if (mgr.CrossArenaInfo.TenCloseTime > 0)
            {
                //CountDownText.text = GameDocument.Instance.StrLib[4041].Format(timeSpan.ToStr(ShowTimeType.AutoDayOrHMS));
                Countdown_Text.text = timeSpan.ToStr(ShowTimeType.AutoDayOrHMS);
            }
            else
            {
                //CountDownText.text = GameDocument.Instance.StrLib[1800021].Format(timeSpan.ToStr(ShowTimeType.AutoDayOrHMS));
                Countdown_Text.text = timeSpan.ToStr(ShowTimeType.AutoDayOrHMS);
            }

            if (tenEndTimer == null)
            {
                tenEndTimer = Timer_EndlessRepeat(1, CheckTenWinningEventTimer);
            }
        }
    }
}