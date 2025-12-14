using System;
using System.Collections;
using System.Collections.Generic;
using GPPlatform;
using UnityEngine;
using UnityEngine.UI;
using static GPPlatform.CustomServiceGetWoinfos;
using ETModel;
namespace ETHotfix
{
    public class RoleFeedbackDeleteItem : UIControllerBase, ILoopListItem<WoInfo>
    {
        [UIFieldInit("Content")]
        public Text Content;
        [UIFieldInit("Time")]
        public Text Time;
        [UIFieldInit("DeletItem")]
        public ButtonEx HistoryItemBtn;
        [UIFieldInit("Toggle")]
        public Toggle toggle;

        public Action<WoInfo,bool> ClickAction;

        private WoInfo curInfo;
        protected override void OnAwake()
        {
            HistoryItemBtn.onClick.Add(() =>
            {
               toggle.isOn = !toggle.isOn;
                if (toggle.isOn)
                {
                    ClickAction?.Invoke(curInfo,true);
                }
                else
                {
                    ClickAction?.Invoke(curInfo, false);
                }
            });
        }

        public void SetData(WoInfo data)
        {
            toggle.isOn = false;
            if (data!=null)
            {
                curInfo = data;
                curInfo = data;
                Content.text = data.quTitle;
                Time.text = CommonTools.SecTimestampToServerZoneDateTime((int)data.qu_time).ToString();
            }
        }
        public void SetState(List<string> WoInfoIdx)
        {
            if (curInfo!=null&& WoInfoIdx!=null)
            {
                toggle.isOn = WoInfoIdx.Contains(curInfo.woId);
            }
        }
    }

}

