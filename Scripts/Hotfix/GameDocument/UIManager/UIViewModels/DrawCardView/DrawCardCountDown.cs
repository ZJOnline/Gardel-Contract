using System;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class DrawCardCountDown : UIControllerBase, IUIUpdator
    {
        [UIFieldInit("timeShowText")]
        private GameClass.UI.LocalizationText timeShowText;
        private bool isFinish;//是否倒计时完毕
        private DateTime currentRefreshTime;
        private float timeSpan = 0.09f;
        private float nowTime;
        private ThatCardManager manager = GameDocument.Instance.ThatCardManager;

        protected override void OnShow()
        {
            manager.InitDrawCardAction += CountDownStart;
        }

        protected override void OnHide()
        {
            manager.InitDrawCardAction -= CountDownStart;
        }

        public void CountDownStart()
        {
            //时间戳 -> DateTime
            currentRefreshTime = CommonTools.ServerTime.AddMilliseconds(manager.FreeDrawNextTime - CommonTools.CurrentTimestamp);
            isFinish = false;
        }

        public void OnUpdate()
        {
            if (CommonTools.ServerTime >= currentRefreshTime && !isFinish)
            {
                isFinish = true;
                timeShowText.text = GameDocument.Instance.StrLib[9706];
                manager.OnCountDownFinish?.Invoke();
            }

            if (Time.realtimeSinceStartup - nowTime > timeSpan && !isFinish)
            {
                timeShowText.text = String.Format(GameDocument.Instance.StrLib[9436], (currentRefreshTime - CommonTools.ServerTime).ToStr().SetColorByForamt("#07e311"));
                nowTime = Time.realtimeSinceStartup;
            }
        }
    }
}
