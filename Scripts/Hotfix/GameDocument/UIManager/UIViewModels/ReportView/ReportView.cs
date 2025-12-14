using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    [UIViewModel("ReportView", EnumUIType.Window)]
    public partial class ReportView : UIViewModelBase
    {

        private CommentTypeEnum commentType;
        private int linkId;
        private long commentId;

        private Message chatMessage;
        private CommentClientData commentClientData;
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(() => { Hide(); });
            Btn_Red_ButtonEx.onClick.Add(() =>
            {
                if (commentClientData != null)
                {
                    GameDocument.Instance.CommentManager.CommentReport(commentType, linkId, commentId, curSelect.enumReportType, InputField_InputField.text, () => { InputField_InputField.text = string.Empty; Hide(); });
                }
                else if (chatMessage != null)
                {
                    GameDocument.Instance.ChatManager.ChatReport(chatMessage.id.ToString(), chatMessage.sendText, chatMessage.sender.PlayerIdx, curSelect.enumReportType, InputField_InputField.text, () => { InputField_InputField.text = string.Empty; Hide(); });
                }
            });
            Btn_Blue_ButtonEx.onClick.Add(() => { Hide(); });
            foreach (var item in Toggle_ReportViewItem)
            {
                item.Toggle_Toggle.onValueChanged.Add((isOn) =>
                {
                    if (isOn)
                    {
                        onValueChanged(item);
                    }
                });
            }
        }
        private ReportViewItem curSelect;
        private void onValueChanged(ReportViewItem toggle)
        {
            InputField_InputField.interactable=toggle.enumReportType == EnumReportType.ErtOthers;
            if (toggle.enumReportType != EnumReportType.ErtOthers)
            {
                InputField_InputField.text = string.Empty;
            }
            curSelect = toggle;
        }

        protected override void OnShow()
        {

        }
        protected override void OnHide()
        {
            InputField_InputField.text = string.Empty;
            commentType = CommentTypeEnum.CteNull;
            commentClientData = null;
            chatMessage = null;
        }

        public void SetData(CommentTypeEnum commentType, int linkId, CommentClientData data)
        {
            commentClientData = data;
            Content.text = data.CommentStr;
            Name.text = data.PlayerInfo.PlayerName;
            Toggle_ReportViewItem[0].Toggle_Toggle.isOn = true;
            onValueChanged(Toggle_ReportViewItem[0]);
            commentId = data.CommentId;
            this.commentType = commentType;
            this.linkId = linkId;
        }

        public void SetData(Message message)
        {
            chatMessage = message;
            Content.text = message.sendText;
            Name.text = message.sender.Name;
            Toggle_ReportViewItem[0].Toggle_Toggle.isOn = true;
            onValueChanged(Toggle_ReportViewItem[0]);
        }
    }
}
