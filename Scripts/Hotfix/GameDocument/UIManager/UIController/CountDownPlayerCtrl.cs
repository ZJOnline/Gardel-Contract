using ETHotfix;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using GPCommon;

namespace ETHotfix
{

    public class CountDownPlayerCtrl : UIControllerBase
    {
        [UIFieldInit("countDownText")]
        public Text countDownText;
        public Func<long, string> timeRefreshAction;
        public long endTimeStamp;
        public int current = 1;
        public float timeReapt = 0.5f;
        Timer timer;
        int everyDayHour = -1;
        const string timerLayer = "CountDownPlayerCtrl";

        /// <summary>
        /// 设置每日刷新
        /// </summary>
        /// <param name="hour">刷新时间为服务器时区</param>
        public void SetRefreshEveryDay(int hour)
        {
            if (UIState == EnumViewState.Disposed)
            {
                Debug.LogError("control is destroy");
                return;
            }
            everyDayHour = hour;
            DateTime currentRefreshTime = new DateTime(CommonTools.ServerTimeByTimeZone.Year, CommonTools.ServerTimeByTimeZone.Month, CommonTools.ServerTimeByTimeZone.Day).AddHours(everyDayHour);
            currentRefreshTime = currentRefreshTime < CommonTools.ServerTimeByTimeZone ? currentRefreshTime.AddHours(24) : currentRefreshTime;
            endTimeStamp = currentRefreshTime.DateTimeToTimestamp(true);
            if (timer == null)
            {
                timer = Timer_Repeat(endTimeStamp, 1, OnTimeUpdate, null, timerLayer);
            }
            UpdateTime();
        }

        public void SetEndTime(long endTimeStamp, Func<long, string> func = null)
        {
            if (UIState == EnumViewState.Disposed)
            {
                Debug.LogError("control is destroy");
                return;
            }
            everyDayHour = -1;
            this.endTimeStamp = endTimeStamp;
            timeRefreshAction = func;
            if (timer == null)
            {
                timer = Timer_Repeat(endTimeStamp, 1, OnTimeUpdate, null, timerLayer);
            }
            UpdateTime();
        }

        private void UpdateTime()
        {
            long timeNumber = (long)(endTimeStamp - CommonTools.CurrentTimestamp);
            if ((everyDayHour >= 0) && (timeNumber < 0))
            {
                SetRefreshEveryDay(everyDayHour);
                return;
            }
            timeNumber = timeNumber > 0 ? timeNumber : 0;
            if (timeRefreshAction != null)
            {
                countDownText.text = timeRefreshAction(timeNumber);
            }
            else
            {
                countDownText.text = TimeSpan.FromMilliseconds(timeNumber).ToAutoDayOrHMS();
            }
        }

        protected void OnTimeUpdate()
        {
            if (UIState == EnumViewState.Disposed || !gameObject.activeSelf)
            {
                RemoveTimer();
                Debug.LogError("time was not cleaned when gameobject disable");
                return;
            }
            UpdateTime();

        }
        protected override void OnShow()
        {
            if (timer == null)
            {
                if (endTimeStamp > 0)
                    timer = Timer_Repeat(endTimeStamp, 1, OnTimeUpdate, null, timerLayer);
            }
        }
        protected override void OnHide()
        {
            RemoveTimer();
        }
        public void RemoveTimer()
        {
            RemoveAndKillTimer(timer);
            timer = null;
        }
    }
}
