using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using UnityEngine.UI;

namespace ETHotfix
{
    public class RoleFeedbackWrite : UIControllerBase
    {
        [UIFieldInit("HistoryNode")]
        public GameObject HistoryNode;
        [UIFieldInit("IssueDetailsNode")]
        public GameObject IssueDetailsNode;
        [UIFieldInit("FeedWriteNode")]
        public GameObject FeedWriteNode;
        [UIFieldInit("DeleteNode")]
        public GameObject DeleteNode;

        [UIFieldInit("FeedWritesubmit")]
        public ButtonEx FeedWritesubmit;
        [UIFieldInit("FeedWriteback")]
        public ButtonEx FeedWriteback;
        [UIFieldInit("DetailsInputField")]
        public InputField DetailsInputField;
        [UIFieldInit("TitleInputField")]
        public InputField TitleInputField;

        protected override void OnAwake()
        {
            FeedWritesubmit.onClick.Add(() => 
            {
                if (TitleInputField.text.Length>0&& DetailsInputField.text.Length > 0)
                {
                    GameDocument.Instance.FeedbackManager.Submit(TitleInputField.text, DetailsInputField.text,()=>
                        {
                            HistoryNode.SetActive(true);
                            FeedWriteNode.SetActive(false);
                        });
                }
                else
                {
                    if (TitleInputField.text.Length <=0)
                    {
                        TipsView.ShowTipsView(GameDocument.Instance.StrLib[66]);
                    }
                    else if (DetailsInputField.text.Length <= 0)
                    {
                        TipsView.ShowTipsView(GameDocument.Instance.StrLib[67]);
                    }
                }
            });
            FeedWriteback.onClick.Add(() => 
            {
                HistoryNode.SetActive(true);
                FeedWriteNode.SetActive(false);
            });
        }

        protected override void OnShow()
        {
            TitleInputField.text = string.Empty;
            DetailsInputField.text = string.Empty;
        }


    }
}