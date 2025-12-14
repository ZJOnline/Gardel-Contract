using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPCommon;
using Timer = GPCommon.Timer;
using System;

namespace ETHotfix
{
    [UIViewModel("MatchPlayerView", EnumUIType.Window)]
    public partial class MatchPlayerView : UIViewModelBase
    {
        private Timer timer;
        private DateTime startTime;
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(() =>
            {
                cloesd();
            });
            Btn_Red_ButtonEx.onClick.Add(() =>
            {
                cloesd();
            });
        }

        protected override void OnClickMask()
        {
            //cloesd();
        }


        private void cloesd()
        {
            Hide();
            GameDocument.Instance.MistBattleManager.RuleLoader.GhostBusterRule.Stopmatchghostbuster();
        }

        protected override void OnShow()
        {
        }

        public void SetData(long dateTime)
        {
            if (timer!=null)
            {
                timer.TryKill();
            }
            RemainingTime.gameObject.SetActive(true);
            timer = GPCommon.Timer.EndlessRepeat(1f, ShowTime);
            startTime = CommonTools.TimestampToDateTime(dateTime);
            ShowTime();
            ContentText.text = GameDocument.Instance.StrLib[2672];
        }
        protected override void OnHide()
        {
            if (timer != null)
            {
                timer.TryKill();
            }
        }

        public void SetEnd()
        {
            if (timer != null)
            {
                timer.TryKill();
                RemainingTime.gameObject.SetActive(false);
            }
            ContentText.text = GameDocument.Instance.StrLib[2673];
        }

        private void ShowTime()
        {
            RemainingTime.text = (CommonTools.ServerTime - startTime).ToAutoDayOrHMS();
        }
    }
}
