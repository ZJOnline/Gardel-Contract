using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using DG.Tweening;
using static GameClass.UI.LinkImageText;
using System;
using System.Linq;
using System.Collections.Generic;

namespace ETHotfix
{
    [UIViewModel("TheWarChatView", EnumUIType.Window)]
    public partial class TheWarChatView : UIViewModelBase
    {
        private ChatemoController emoControll;
        private List<Message> MessageList;

        protected override void OnAwake()
        {

            FaceBtn_ButtonEx.onClick.Add(() =>
            {
                if (emoControll == null)
                {
                    emoControll = CreateChildController<ChatemoController>(UIControllerBase.AssetList.Chatemo, Chatemogo.transform);
                    emoControll.ClickEmoAction = EmoItemClick;
                }
                Chatemogo.gameObject.SetActive(!Chatemogo.gameObject.activeSelf);
            });
            ToNewMessageBtn_ButtonEx.onClick.Add(() =>
            {
                ToNewMessage();
            });
            PasteBtn_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.ChatManager.SendMsgWorldChatServices(GameDocument.Instance.TheWarManager.Environment.RoomIdx, GameDocument.Instance.ChatManager.TheWarCopyString, () => { }, true, true, GameDocument.Instance.TheWarManager.Environment.PlayerJobTileManul.JobTileLevel.ToString());
            });
            SendButton_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.ChatManager.SendMsgWorldChatServices(GameDocument.Instance.TheWarManager.Environment.RoomIdx, InputField_InputField.text, () => { InputField_InputField.text = string.Empty; }, false, true, GameDocument.Instance.TheWarManager.Environment.PlayerJobTileManul.JobTileLevel.ToString());

            });

        }
        private void ToNewMessage()
        {
            var newMessage = MessageList.FirstOrDefault(s => s.isShow == false);
            var newMessageCount = MessageList.Where(s => s.isShow == false).Count();
            ToNewMessageBtn_ButtonEx.gameObject.SetActive(newMessageCount > 0);
            if (newMessageCount > 0)
            {
                ToNewMessageText.text = string.Format(GameDocument.Instance.StrLib[415], newMessageCount);
            }
            var newIndex = MessageList.IndexOf(newMessage);
            newIndex = newIndex >= MessageList.Count ? MessageList.Count - 1 : newIndex;
            ScrollView_LoopListView.MovePanelToItemIndex(newIndex, 0);
        }
        private void EmoItemClick(string name)
        {
            InputField_InputField.text = InputField_InputField.text + $"::{name}::";
            Chatemogo.gameObject.SetActive(!Chatemogo.gameObject.activeSelf);
        }
        protected override void OnShow()
        {
            GameDocument.Instance.ChatManager.OnWorldMessageUpdate += ChatMessageView_OnWorldMessageUpdate;
            ChatMessageView_OnWorldMessageUpdate(GameDocument.Instance.TheWarManager.Environment.RoomIdx);
        }

        protected override void OnHide()
        {
            GameDocument.Instance.ChatManager.OnWorldMessageUpdate -= ChatMessageView_OnWorldMessageUpdate;
        }

        private void ChatMessageView_OnWorldMessageUpdate(string ChannelId)
        {
            GameDocument.Instance.RedNoticeManager.SetNodeStateFalse(RedTreeNodeName.THEWAR_MSGBTN_LEAF);
            MessageList = GameDocument.Instance.ChatManager.GetMessageIdx(GameDocument.Instance.TheWarManager.Environment.RoomIdx);
            bool falg = false;
            if (ScrollView_LoopListView.ScrollRect != null && ScrollView_LoopListView.ScrollRect.verticalNormalizedPosition <= 0.2)
            {
                falg = true;
            }
            var list = ScrollView_LoopListView.UpdateList<Message, TheWarChatMessageItem>(this, MessageList, (item) =>
            {
                item.LeftText.OnClickHref = ClickHref;
                item.RightText.OnClickHref = ClickHref;
                item.isShowChangeAction = isShowChange;
            });
            ToNewMessageBtn_ButtonEx.gameObject.SetActive(false);
            if (MessageList.Count > 0)
            {
                if (falg)
                {
                    MessageList.ForEach(s => s.isShow = true);
                    ScrollView_LoopListView.MovePanelToItemIndex(MessageList.Count - 1, 0);
                }
                else
                {
                    isShowChange();
                }
            }
        }

        private void isShowChange()
        {
            var newMessageCount = MessageList.Where(s => s.isShow == false).Count();
            ToNewMessageBtn_ButtonEx.gameObject.SetActive(newMessageCount > 0);
            if (newMessageCount > 0)
            {
                ToNewMessageText.text = string.Format(GameDocument.Instance.StrLib[415], newMessageCount);
            }
        }

        private void ClickHref(HrefInfo info)
        {
            try
            {
                if (info.id.Equals("0"))
                {

                }
                else if (info.id.Equals("1"))
                {
                    if (TheWarMapController.Instance == null) return;

                    var temp = info.extra.Split('|');
                    int.TryParse(temp[0], out int x);
                    int.TryParse(temp[1], out int y);

                    UnityEngine.Vector2Int cellPos = new UnityEngine.Vector2Int(x, y);

                    TheWarMapController.Instance.CameraJumpToTile(cellPos);
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString());
            }
        }
        protected override void OnWillShow()
        {
            ILDotween.To(() => ImageNode.rectTransform.anchoredPosition3D.x, (x) =>
            { ImageNode.rectTransform.anchoredPosition3D = new Vector3(x, ImageNode.rectTransform.anchoredPosition3D.y, ImageNode.rectTransform.anchoredPosition3D.z); }
            , 0, 0.2f).SetEase(Ease.InQuad);

        }
        protected override async ETTask OnWillHide()
        {
            ILDotween.To(() => ImageNode.rectTransform.anchoredPosition3D.x, (x) =>
            { ImageNode.rectTransform.anchoredPosition3D = new Vector3(x, ImageNode.rectTransform.anchoredPosition3D.y, ImageNode.rectTransform.anchoredPosition3D.z); }
            , -ImageNode.rectTransform.rect.width, 0.2f).SetEase(Ease.InQuad);
            await 0.2f;
        }
    }
}
