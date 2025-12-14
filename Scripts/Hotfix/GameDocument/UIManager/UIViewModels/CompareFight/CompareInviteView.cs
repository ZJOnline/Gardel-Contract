using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    [UIViewModel("CompareInviteView", EnumUIType.Window)]
    public partial class CompareInviteView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
            ButtonWorld_ButtonEx.onClick.Add(OnInviteWorld);
            ButtonFriend_ButtonEx.onClick.Add(OnInviteFriend);
            ButtonReturn_ButtonEx.onClick.Add(() =>
            {
                ShowButton();
            });
        }

        protected override void OnShow()
        {
            ShowButton();
        }

        private void ShowButton(bool b = true)
        {
            ButtonWorld_ButtonEx.gameObject.SetActive(b);
            ButtonFriend_ButtonEx.gameObject.SetActive(b);
            Friends.gameObject.SetActive(!b);
        }

        private void OnInviteWorld()
        {
            GameDocument.Instance.ChatManager.SetCopy(3, string.Format(GameDocument.Instance.StrLib[100010085], GameDocument.Instance.PlayerManager.PlayerName), "#51c655",
                GameDocument.Instance.CompareFightManager.SelfRoom.Id);
            GameDocument.Instance.ChatManager.SendMsgWorldChatServices(ChatManager.WordIdx, GameDocument.Instance.ChatManager.CopyString, () => { }, true);
            TipsView.ShowTipsView(GameDocument.Instance.StrLib[100010086]);
            Hide();
        }

        private void OnInviteFriend()
        {
            if (GameDocument.Instance.FriendManager.Friends.Count == 0)
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[100010087]);
            }
            else
            {
                ShowButton(false);
                Content_UIControlPool.UpdateList<FriendInfo, CompareInviteFriendItem>(GameDocument.Instance.FriendManager.Friends, (item) =>
                {
                    item.clickaction = OnChooseFriend;
                });
            }
        }

        private void OnChooseFriend()
        {
            Hide();
        }
    }
}
