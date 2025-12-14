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
    public partial class ActivityNoticeItem : UIControllerBase
    {
        [UIFieldInit("ActivityTextNotice")]
        private ActivityTextNotice ActivityTextNotice;

        [UIFieldInit("ActivityWithAwardNotice")]
        private ActivityWithAwardNotice ActivityWithAwardNotice;

        public void SetInfo(NoticeInfo activityNotice) {
            switch (activityNotice.Type)
            {
                case ActivityNoticeEnum.AnePicture:
                    ActivityTextNotice.gameObject.SetActive(false);
                    ActivityWithAwardNotice.gameObject.SetActive(true);
                    ActivityWithAwardNotice.SetInfo(activityNotice);
                    break;
                case ActivityNoticeEnum.AnePlainText:
                    ActivityTextNotice.gameObject.SetActive(true);
                    ActivityWithAwardNotice.gameObject.SetActive(false);
                    ActivityTextNotice.SetInfo(activityNotice);
                    break;

            }
        }
    }
}