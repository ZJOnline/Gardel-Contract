using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using static GameClass.UI.LinkImageText;
using System;
using System.Text;

namespace ETHotfix
{
    public class FriendViewChatNode : UIControllerBase
    {
        [UIFieldInit("SendButton")]
        public Button SendButton;

        [UIFieldInit("FaceBtn")]
        public Button FaceBtn;

        [UIFieldInit("PasteBtn")]
        public Button PasteBtn;

        [UIFieldInit("InputField")]
        public InputField inputStr;

        [UIFieldInit("ScrollView")]
        public SuperScrollView.LoopListView ScrollView_LoopListView;

        [UIFieldInit("emo")]
        public GameObject emoGo;

        private FriendInfo CurInfo;
        private ChatemoController emoControll;
        protected override void OnAwake()
        {
            SendButton.onClick.Add(() =>
            {
                GameDocument.Instance.ChatManager.SendMsgPrivateChatServices(CurInfo.BaseInfo.PlayerIdx, inputStr.text, () =>
                 {
                     inputStr.text = string.Empty;
                 });
            });
            FaceBtn.onClick.Add(() => {
                if (emoControll == null)
                {
                    emoControll = CreateChildController<ChatemoController>(UIControllerBase.AssetList.Chatemo, emoGo.transform);
                    emoControll.ClickEmoAction = EmoItemClick;
                }
                emoGo.SetActive(!emoGo.activeSelf); });
            PasteBtn.onClick.Add(() =>
            {
                GameDocument.Instance.ChatManager.SendMsgPrivateChatServices(CurInfo.BaseInfo.PlayerIdx, GameDocument.Instance.ChatManager.CopyString, () =>
                {
                    inputStr.text = string.Empty;
                },true);
            });
        }

        protected override void OnShow()
        {
            emoGo.SetActive(false);
            GameDocument.Instance.ChatManager.OnFriendMessageUpdate += FriendViewChatNode_OnFriendMessageUpdate;
            //InitEmo();
        }

        //private void InitEmo()
        //{
        //    List<string> emoStr = new List<string>();
        //    foreach (var item in GameDocument.Instance.ChatManager.GetAllEmojiConfig())
        //    {
        //        emoStr.Add(item.emojires);
        //    }
        //    EmoScrollView_LoopListView.UpdateList<string, EmoItem>(this, emoStr, (item) =>
        //            {
        //                item.ClickAction = EmoItemClick;
        //            });

        //}
        private void EmoItemClick(string name)
        {
            inputStr.text = inputStr.text + $"::{name}::";
            emoGo.SetActive(!emoGo.activeSelf);
           // GameDocument.Instance.ChatManager.SendMessageFriend(CurInfo.BaseInfo.PlayerIdx, $"::{name}::", () => { emoGo.SetActive(!emoGo.activeSelf); });
        }



        public void SetFrinedInfo(FriendInfo info)
        {
            CurInfo = info;
            FriendViewChatNode_OnFriendMessageUpdate(info.BaseInfo.PlayerIdx);
        }
        private void FriendViewChatNode_OnFriendMessageUpdate(string idx)
        {
            if (CurInfo.BaseInfo.PlayerIdx.Equals(idx)||GameDocument.Instance.PlayerManager.PlayerId.Equals(idx))
            {
                var messageList = GameDocument.Instance.ChatManager.GetMessageIdx(CurInfo.BaseInfo.PlayerIdx);
                if (CurInfo.isReadMessage == false)
                {
                    CurInfo.isReadMessage = true;
                    GameDocument.Instance.RedNoticeManager.SetNodeStateFalse(RedTreeNodeName.FRIENDMESSAGE_LEAF, CurInfo.BaseInfo.PlayerIdx);
                    //GameDocument.Instance.FriendManager.RaiseOnFriendUpdate();
                }
                ScrollView_LoopListView.UpdateList<Message, MessageItem>(this, messageList, (item) =>
                {
                    item.LeftText.OnClickHref = ClickHref;
                    item.RightText.OnClickHref = ClickHref;
                });
                Canvas.ForceUpdateCanvases();
                if (messageList.Count > 0)
                {
                    ScrollView_LoopListView.MovePanelToItemIndex(messageList.Count - 1, 0);
                }
            }
        }

        protected override void OnHide()
        {
            GameDocument.Instance.ChatManager.OnFriendMessageUpdate -= FriendViewChatNode_OnFriendMessageUpdate;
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
    }
}
