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
    public class RemainTimeCounter : UIControllerBase
    {
        [UIFieldInit("RemainTimeCounter")]
        public Text timeTxt;
        [UIFieldInit("Progress")]
        public Slider Progress;

        [UISerializable]
        public ShowTimeType timeFormat;

        private GPCommon.Timer m_timer;
        private int m_remainSec;
        private int m_startRemainSec;

        public event Action OnTimeCounterOver;

        public void StartCount(int remainSec, int startRemainSec = -1)
        {
            remainSec = Mathf.Max(0, remainSec);
            m_remainSec = remainSec;
            m_startRemainSec = startRemainSec == -1 ? remainSec : startRemainSec;
            UpdateRemainTxt();

            if (m_timer == null)
            {
                m_timer = GPCommon.Timer.EndlessRepeat(1, UpdateRemainTxt);
            }
        }

        public void StartCount(TimeSpan remainTs)
        {
            StartCount((int)remainTs.TotalSeconds);
        }

        public void Terminative()
        {
            m_remainSec = 0;
            m_startRemainSec = 0;
            UpdateRemainTxt();
        }

        protected override void OnShow()
        {
            if (m_remainSec > 0 && m_timer == null)
            {
                m_timer = GPCommon.Timer.EndlessRepeat(1, UpdateRemainTxt);
            }
        }

        protected override void OnHide()
        {
            if (m_timer != null)
            {
                m_timer.TryKill();
                m_timer = null;
            }
        }

        private void UpdateRemainTxt()
        {
            if (m_remainSec <= 0)
            {
                m_timer.TryKill();
                m_timer = null;
                OnTimeCounterOver?.Invoke();
            }

            if (timeTxt != null)
                timeTxt.text = TimeSpan.FromSeconds(m_remainSec).ToStr(timeFormat);
            if (Progress != null)
            {
                Progress.maxValue = m_startRemainSec;
                Progress.value = m_remainSec;
            }

            m_remainSec = Mathf.Max(0, m_remainSec - 1);

        }
    }
}
