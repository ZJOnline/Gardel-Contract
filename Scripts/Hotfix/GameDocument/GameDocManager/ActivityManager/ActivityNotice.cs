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
    public class NoticeInfo
    {
        /// <summary>
        /// 存文本
        /// </summary>
        public class PlainText
        {
            public string Title;
            public string Content;
            public List<RewardView> Rewards;
        }
        /// <summary>
        /// 有图片奖励的公告
        /// </summary>
        public class GraphicText
        {
            public string Time;
            public string Des;
            public List<RewardView> Rewards;
            public string pic;

        }
        public long ID;
        public ActivityNoticeEnum Type;
        public string Name;
        public string HttpHyperlink;
        public int InnerHyperlink;
        public GraphicText GraphicData;
        public PlainText PlainTextData;

        public void SetData(ActivityNoticeEnum type, object data)
        {
            switch (type)
            {
                case ActivityNoticeEnum.AnePicture:
                    GraphicData = (GraphicText)data;
                    break;
                case ActivityNoticeEnum.AnePlainText:
                    PlainTextData = (PlainText)data;
                    break;
            }
        }
    }
}