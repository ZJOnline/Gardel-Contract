using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;

namespace ETHotfix
{
    public class CompareInviteFriendItem : UIControllerBase, IUIPool<FriendInfo>
    {
        [UIFieldInit("FriendItem")]
        public CImage FriendItem_Image;
        [UIFieldInit("FriendItem")]
        public ButtonEx FriendItem_ButtonEx;
        [UIFieldInit("Image_Head")]
        public CImage Image_Head;
        [UIFieldInit("TextName")]
        public GameClass.UI.LocalizationTextEx TextName;

        public Action clickaction;

        public FriendInfo data { get; private set; }

        protected override void OnAwake()
        {
            FriendItem_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.ChatManager.SetCopy(3, GameDocument.Instance.StrLib[100010088], "#51c655", GameDocument.Instance.CompareFightManager.SelfRoom.Id);
                GameDocument.Instance.ChatManager.SendMsgPrivateChatServices(data.BaseInfo.PlayerIdx, GameDocument.Instance.ChatManager.CopyString, () =>
                {
                    
                }, true);
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[100010089]);
                clickaction?.Invoke();
            });
        }

        protected override void OnShow()
        {
        }

        public void PoolSetData(FriendInfo _data)
        {
            data = _data;
            var head = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.Head>()["id"][data.BaseInfo.AvatarId];
            Image_Head.SetSprite(head.icon);
            TextName.text = data.BaseInfo.PlayerName;
        }
    }
}
