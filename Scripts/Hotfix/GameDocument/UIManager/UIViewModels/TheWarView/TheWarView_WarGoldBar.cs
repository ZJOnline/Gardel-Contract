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
    public class TheWarView_WarGoldBar : UIControllerBase
    {
        [UIFieldInit("Value")]
        public Text ValueTxt;
        [UIFieldInit("GoldIncomingPerhour")]
        public Text GoldIncomingPerhour;

        protected override void OnShow()
        {
            UpdateWarGoldIncomingPerHour();
            UpdateWarGoldValue();

            EventManager.Regist(ETModel.EventId.SelfPlayerWarGoldChanged, UpdateWarGoldValue);
            EventManager.Regist(ETModel.EventId.SelfPlayerIncomingPerhour, UpdateWarGoldIncomingPerHour);
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(ETModel.EventId.SelfPlayerWarGoldChanged, UpdateWarGoldValue);
            EventManager.UnRegist(ETModel.EventId.SelfPlayerIncomingPerhour, UpdateWarGoldIncomingPerHour);
        }

        private void UpdateWarGoldIncomingPerHour()
        {
            if (GameDocument.Instance.TheWarManager.Environment == null) return;
            if (GameDocument.Instance.TheWarManager.Environment.PlayerInfoManager.SelfInfo == null) return;

            var selfPlayer = GameDocument.Instance.TheWarManager.Environment.PlayerInfoManager.SelfInfo;
            GoldIncomingPerhour.text =
                string.Format(GameDocument.Instance.StrLib[3410], selfPlayer.ExtraInfo.GetIncommingPerhour(SupportIncomingTypeEnum.WarGold).ToKMString());
        }

        private void UpdateWarGoldValue()
        {
            if (GameDocument.Instance.TheWarManager.Environment == null) return;
            if (GameDocument.Instance.TheWarManager.Environment.PlayerInfoManager.SelfInfo == null) return;

            var selfPlayer = GameDocument.Instance.TheWarManager.Environment.PlayerInfoManager.SelfInfo;
            ValueTxt.text = selfPlayer.ExtraInfo.WarGold_Amount.ToKMString();
        }

    }
}
