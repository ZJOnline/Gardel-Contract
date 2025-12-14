using ETHotfix;
using ETHotfix.Proto;
using ETModel;
using Excel;
using ExcelModelBase;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ETHotfix.GameManager
{

    public class NoticeManager : GameDocManagerBase
    {
        public List<NoticeInfo> activityNotice = new List<NoticeInfo>();
        protected override void OnInit()
        {
        }


        public override void Reset()
        {
            activityNotice.Clear();
        }
        public void SetNotices(List<ClientActivityNotice> list)
        {
            activityNotice.Clear();
            foreach (ClientActivityNotice notice in list)
            {
                NoticeInfo info = new NoticeInfo();
                InstanceNoticeInfo(notice, info);
                activityNotice.Add(info);
            }
        }

        public void UpdateNotices(List<ClientActivityNotice> list)
        {
            foreach (ClientActivityNotice notice in list)
            {
                NoticeInfo info = activityNotice.FirstOrDefault((it) => it.ID == notice.NoticeId);
                InstanceNoticeInfo(notice, info);
                activityNotice.Add(info);
            }
        }

        private void InstanceNoticeInfo(ClientActivityNotice notice, NoticeInfo info)
        {
            if (info == null)
            {
                info = new NoticeInfo();
            }
            info.ID = notice.NoticeId;
            info.Name = notice.Sidebar;
            info.Type = notice.NoticeType;
            info.HttpHyperlink = notice.HttpHyperlink;
            info.InnerHyperlink = (int)notice.InnerHyperlink;
            switch (info.Type)
            {
                case ActivityNoticeEnum.AnePicture:
                    NoticeInfo.GraphicText graphicText = new NoticeInfo.GraphicText();
                    graphicText.Des = notice.Body;
                    graphicText.Rewards = notice.Rewards.Select((it) => new RewardView(it)).ToList();
                    graphicText.pic = notice.Picture;
                    System.DateTime startTime = CommonTools.BaseTime.AddMilliseconds(notice.ActivityStartTime);
                    System.DateTime endTime = CommonTools.BaseTime.AddMilliseconds(notice.ActicityEndTime);
                    //"2017年11月14日 10:46:56"
                    graphicText.Time = startTime.ToYYMMDDString() + "-"+
                         endTime.ToYYMMDDString();
                    info.SetData(info.Type, graphicText);
                    break;
                case ActivityNoticeEnum.AnePlainText:
                    NoticeInfo.PlainText plainText = new NoticeInfo.PlainText();
                    plainText.Content = notice.Body;
                    plainText.Title = notice.Title;
                    plainText.Rewards = notice.Rewards.Select((it) => new RewardView(it)).ToList();
                    info.SetData(info.Type, plainText);
                    break;
            }
        }

    }
}