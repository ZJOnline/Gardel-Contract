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
    public class TheWarView_DoorPointBar : UIControllerBase
    {
        [UIFieldInit("Value")]
        public Text ValueTxt;
        [UIFieldInit("GoldIncomingPerhour")]
        public Text GoldIncomingPerhour;

        protected override void OnShow()
        {
            UpdateDPIncomingPerHour();
            UpdateDPValue();

            EventManager.Regist(ETModel.EventId.SelfPlayerDPAmountChanged, UpdateDPValue);
            EventManager.Regist(ETModel.EventId.SelfPlayerIncomingPerhour, UpdateDPIncomingPerHour);
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(ETModel.EventId.SelfPlayerDPAmountChanged, UpdateDPValue);
            EventManager.UnRegist(ETModel.EventId.SelfPlayerIncomingPerhour, UpdateDPIncomingPerHour);
        }

        private void UpdateDPIncomingPerHour()
        {
            if (GameDocument.Instance.TheWarManager.Environment == null) return;
            if (GameDocument.Instance.TheWarManager.Environment.PlayerInfoManager.SelfInfo == null) return;

            var selfPlayer = GameDocument.Instance.TheWarManager.Environment.PlayerInfoManager.SelfInfo;
            GoldIncomingPerhour.text =
                string.Format(GameDocument.Instance.StrLib[3410], selfPlayer.ExtraInfo.GetIncommingPerhour(SupportIncomingTypeEnum.DoorPoint).ToKMString());
        }

        private void UpdateDPValue()
        {
            if (GameDocument.Instance.TheWarManager.Environment == null) return;
            if (GameDocument.Instance.TheWarManager.Environment.PlayerInfoManager.SelfInfo == null) return;

            var selfPlayer = GameDocument.Instance.TheWarManager.Environment.PlayerInfoManager.SelfInfo;
            ValueTxt.text = selfPlayer.ExtraInfo.WarDP_Amount.ToKMString();
        }

    }
}
