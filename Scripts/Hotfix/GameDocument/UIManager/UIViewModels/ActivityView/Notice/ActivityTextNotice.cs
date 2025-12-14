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
    public partial class ActivityTextNotice : UIControllerBase
    {
        [UIFieldInit("Content")]
        private Text Content;
        [UIFieldInit("Title")]
        private Text Title;
        [UIFieldInit("Btn_Target")]
        private Button Btn_Target;
        NoticeInfo noticeInfo;
        protected override void OnAwake()
        {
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
        public void SetInfo(NoticeInfo noticeInfo)
        {
            this.noticeInfo = noticeInfo;
            Content.text = noticeInfo.PlainTextData.Content;
            Title.text = noticeInfo.PlainTextData.Title;
            Btn_Target.gameObject.SetActive((!string.IsNullOrEmpty(noticeInfo.HttpHyperlink)) || (noticeInfo.InnerHyperlink > 0));
        }
    }
}