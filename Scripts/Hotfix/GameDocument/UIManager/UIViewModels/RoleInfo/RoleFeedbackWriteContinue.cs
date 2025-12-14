using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using UnityEngine.UI;
using ETHotfix.GameManager;

namespace ETHotfix
{
    public class RoleFeedbackWriteContinue : UIControllerBase
    {
        [UIFieldInit("HistoryNode")]
        public GameObject HistoryNode;
        [UIFieldInit("IssueDetailsNode")]
        public RoleFeedbackDetails IssueDetailsNode;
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

        private WoInfoDetail CurDetailInfo;
        protected override void OnAwake()
        {
            FeedWriteback.onClick.Add(() =>
            {
                IssueDetailsNode.SetWoInfo(CurDetailInfo.woInfo);
                gameObject.SetActive(false);
            });
            FeedWritesubmit.onClick.Add(() =>
            {

                if (DetailsInputField.text.Length <= 0)
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[67]);
                }
                else
                {
                    GameDocument.Instance.FeedbackManager.ContinueSubmit(CurDetailInfo.woInfo.woId, DetailsInputField.text, () =>
                    {
                        gameObject.SetActive(false);
                        HistoryNode.SetActive(true);

                    });
                }
            });
        }

        protected override void OnShow()
        {
            DetailsInputField.text = string.Empty;
        }


        public void SetData(WoInfoDetail woInfo)
        {
            CurDetailInfo = woInfo;
            gameObject.SetActive(true);
            TitleInputField.text = woInfo.qutitle;
            TitleInputField.interactable = false;
            DetailsInputField.text = string.Empty;
        }

    }


}
