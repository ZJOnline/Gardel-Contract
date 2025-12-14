using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System;
using GameClass;

namespace ETHotfix
{
    public partial class ActivityWithAwardNotice : UIControllerBase
    {
        [UIFieldInit("ActivityItems")]
        private Transform ActivityItems;
        [UIFieldInit("InfoTip")]
        private Text InfoTip;
        [UIFieldInit("InfoTipTitle")]
        private Text InfoTipTitle;
        [UIFieldInit("RemainingTime")]
        private Text RemainingTime;
        [UIFieldInit("titleImg")]
        private Image titleImg;
        [UIFieldInit("Btn_Target")]
        private Button Btn_Target;
        private NoticeInfo.GraphicText activityInfo => noticeInfo.GraphicData;
        private List<CommItem> rewards = new List<CommItem>();
        NoticeInfo noticeInfo;
        protected override void OnAwake()
        {
            base.OnAwake();
            Btn_Target.onClick.Add(OnGoTO);
        }

        private void OnGoTO()
        {
            if (!string.IsNullOrEmpty(noticeInfo.HttpHyperlink))
            {
                TargetManager.GoToUrl(noticeInfo.HttpHyperlink);
            }
            else if (noticeInfo.InnerHyperlink > 0)
            {
                GameDocument.Instance.MissionManager.MissionGo((TargetTypeEnum)noticeInfo.InnerHyperlink, () =>
                {
                    GameDocument.Instance.UIManager.GetUIViewModel<ActivityView>()?.Hide();
                });
            }
        }

        public void SetInfo(NoticeInfo graphicData)
        {
            noticeInfo = graphicData;
            UpdateView();
        }
        void UpdateView()
        {
            RemainingTime.text = activityInfo.Time;
            InfoTip.text = activityInfo.Des;
            foreach (var item in rewards)
            {
                item.gameObject.SetActive(false);
            }
            ActivityItems.gameObject.SetActive(activityInfo.Rewards.Count > 0);
            for (int i = 0; i < activityInfo.Rewards.Count; i++)
            {
                CommItem item = null;
                if (rewards.Count <= i)
                {
                    item = CreateChildController<CommItem>(CommItem.AssetList.CommItem, ActivityItems);
                    rewards.Add(item);
                }
                else
                {
                    item = rewards[i];
                }
                item.Show();
                item.SetData(activityInfo.Rewards[i]);
            }
            titleImg.SetSpriteNameWithURL(activityInfo.pic);
            Btn_Target.gameObject.SetActive((!string.IsNullOrEmpty(noticeInfo.HttpHyperlink)) || (noticeInfo.InnerHyperlink > 0));
        }

    }
}