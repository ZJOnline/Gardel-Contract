using ETModel;
using ETModel.Proto;
using GameClass;
using GPCommon;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ETHotfix
{
    public class TheWarView_StamiaBar : UIControllerBase
    {
        [UIFieldInit("Value")]
        public Text ValueTxt;
        [UIFieldInit("btn_add")]
        public Button AddPower;

        protected override void OnAwake()
        {
            AddPower.onClick.Add(() => GameDocument.Instance.UIManager.ShowUI<TheWarBuyPowerView>());
        }

        protected override void OnShow()
        {
            UpdateValue();

            EventManager.Regist(ETModel.EventId.SelfPlayerStamiaChanged, UpdateValue);
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(ETModel.EventId.SelfPlayerStamiaChanged, UpdateValue);
        }

        private void UpdateValue()
        {
            if (GameDocument.Instance.TheWarManager.Environment == null) return;
            if (GameDocument.Instance.TheWarManager.Environment.PlayerInfoManager.SelfInfo == null) return;

            var selfInfo = GameDocument.Instance.TheWarManager.Environment.PlayerInfoManager.SelfInfo;
            ValueTxt.text = $"{selfInfo.ExtraInfo.Stamia}/{GameDocument.Instance.TheWarManager.Environment.MapConfig.maxenergy}";
        }
    }
}
