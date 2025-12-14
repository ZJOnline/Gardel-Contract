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
    public class TheWarView_HolyWaterBar : UIControllerBase
    {
        [UIFieldInit("GoldIncomingPerhour")]
        public Text GoldIncomingPerhour;

        protected override void OnShow()
        {
            UpdateHolyWaterIncomingPerHour();

            EventManager.Regist(ETModel.EventId.SelfPlayerIncomingPerhour, UpdateHolyWaterIncomingPerHour);
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(ETModel.EventId.SelfPlayerIncomingPerhour, UpdateHolyWaterIncomingPerHour);
        }

        private void UpdateHolyWaterIncomingPerHour()
        {
            if (GameDocument.Instance.TheWarManager.Environment == null) return;
            if (GameDocument.Instance.TheWarManager.Environment.PlayerInfoManager.SelfInfo == null) return;

            var selfPlayer = GameDocument.Instance.TheWarManager.Environment.PlayerInfoManager.SelfInfo;
            GoldIncomingPerhour.text =
                string.Format(GameDocument.Instance.StrLib[3410], selfPlayer.ExtraInfo.GetIncommingPerhour(SupportIncomingTypeEnum.HolyWater).ToKMString());
        }


    }
}
