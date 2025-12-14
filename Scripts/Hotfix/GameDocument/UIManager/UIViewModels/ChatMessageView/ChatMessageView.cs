using DG.Tweening;
using ETHotfix.GameManager;
using ETModel;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;
using static GameClass.UI.LinkImageText;

namespace ETHotfix
{
    [UIViewModel("ChatMessageView", EnumUIType.Window)]
    public partial class ChatMessageView : UIViewModelBase
    {
        private ChatManager ChatManager;
        private Toggle CurSelectToggle;
        private ChatemoController emoControll;
        private List<Message> MessageList;
        IChatChannel chatChannel;
        protected override void OnAwake()
        {
            Mask.Alpha = 0f;
            SendButton_ButtonEx.onClick.Add(() =>
            {
                if (!string.IsNullOrEmpty(ChannelId))
                {
                    GameDocument.Instance.ChatManager.SendMsgWorldChatServices(ChannelId, InputField_InputField.text, () => { InputField_InputField.text = string.Empty; }, false, IsCrossServer);

                }
                // GameDocument.Instance.ChatManager.SendMessageWorld(InputField_InputField.text, () => { InputField_InputField.text = string.Empty; });
            });
            Word_Toggle.onValueChanged.Add((isOn) =>
            {
                if (isOn)
                {
                    onValueChanged(Word_Toggle);
                }
            });
            System_Toggle.onValueChanged.Add((isOn) =>
            {
                if (isOn)
                {
                    onValueChanged(System_Toggle);
                }
            });

            ChatChannel_Toggle.onValueChanged.Add((isOn) =>
            {
                if (isOn)
                {
                    onValueChanged(ChatChannel_Toggle);
                }
            });

            FaceBtn_ButtonEx.onClick.Add(() =>
            {
                if (emoControll == null)
                {
                    emoControll = CreateChildController<ChatemoController>(UIControllerBase.AssetList.Chatemo, emo.transform);
                    emoControll.ClickEmoAction = EmoItemClick;
                }
                emo.gameObject.SetActive(!emo.gameObject.activeSelf);
            });
            ToNewMessageBtn_ButtonEx.onClick.Add(() =>
            {
                ToNewMessage();
            });
            PasteBtn_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.ChatManager.SendMsgWorldChatServices(ChannelId, GameDocument.Instance.ChatManager.CopyString, () => { }, true, IsCrossServer);
            });

            //InputField_InputDelEmoji.onValidateInput = MyOnValidateInput;
        }


        private string ChannelId = string.Empty;
        private bool IsCrossServer = false;//是否是跨服
        private void onValueChanged(Toggle toggle)
        {
            CurSelectToggle = toggle;
            ScrollView_LoopListView.gameObject.SetActive(toggle == Word_Toggle || ChatChannel_Toggle == toggle);
            SystemScrollView_LoopListView.gameObject.SetActive(toggle == System_Toggle);

            if (toggle == Word_Toggle)
            {
                ChannelId = ChatManager.WordIdx;
                InputNode.gameObject.SetActive(true);
                ChatManager.NewWordMessage = false;
                IsCrossServer = false;
                GameDocument.Instance.RedNoticeManager.SetNodeStateFalse(RedTreeNodeName.WORDMSG_LEAF);
                ChatMessageView_OnWorldMessageUpdate(ChannelId);

            }
            else if (toggle == ChatChannel_Toggle)
            {
                GameDocument.Instance.RedNoticeManager.SetNodeStateFalse(RedTreeNodeName.CHANNELMSG_LEAF);
                InputNode.gameObject.SetActive(true);
                ChannelId = chatChannel.ChannelId;
                IsCrossServer = chatChannel.IsCrossServer;
                ChatMessageView_OnWorldMessageUpdate(ChannelId);
            }
            else
            {
                InputNode.gameObject.SetActive(false);
                ChatManager.NewSystemMessage = false;
                emo.gameObject.SetActive(false);
                IsCrossServer = false;
                ChatMessageView_OnSystemMessageUpdate();
            }
        }
        protected override void OnShow()
        {
            emo.gameObject.SetActive(false);
            ChatChannel_Toggle.gameObject.SetActive(false);
            ChatManager = GameDocument.Instance.ChatManager;
            ChatManager.OnSystemMessageUpdate += ChatMessageView_OnSystemMessageUpdate;
            ChatManager.OnWorldMessageUpdate += ChatMessageView_OnWorldMessageUpdate;

        }
        public void SetChannel(IChatChannel channel)
        {
            if (channel!=null)
            {
                chatChannel = channel;
                ChatChannelOffName_LocalizationText.text = GameDocument.Instance.StrLib[chatChannel.ChannelName];
                ChatChannelOnName_LocalizationText.text = GameDocument.Instance.StrLib[chatChannel.ChannelName];
                ChatChannelOnImage.SetSprite(chatChannel.ToggleOnChoesSprite);
                ChatChannelOffImage.SetSprite(chatChannel.ToggleOffChoesSprite);
                //ChannelcomRedPoint.SetPoint(RedTreeNodeName.CHANNELMSG_LEAF, channel.ChannelId);
                ChatChannel_Toggle.gameObject.SetActive(true);
                //Word_Toggle.isOn = false;
                ChatChannel_Toggle.isOn = true;
                onValueChanged(ChatChannel_Toggle);
            }
            else
            {
                Word_Toggle.isOn = true;
                onValueChanged(Word_Toggle);
            }
        }



        private void Draging()
        {
            if (CurSelectToggle == Word_Toggle || CurSelectToggle == ChatChannel_Toggle)
            {
                if (string.IsNullOrEmpty(ChannelId))
                {
                    return;
                }
                var MessageList = ChatManager.GetMessageIdx(ChannelId);
                var newMessageCount = MessageList.Where(s => s.isShow == false).Count();
                ToNewMessageBtn_ButtonEx.gameObject.SetActive(newMessageCount > 0);
                if (newMessageCount > 0)
                {
                    ToNewMessageText.text = string.Format(GameDocument.Instance.StrLib[415], newMessageCount);
                }
            }

        }

        //private void EmoInit()
        //{
        //    List<string> emoStr = new List<string>();
        //    foreach (var item in GameDocument.Instance.ChatManager.GetAllEmojiConfig())
        //    {
        //      emoStr.Add(item.emojires);
        //    }
        //    EmoScrollView_LoopListView.UpdateList<string, EmoItem>(this, emoStr, (item) =>
        //     {
        //         item.ClickAction = EmoItemClick;
        //     });

        //}
        private void EmoItemClick(string name)
        {
            Debug.Log(InputField_InputField.selectionFocusPosition);
            InputField_InputField.text = InputField_InputField.text + $"::{name}::";
            emo.gameObject.SetActive(!emo.gameObject.activeSelf);
            //GameDocument.Instance.ChatManager.SendMessageWorld($"::{name}::", () => { emo.gameObject.SetActive(!emo.gameObject.activeSelf); });

        }
        private void ChatMessageView_OnSystemMessageUpdate()
        {
            GameDocument.Instance.RedNoticeManager.SetNodeStateFalse(RedTreeNodeName.SYSTEMWORDMSG_LEAF);
            SystemScrollView_LoopListView.UpdateList<SystemMessage, SystemMessageItem>(this, ChatManager.SysMessageList);
            Canvas.ForceUpdateCanvases();
            NoSystemTip.gameObject.SetActive(ChatManager.SysMessageList.Count == 0);
            if (ChatManager.SysMessageList.Count > 0)
            {
                SystemScrollView_LoopListView.MovePanelToItemIndex(ChatManager.SysMessageList.Count - 1, 0);
            }
        }

        private void ChatMessageView_OnWorldMessageUpdate(string ChannelId)
        {
            //if (ChatManager.WordIdx.Equals(ChannelId))
            {
                MessageList = ChatManager.GetMessageIdx(ChannelId);
                bool falg = false;
                if (ScrollView_LoopListView.ScrollRect != null && ScrollView_LoopListView.ScrollRect.verticalNormalizedPosition <= 0.2)
                {
                    falg = true;
                }
                var list = ScrollView_LoopListView.UpdateList<Message, MessageItem>(this, MessageList, (item) =>
                {
                    item.LeftText.OnClickHref = ClickHref;
                    item.RightText.OnClickHref = ClickHref;
                    item.isShowChangeAction = isShowChange;
                }, falg);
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

                if (ChannelId.Equals(ChatManager.WordIdx))
                {
                    GameDocument.Instance.RedNoticeManager.SetNodeStateFalse(RedTreeNodeName.WORDMSG_LEAF);
                }
                else
                {
                    GameDocument.Instance.RedNoticeManager.SetNodeStateFalse(RedTreeNodeName.CHANNELMSG_LEAF);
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
        private async void ClickHref(HrefInfo info)
        {
            try
            {
                if (info.id.Equals("0"))
                {
                    var view = GameDocument.Instance.UIManager.ShowUI<OtherPetInforView>();
                    byte[] bytes = Convert.FromBase64String(info.extra);
                    view.SetInfo(Encoding.UTF8.GetString(bytes));
                }
                else if (info.id.Equals("1"))
                {
                    var view = GameDocument.Instance.UIManager.ShowUI<OtherRuneView>();
                    byte[] bytes = Convert.FromBase64String(info.extra);
                    view.SetRuneInfo(Encoding.UTF8.GetString(bytes));
                }
                else if (info.id.Equals("2"))
                {
                    byte[] bytes = Convert.FromBase64String(info.extra);
                    var configIdStr = Encoding.UTF8.GetString(bytes);
                    var configIds = configIdStr.Split('-');
                    var Inscripts = configIds[1].Split('|');
                    int.TryParse(configIds[0], out int configId);
                    if (configId != 0)
                    {
                        GameDocument.Instance.UIManager.ShowUI<PetGemAttributeTip>().SetData(new PetGemInfo(new Proto.Gem() { GemConfigId = configId, }), Inscripts);
                    }
                }
                else if (info.id.Equals("3"))
                {
                    byte[] bytes = Convert.FromBase64String(info.extra);
                    var roomid = Encoding.UTF8.GetString(bytes);
                    if (GameDocument.Instance.CompareFightManager.SelfRoom?.Id != roomid)
                    {
                        Debug.Log("进入切磋房间");
                        var petmap = GameDocument.Instance.CompareFightManager.GetSelfPetMap();
                        var skillmap = GameDocument.Instance.CompareFightManager.GetSelfSkillMap();
                        var b = await GameDocument.Instance.CompareFightManager.Send_CS_CrossArenaPvpJoin(roomid, true, petmap, skillmap);
                        if (b)
                        {
                            GameDocument.Instance.CompareFightManager.JumpToRoom();
                        }
                    }
                    else
                    {
                        Debug.Log("自己房间 不处理");
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString());
            }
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

        protected override void OnHide()
        {
            ChatManager.OnSystemMessageUpdate -= ChatMessageView_OnSystemMessageUpdate;
            ChatManager.OnWorldMessageUpdate -= ChatMessageView_OnWorldMessageUpdate;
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
