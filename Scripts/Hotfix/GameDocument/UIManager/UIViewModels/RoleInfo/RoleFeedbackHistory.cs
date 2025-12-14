using System;
using System.Collections;
using System.Collections.Generic;
using GPCommon;
using UnityEngine;
using UnityEngine.UI;
using static GPPlatform.CustomServiceGetWoinfos;

namespace ETHotfix
{
    public class RoleFeedbackHistory : UIControllerBase
    {

        [UIFieldInit("IssueDetailsNode")]
        public RoleFeedbackDetails IssueDetailsNode;

        [UIFieldInit("HistoryScrollView")]
        public SuperScrollView.LoopListView ScrollView_LoopListView;

        [UIFieldInit("NoItemTip")]
        public GameObject NoItemTip;

        [UIFieldInit("Cd")]
        public Text Cdtext;

        [UIFieldInit("HistorywriteText")]
        public Text HistorywriteText;
        
        [UIFieldInit("Historywrite")]
        public ButtonEx Historywrite;

        public Timer _timer { get; private set; }

        protected override void OnShow()
        {
            GameDocument.Instance.FeedbackManager.OnHistoryUpdate += FeedbackManager_OnHistoryUpdate;
            GameDocument.Instance.FeedbackManager.GetHistory();
            FeedbackManager_OnHistoryUpdate();
        }

        private void FeedbackManager_OnHistoryUpdate()
        {
            RefreshBtn();
            NoItemTip.gameObject.SetActive(GameDocument.Instance.FeedbackManager.HistoryInfo.Count<=0);
            ScrollView_LoopListView.UpdateList<WoInfo, RoleFeedbackHistoryItem>(this,GameDocument.Instance.FeedbackManager.HistoryInfo,(item)=> 
            {
                item.ClickAction = ClickAction;
            });
       
        }
        public void RefreshBtn()
        {
            Cdtext.gameObject.SetActive(false);
            var span = CommonTools.ServerTime - GameDocument.Instance.FeedbackManager.SubmitTime;
            Upstatus();
            Historywrite.interactable = !(span.TotalSeconds >= 0&& span.TotalSeconds<60);
            if (span.TotalSeconds>=0&&span.TotalSeconds<60)
            {
                _timer.TryKill();
                _timer = GPCommon.Timer.Repeat(60f, 1f, Upstatus);
            }
        }

        private void Upstatus()
        {
            var span = CommonTools.ServerTime - GameDocument.Instance.FeedbackManager.SubmitTime;
            Historywrite.interactable = span.TotalMinutes >= 1;
            if (span.TotalSeconds >= 60)
            {
                HistorywriteText.gameObject.SetActive(true);
                Cdtext.gameObject.SetActive(false);
                Cdtext.text = $"{span.TotalSeconds}S";
                _timer.TryKill();
            }
            else
            { 
                Cdtext.gameObject.SetActive(true);
                Cdtext.text = $"{60-(int)span.TotalSeconds}S";
                HistorywriteText.gameObject.SetActive(false);
            } 
        }

        public void ClickAction(WoInfo woInfo)
        {
            if (woInfo!=null)
            {
                IssueDetailsNode.SetWoInfo(woInfo);
                gameObject.SetActive(false);
            }
        }

        protected override void OnHide()
        {
            _timer.TryKill();
            GameDocument.Instance.FeedbackManager.OnHistoryUpdate -= FeedbackManager_OnHistoryUpdate;
        }
    }

}
