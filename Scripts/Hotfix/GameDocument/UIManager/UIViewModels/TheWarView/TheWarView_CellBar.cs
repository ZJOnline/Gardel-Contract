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
    public class TheWarView_CellBar : UIControllerBase
    {
        [UIFieldInit("Value")]
        public Text ValueTxt;

        protected override void OnShow()
        {
            UpdateValue();

            EventManager.Regist(ETModel.EventId.SelfPlayerOccCellChanged, UpdateValue);
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(ETModel.EventId.SelfPlayerOccCellChanged, UpdateValue);
        }

        private void UpdateValue()
        {
            if (GameDocument.Instance.TheWarManager.Environment == null) return;
            if (GameDocument.Instance.TheWarManager.Environment.PlayerInfoManager.SelfInfo == null) return;

            var selfInfo = GameDocument.Instance.TheWarManager.Environment.PlayerInfoManager.SelfInfo;
            ValueTxt.text = $"{selfInfo.OwnedCellCount}/{selfInfo.ExtraInfo.JobTileManul.OwnCellLimit}";
        }
    }
}
