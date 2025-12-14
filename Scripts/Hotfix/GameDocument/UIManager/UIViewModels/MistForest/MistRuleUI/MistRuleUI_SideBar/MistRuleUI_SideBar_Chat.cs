using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using static GameClass.UI.LinkImageText;
using System.Collections.Generic;
using System;
using System.Linq;

namespace ETHotfix
{
    public class MistRuleUI_SideBar_Chat : UIControllerBase
    {
        [UIFieldInit("ChatScrollView")]
        public UnityEngine.UI.ScrollRect ChatScrollView_ScrollRect;
        [UIFieldInit("ChatScrollView")]
        public SuperScrollView.LoopListView ChatScrollView_LoopListView;
        [UIFieldInit("SendButton")]
        public UnityEngine.UI.Image SendButton_Image;
        [UIFieldInit("SendButton")]
        public ButtonEx SendButton_ButtonEx;
        [UIFieldInit("FaceBtn")]
        public UnityEngine.UI.Image FaceBtn_Image;
        [UIFieldInit("FaceBtn")]
        public ButtonEx FaceBtn_ButtonEx;
        [UIFieldInit("PasteBtn")]
        public UnityEngine.UI.Image PasteBtn_Image;
        [UIFieldInit("PasteBtn")]
        public ButtonEx PasteBtn_ButtonEx;
        [UIFieldInit("InputField")]
        public UnityEngine.UI.Image InputField_Image;
        [UIFieldInit("InputField")]
        public UnityEngine.UI.InputField InputField_InputField;
        [UIFieldInit("InputField")]
        public InputDelEmoji InputField_InputDelEmoji;
        [UIFieldInit("emo")]
        public UnityEngine.GameObject emo;
        [UIFieldInit("ChatTypeBtn")]
        public List<ETHotfix.MistRuleUI_SideBar_ChatTypeItem> ChatTypeBtn_MistForestBattleUI_ChatTypeItem;
        [UIFieldInit("OperatNode")]
        public UnityEngine.GameObject OperatNode;
        [UIFieldInit("ToNewMessageBtn")]
        public UnityEngine.UI.Image ToNewMessageBtn_Image;
        [UIFieldInit("ToNewMessageBtn")]
        public ButtonEx ToNewMessageBtn_ButtonEx;
        [UIFieldInit("ToNewMessageText")]
        public UnityEngine.UI.Text ToNewMessageText;


        private ChatemoController emoControll;
        private ChatTypeEnum chatType;
        private bool isShow;

        private Vector2 inputField_Image_PerfabSize = Vector2.zero;
        private Vector2 InputField_Image_PerfabSize
        {
            get
            {
                if(inputField_Image_PerfabSize == Vector2.zero)
                {
                    inputField_Image_PerfabSize = InputField_Image.rectTransform.sizeDelta;
                }
                return inputField_Image_PerfabSize;
            }
        }

        protected override void OnAwake()
        {
            FaceBtn_ButtonEx.onClick.Add(() =>
            {
                if (emoControll == null)
                {
                    emoControll = CreateChildController<ChatemoController>(UIControllerBase.AssetList.Chatemo, emo.transform);
                    emoControll.ClickEmoAction = EmoItemClick;
                }
                else
                {
                    emo.gameObject.SetActive(!emo.gameObject.activeSelf);
                }
            });
            SendButton_ButtonEx.onClick.Add(() =>
            {
                string channel = string.Empty;
                if (chatType == ChatTypeEnum.All)
                {
                    channel = GameDocument.Instance.MistBattleManager.MistChatChannle;
                }
                else if (chatType == ChatTypeEnum.Team && GameDocument.Instance.MistBattleManager.MistEnv.IsInTeam)
                {
                    channel = GameDocument.Instance.MistBattleManager.MistChatChannle + GameDocument.Instance.MistBattleManager.MistEnv.TeamId;
                }
                GameDocument.Instance.ChatManager.SendMsgWorldChatServices(channel, InputField_InputField.text, () => { InputField_InputField.text = string.Empty; });
            });
            PasteBtn_ButtonEx.onClick.Add(() =>
            {
                string channel = string.Empty;
                if (chatType == ChatTypeEnum.All)
                {
                    channel = GameDocument.Instance.MistBattleManager.MistChatChannle;
                }
                else if (chatType == ChatTypeEnum.Team && GameDocument.Instance.MistBattleManager.MistEnv.IsInTeam)
                {
                    channel = GameDocument.Instance.MistBattleManager.MistChatChannle + GameDocument.Instance.MistBattleManager.MistEnv.TeamId;
                }
                if (!string.Empty.Equals(GameDocument.Instance.ChatManager.CopyString))
                {
                    GameDocument.Instance.ChatManager.SendMsgWorldChatServices(channel, GameDocument.Instance.ChatManager.CopyString, () => { }, true);
                }
            });

            ToNewMessageBtn_ButtonEx.onClick.Add(() =>
            {
                ToNewMessage();
            });

            foreach (var item in ChatTypeBtn_MistForestBattleUI_ChatTypeItem)
            {
                item.action = ChatTypeClick;
            }
            chatType = ChatTypeEnum.All;
            isShow = false;
            foreach (var item in ChatTypeBtn_MistForestBattleUI_ChatTypeItem)
            {
                item.gameObject.SetActive(item.chatTypeEnum == chatType);
            }
        }

        private void ChatTypeClick(ChatTypeEnum chatTypeEnum, bool isShowTips = true)
        {
            if (GameDocument.Instance.MistBattleManager.MistEnv.IsInTeam)
            {
                if (chatType == chatTypeEnum)
                {
                    if (isShow)
                    {
                        foreach (var item in ChatTypeBtn_MistForestBattleUI_ChatTypeItem)
                        {
                            item.gameObject.SetActive(item.chatTypeEnum == chatTypeEnum);
                            isShow = false;
                        }
                    }
                    else
                    {
                        foreach (var item in ChatTypeBtn_MistForestBattleUI_ChatTypeItem)
                        {
                            item.gameObject.SetActive(true);
                            isShow = true;
                        }
                    }
                }
                else
                {
                    foreach (var item in ChatTypeBtn_MistForestBattleUI_ChatTypeItem)
                    {
                        item.gameObject.SetActive(item.chatTypeEnum == chatTypeEnum);
                    }
                    isShow = false;
                    chatType = chatTypeEnum;
                }
            }
            else
            {
                foreach (var item in ChatTypeBtn_MistForestBattleUI_ChatTypeItem)
                {
                    if (GameDocument.Instance.MistBattleManager.CurrentMapRule == ETModel.Proto.EnumMistRuleKind.EmrkMaze||
                        GameDocument.Instance.MistBattleManager.CurrentMapRule == ETModel.Proto.EnumMistRuleKind.EmrkGhostBuster)
                    {
                        item.gameObject.SetActive(false);
                        InputField_Image.rectTransform.sizeDelta = InputField_Image_PerfabSize + new Vector2(56.26f, 0);
                    }
                    else
                    {
                        item.gameObject.SetActive(item.chatTypeEnum == chatTypeEnum);
                        InputField_Image.rectTransform.sizeDelta = InputField_Image_PerfabSize;
                    }
                    isShow = false;
                }
                chatType = chatTypeEnum;
                if (isShowTips)
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[647]);
                }
            }

        }

        private void EmoItemClick(string name)
        {


            InputField_InputField.text = InputField_InputField.text + $"::{name}::";
            emo.gameObject.SetActive(!emo.gameObject.activeSelf);
            // GameDocument.Instance.ChatManager.SendMessageWorld($"::{name}::", () => { emo.gameObject.SetActive(!emo.gameObject.activeSelf); });

        }
        protected async override void OnShow()
        {
            GameDocument.Instance.ChatManager.OnWorldMessageUpdate += MessageMessageUpdate;
            await Awaiters.NextFrame;
            MessageMessageUpdate(GameDocument.Instance.MistBattleManager.MistChatChannle);
            if (!GameDocument.Instance.MistBattleManager.MistEnv.IsInTeam)
            {
                ChatTypeClick(ChatTypeEnum.All, false);
            }
            ToNewMessageBtn_ButtonEx.gameObject.SetActive(false);
            PasteBtn_ButtonEx.gameObject.SetActive(GameDocument.Instance.MistBattleManager.CurrentMapRule == ETModel.Proto.EnumMistRuleKind.EmrkMaze);
            //ChatScrollView_LoopListView.mOnDragingAction = Draging;
        }

        private void MessageMessageUpdate(string ChannelId)
        {
            var MessageList = new List<Message>();
            MessageList.AddRange(GameDocument.Instance.ChatManager.GetMessageIdx(GameDocument.Instance.MistBattleManager.MistChatChannle));
            if (GameDocument.Instance.MistBattleManager.MistEnv.IsInTeam)
            {
                var TeamMessageList = GameDocument.Instance.ChatManager.GetMessageIdx(GameDocument.Instance.MistBattleManager.MistChatChannle + GameDocument.Instance.MistBattleManager.MistEnv.TeamId);
                MessageList.AddRange(TeamMessageList);
                MessageList = MessageList.OrderBy(s => s.sendTime).ToList();
            }
            MessageList.RemoveAll(s => s.sender == null);
            var list = ChatScrollView_LoopListView.UpdateList<Message, MistRuleUI_SideBar_ChatItem>(this, MessageList, (item) =>
            {
                item.LeftText.OnClickHref = ClickHref;
                item.clickAction = ClickChatMessage;
                item.isShowChangeAction = isShowChange;
            }, false);
            bool flag = ChatScrollView_LoopListView.ScrollRect != null && ChatScrollView_LoopListView.ScrollRect.verticalNormalizedPosition <= 0.2;
            var view = GameDocument.Instance.UIManager.GetUIViewModel<OperatView>();
            if (view != null && view.UIState == EnumViewState.Shown)
            {
                flag = false;
            }
            if (flag)
            {
                MessageList.ForEach(s => s.isShow = true);
                ChatScrollView_LoopListView.MovePanelToItemIndex(MessageList.Count - 1, 0);
            }
            else
            {
                var newMessageCount = MessageList.Where(s => s.isShow == false).Count();
                ToNewMessageBtn_ButtonEx.gameObject.SetActive(newMessageCount > 0);
                if (newMessageCount > 0)
                {
                    ToNewMessageText.text = string.Format(GameDocument.Instance.StrLib[415], newMessageCount);
                }
            }
        }
        private void isShowChange()
        {
            var MessageList = new List<Message>();
            MessageList.AddRange(GameDocument.Instance.ChatManager.GetMessageIdx(GameDocument.Instance.MistBattleManager.MistChatChannle));
            if (GameDocument.Instance.MistBattleManager.MistEnv.IsInTeam)
            {
                var TeamMessageList = GameDocument.Instance.ChatManager.GetMessageIdx(GameDocument.Instance.MistBattleManager.MistChatChannle + GameDocument.Instance.MistBattleManager.MistEnv.TeamId);
                MessageList.AddRange(TeamMessageList);
                MessageList = MessageList.OrderBy(s => s.sendTime).ToList();
            }
            MessageList.RemoveAll(s => s.sender == null);
            var newMessageCount = MessageList.Where(s => s.isShow == false).Count();
            ToNewMessageBtn_ButtonEx.gameObject.SetActive(newMessageCount > 0);
            if (newMessageCount > 0)
            {
                ToNewMessageText.text = string.Format(GameDocument.Instance.StrLib[415], newMessageCount);
            }
        }
        private void ToNewMessage()
        {
            ToNewMessageBtn_ButtonEx.gameObject.SetActive(false);

            var MessageList = new List<Message>();
            MessageList.AddRange(GameDocument.Instance.ChatManager.GetMessageIdx(GameDocument.Instance.MistBattleManager.MistChatChannle));
            if (GameDocument.Instance.MistBattleManager.MistEnv.IsInTeam)
            {
                var TeamMessageList = GameDocument.Instance.ChatManager.GetMessageIdx(GameDocument.Instance.MistBattleManager.MistChatChannle + GameDocument.Instance.MistBattleManager.MistEnv.TeamId);
                MessageList.AddRange(TeamMessageList);
                MessageList = MessageList.OrderBy(s => s.sendTime).ToList();
            }
            MessageList.RemoveAll(s => s.sender == null);
            ChatScrollView_LoopListView.SetListItemCount(MessageList.Count, false);
            var newMessage = MessageList.FirstOrDefault(s => s.isShow == false);
            var newMessageCount = MessageList.Where(s => s.isShow == false).Count();
            ToNewMessageBtn_ButtonEx.gameObject.SetActive(newMessageCount > 0);
            if (newMessageCount > 0)
            {
                ToNewMessageText.text = string.Format(GameDocument.Instance.StrLib[415], newMessageCount);
            }
            var newIndex = MessageList.IndexOf(newMessage);
            newIndex = newIndex >= MessageList.Count ? MessageList.Count - 1 : newIndex;
            ChatScrollView_LoopListView.MovePanelToItemIndex(newIndex, 0);
        }

        private void ClickChatMessage(Message message)
        {
            if (message.sender.PlayerIdx.Equals(GameDocument.Instance.PlayerManager.PlayerId))
            {
                return;
            }
            var pos = GameDocument.Instance.UIManager.ScreenToWorldPos(Input.mousePosition);
            var view = GameDocument.Instance.UIManager.GetUIViewModel<OperatView>();
            if (view == null || view != null && view.UIState == EnumViewState.Hidden)
            {
                GameDocument.Instance.UIManager.ShowUI<OperatView>().SetData(message, pos);
            }
            else if (view != null && view.UIState == EnumViewState.Shown)
            {
                view.Hide();
            }
        }
        protected override void OnHide()
        {
            GameDocument.Instance.ChatManager.OnWorldMessageUpdate -= MessageMessageUpdate;
        }


        private void ClickHref(HrefInfo info)
        {
            try
            {
                if (info.id.Equals("0"))
                {
                    var view = GameDocument.Instance.UIManager.ShowUI<OtherPetInforView>();
                    view.SetInfo(info.extra);
                }
                else if (info.id.Equals("1"))
                {
                    var view = GameDocument.Instance.UIManager.ShowUI<OtherRuneView>();
                    view.SetRuneInfo(info.extra);
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString());
            }
        }
    }
}
