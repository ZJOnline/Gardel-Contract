using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using static GPPlatform.CustomServiceGetWoinfos;

namespace ETHotfix
{
    public class RoleFeedbackDelete : UIControllerBase
    {
        [UIFieldInit("HistoryNode")]
        public GameObject HistoryNode;
        [UIFieldInit("IssueDetailsNode")]
        public GameObject IssueDetailsNode;
        [UIFieldInit("FeedWriteNode")]
        public GameObject FeedWriteNode;
        [UIFieldInit("DeleteNode")]
        public GameObject DeleteNode;

        [UIFieldInit("Deletedelet")]
        public ButtonEx Deletedelet;
        [UIFieldInit("Deleteback")]
        public ButtonEx Deleteback;

        [UIFieldInit("DeleteScrollView")]
        public SuperScrollView.LoopListView DeleteScrollView;

        private List<string> WoInfoIdx;
        protected override void OnAwake()
        {
            WoInfoIdx = new List<string>();
            Deletedelet.onClick.Add(() =>
            {
                GameDocument.Instance.FeedbackManager.DeleteWoInfo(WoInfoIdx,()=> 
                {
                    WoInfoIdx.Clear();
                    OnShow();
                });
              
            });
            Deleteback.onClick.Add(() =>
            {
                HistoryNode.SetActive(true);
                DeleteNode.SetActive(false);
            });
        }

        protected override void OnShow()
        {
            DeleteScrollView.UpdateList<WoInfo, RoleFeedbackDeleteItem>(this, GameDocument.Instance.FeedbackManager.HistoryInfo, (item) =>
            {
                item.ClickAction = ItemClick;
                item.SetState(WoInfoIdx);
            });
        }


        private void ItemClick(WoInfo info, bool flag)
        {
            if (flag && !WoInfoIdx.Contains(info.woId))
            {
                WoInfoIdx.Add(info.woId);
            }
            else
            {
                WoInfoIdx.Remove(info.woId);
            }
        }
    }
}
