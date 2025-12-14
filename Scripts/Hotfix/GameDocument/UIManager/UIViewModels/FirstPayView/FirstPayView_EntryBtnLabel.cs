using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using GPCommon;
using System.Collections.Generic;

namespace ETHotfix
{
    public class FirstPayView_EntryBtnLabel : UIControllerBase
    {
        [UIFieldInit("Text")]
        public Text Label;

        protected override void OnShow()
        {
            UpdateUI();
            EventManager.Regist(HotfixEventId.OnFirstPayEnableChanged, UpdateUI);
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(HotfixEventId.OnFirstPayEnableChanged, UpdateUI);
        }

        private void UpdateUI()
        {
            var firstpayAct = GameDocument.Instance.ActivityManager.FirstPayActivity;
            if(firstpayAct!=null)
            {
                Label.text = GameDocument.Instance.StrLib[firstpayAct.IsFirstPayEnable ? 4112 : 10];
            }
        }
    }
}
