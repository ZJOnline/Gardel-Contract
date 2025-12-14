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
    public class Minecraft_EffectTimer : UIControllerBase
    {
        [UIFieldInit("TipInvoker")]
        public FloatTipInvoker TipInvoker;
        [UIFieldInit("progress")]
        public Image RemainTimeProgress;
        [UIFieldInit("RemainTime")]
        public Text RemainTimeText;

        public MineBuff DataContext { get; private set; }
        private GPCommon.Timer updateTimer;


        protected override void OnHide()
        {
            updateTimer?.TryKill();
            updateTimer = null;
        }

        private void UpdateTimeUI()
        {
            if (DataContext == null) return;

            var remainTs = DataContext.BuffRemainTime;
            RemainTimeText.text = remainTs.ToStr(ShowTimeType.AutoHourMinuteSecond);
            if (RemainTimeProgress != null)
                RemainTimeProgress.fillAmount = (float)(remainTs.TotalSeconds / DataContext.BuffTotalTime.TotalSeconds);
        }

        public void SetData(MineBuff dataContext)
        {
            DataContext = dataContext;
            TipInvoker.TitleStrID = dataContext.BuffName;
            TipInvoker.ContentStrID = dataContext.BuffDes;

            UpdateTimeUI();

            updateTimer?.TryKill();
            updateTimer = GPCommon.Timer.EndlessRepeat(1, UpdateTimeUI);
        }
    }
}
