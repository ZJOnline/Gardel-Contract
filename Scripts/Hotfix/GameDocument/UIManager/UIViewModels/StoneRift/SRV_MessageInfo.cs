using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;

namespace ETHotfix
{
    public class SRV_MessageInfo : UIControllerBase
    {
        [UIFieldInit("ButtonMsg")]
        public CImage ButtonMsg_Image;
        [UIFieldInit("ButtonMsg")]
        public ButtonEx ButtonMsg_ButtonEx;
        [UIFieldInit("ScrollView")]
        public UnityEngine.UI.ScrollRect ScrollView_ScrollRect;
        [UIFieldInit("ScrollView")]
        public SuperScrollView.LoopListView ScrollView_LoopListView;

        StoneRiftManager manager => GameDocument.Instance.StoneRiftManager;

        protected override void OnAwake()
        {
            ButtonMsg_ButtonEx.onClick.Add(OnClick_Msg);
        }

        protected override void OnShow()
        {
            manager.action_Message += OnUpdateMsg;
        }

        protected override void OnHide()
        {
            manager.action_Message -= OnUpdateMsg;
        }

        public void Init()
        {
            if (manager.CurSelfView)
            {
                UpdateMsgList(true, true);
            }
            else
            {
                ScrollView_LoopListView.UpdateList<StoneRiftMsg, SRV_MessageItem>(this, manager.WorldPlayerInfo.MsgInfoList, (item) =>
                {
                    item.SetParent(this);
                });
            }
        }

        public void LoadMore()
        {
            if (!manager.CurSelfView) return;
            UpdateMsgList(true, false);
        }

        private void OnClick_Msg()
        {
            //自己的矿区不能对自己留言
            if (!manager.CurSelfView)
            {
                GameDocument.Instance.UIManager.ShowUI<StoneRiftMessageView>();
            }
        }

        private void OnUpdateMsg()
        {
            if (!manager.CurSelfView) return;
            UpdateMsgList(false, true);
        }

        private async void UpdateMsgList(bool getnew, bool repos)
        {
            if (!manager.CurSelfView) return;
            var list = await manager.GetMsgList(manager.curpage, getnew);
            ScrollView_LoopListView.UpdateList<StoneRiftMsg, SRV_MessageItem>(this, list, (item) =>
            {
                item.SetParent(this);
            }, repos);
        }
    }
}
