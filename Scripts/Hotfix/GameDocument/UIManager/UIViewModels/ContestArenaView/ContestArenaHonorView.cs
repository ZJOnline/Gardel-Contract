using System;
using System.Collections.Generic;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using GameClass;
using GPCommon;
using UnityEngine;

namespace ETHotfix
{
    /// <summary>
    /// 荣誉界面
    /// </summary>
    [UIViewModel("ContestArenaHonorView", EnumUIType.Window)]
    public partial class ContestArenaHonorView : UIViewModelBase
    {
        private ContestArenaManager mgr;

        private DateTime resultEndDateTime;
        private Timer resultCdTimer;
        protected override void OnAwake()
        {
            mgr = GameDocument.Instance.ContestArenaManager;
            Btn_Close.onClick.AddListener(Hide);
            StepUpBtn_ButtonEx.onClick.AddListener(OnClickStepUp);
        }

        private void OnClickStepUp()
        {
            GameDocument.Instance.UIManager.ShowUI<ContestArenaHonorListView>();
        }

        public void SetData(SC_CrossArenaGradePanel response)
        {
            ContestArenaHonorInfo.SetData(mgr.LvGrade, mgr.CrossArenaInfo.CurrGrade);
            ResultTimeText.text = "";
            var cfg = LogicConfigManager.Instance.CrossArenaLvCfg_lv[mgr.LvGrade];
            if (cfg == null)
            {
                return;
            }
            //for (int i = 0; i < 5 && i < cfg.privilegeicons.Count; i++)
            //{
            //    CImage image = GameObject.Instantiate(NextUnlockImage, NextUnlockImage.transform.parent);
            //    image.SetSprite(cfg.privilegeicons[i]);
            //    unlockCImages.Add(image);
            //}
            var list = GameDocument.Instance.CrossArenaVipModuleManager.GetNextLvlUnlockModule(mgr.LvGrade);
            NextUnlock_UIControlPool.UpdateList<CrossArenaVipModuleCfg, ContestArenaModuleIcon>(list);
            //WeekTaskList_UIControlPool.UpdateList<CrossArenaTaskCommon,ContestArenaHonorViewTaskItem>(response.Task);

            ThisWeekScoreText.text = response.WeekExp.ToString();
            winNumMaxWeek.text = response.WinNumMaxWeek.GetWinningStreakString();
            winNumberWeek.text = response.WinNumWeek.ToString();
            winNumberDay.text = response.WinNumDay.ToString();
            winRateDay.text = (response.BattleNumDay == 0 ? 0 : response.WinNumDay / (float)response.BattleNumDay).ToPercentStr();
            winRateWeek.text = (response.BattleNumWeek == 0 ? 0 : response.WinNumWeek / (float)response.BattleNumWeek).ToPercentStr();

            // var rwcfg = LogicConfigManager.Instance.RewardConfig_rewardid[cfg.week_reward];
            //
            // if (rwcfg == null || rwcfg.showreward.Count == 0)
            // {
            //     return;
            // }

            // List<RewardView> rewardViews = new List<RewardView>();
            // for (int i = 0; i < rwcfg.showreward.Count; i++)
            // {
            //     rewardViews.Add(new RewardView(rwcfg.showreward[i]));
            // }
            // ThisWeekRewards_UIControlPool.UpdateList<RewardView, CommItem>(rewardViews);

            resultEndDateTime = CommonTools.BaseTime.AddMilliseconds(mgr.CrossArenaInfo.RefreshTime);
            CheckResultCdTimer();
        }

        private void CheckResultCdTimer()
        {
            var timeSpan = resultEndDateTime - CommonTools.ServerTime;
            if (timeSpan < TimeSpan.Zero)
            {
                ResultTimeText.text = "00:00:00";
                resultCdTimer?.TryKill();
                resultCdTimer = null;
                return;
            }
            ResultTimeText.text = GameDocument.Instance.StrLib[1800008].Format(timeSpan.ToStr(ShowTimeType.AutoDayOrHMS));

            if (resultCdTimer == null)
            {
                resultCdTimer = Timer_EndlessRepeat(1, CheckResultCdTimer);
            }
        }

        protected override void OnHide()
        {
            resultCdTimer = null;
        }
    }
}