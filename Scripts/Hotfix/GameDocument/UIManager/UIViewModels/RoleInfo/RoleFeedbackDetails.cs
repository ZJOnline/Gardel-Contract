using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using static GPPlatform.CustomServiceGetWoinfos;
using ETHotfix.GameManager;
using static GPPlatform.CustomServiceGetWoDetail;
using System;

namespace ETHotfix
{
    public class RoleFeedbackDetails : UIControllerBase
    {
        [UIFieldInit("ContinueWriteNode")]
        public RoleFeedbackWriteContinue ContinueWriteNode;
        [UIFieldInit("HistoryNode")]
        public GameObject HistoryNode;
        [UIFieldInit("IssueDetailsNode")]
        public GameObject IssueDetailsNode;
        [UIFieldInit("FeedWriteNode")]
        public GameObject FeedWriteNode;
        [UIFieldInit("DeleteNode")]
        public GameObject DeleteNode;

        [UIFieldInit("IssueDetailscontinue")]
        public ButtonEx IssueDetailscontinue;
        [UIFieldInit("IssueDetailsback")]
        public ButtonEx IssueDetailsback;

        [UIFieldInit("DetailsScrollView")]
        public SuperScrollView.LoopListView DetailsScrollView;

        private WoInfoDetail Curdetail;
        protected override void OnAwake()
        {
            IssueDetailscontinue.onClick.Add(() =>
            {
                ContinueWriteNode.SetData(Curdetail);
                gameObject.SetActive(false);
            });
            IssueDetailsback.onClick.Add(() =>
            {
                HistoryNode.SetActive(true);
                IssueDetailsNode.SetActive(false);
            });
        }

        protected override void OnShow()
        {
            IssueDetailscontinue.gameObject.SetActive(false);
        }

        public void SetWoInfo(WoInfo woInfo)
        {
            gameObject.SetActive(true);
            GameDocument.Instance.FeedbackManager.GetWoDetail(woInfo.woId, (detail) =>
             {
                 if (detail != null)
                 {
                     Curdetail = detail;
                     IssueDetailscontinue.gameObject.SetActive(Curdetail.followUp);
                     List<DetailInfo> infos = new List<DetailInfo>();
                     foreach (var item in Curdetail.details)
                     {
                         var info = new DetailInfo() {title=woInfo.quTitle ,content =item.qu,time=item.qu_time };
                         infos.Add(info);
                         if (item.answer!=null)
                         {
                             foreach (var anitem in item.answer)
                             {
                                 var answer = new DetailInfo() { title = "客服答复", content = anitem.ans, time = anitem.ans_time };
                                 infos.Add(answer);
                             }
                         }
                     }
                     DetailsScrollView.UpdateList<DetailInfo, RoleFeedbackDetailsItem>(this,infos);
                 }
             });
        }
    }

    public class DetailInfo
    {
        public long time;
        public string title;
        public string content;
    }
}
