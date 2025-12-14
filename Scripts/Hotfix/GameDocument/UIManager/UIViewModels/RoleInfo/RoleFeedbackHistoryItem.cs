using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using static GPPlatform.CustomServiceGetWoinfos;
using System;

namespace ETHotfix
{
    public class RoleFeedbackHistoryItem : UIControllerBase, ILoopListItem<WoInfo>
    {
        [UIFieldInit("Content")]
        public Text Content;
        [UIFieldInit("Time")]
        public Text Time;
        [UIFieldInit("HistoryItem")]
        public ButtonEx HistoryItemBtn;

        public Action<WoInfo> ClickAction;

        private WoInfo curData;
        protected override void OnAwake()
        {
            HistoryItemBtn.onClick.Add(() =>
            {
                ClickAction?.Invoke(curData);
            });
        }

        public void SetData(WoInfo data)
        {
            if (data != null)
            {
                curData = data;
                Content.text = data.quTitle;
                Time.text = CommonTools.SecTimestampToServerZoneDateTime((int)data.qu_time).ToString();
            }
        }
    }

}

