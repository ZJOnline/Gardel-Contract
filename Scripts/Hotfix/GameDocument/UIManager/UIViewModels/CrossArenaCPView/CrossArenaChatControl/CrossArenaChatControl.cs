/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/12/17 11:13:58
* 文件名：CrossArenaChatControl
* 版本：V1.0.1
*
* 修改者： 时间： 
* 修改说明：
* ========================================================================
*/

using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using Excel;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    /// <summary>
    /// 擂台赛聊天
    /// </summary>
    public class CrossArenaChatControl : UIControllerBase, IUILateUpdator
    {
        [UIFieldInit("mask")]
        public UnityEngine.UI.RectMask2D mask;
        [UIFieldInit("chatMsgList")]
        public UnityEngine.UI.RectMask2D chatMsgList_RectMask2D;
        [UIFieldInit("chatMsgList")]
        public UnityEngine.UI.VerticalLayoutGroup chatMsgList_VerticalLayoutGroup;
        [UIFieldInit("chatMsgList")]
        public UnityEngine.UI.ContentSizeFitter chatMsgList_ContentSizeFitter;
        [UIFieldInit("chatMsgList")]
        public ETHotfix.UIControlPool chatMsgList_UIControlPool;
        [UIFieldInit("chatBtn")]
        public CImage chatBtn_Image;
        [UIFieldInit("chatBtn")]
        public ButtonEx chatBtn_ButtonEx;
        [UIFieldInit("inputField")]
        public CImage inputField_Image;
        [UIFieldInit("inputField")]
        public UnityEngine.UI.InputField inputField_InputField;
        [UIFieldInit("sendMsgBtn")]
        public CImage sendMsgBtn_Image;
        [UIFieldInit("sendMsgBtn")]
        public ButtonEx sendMsgBtn_ButtonEx;
        [UIFieldInit("sendMsgBtn")]
        public UnityEngine.UI.LayoutElement sendMsgBtn_LayoutElement;

        bool needUpdate = false;
        RectTransform maskRect;
        RectTransform chatMsgRect;
        SimpleUIBehaviour simpleUIBehaviour;
        CrossArenaCPManager manager;
        ChatManager chatManager;
        List<CpChatMsgData> cpChatMsgDatas = new List<CpChatMsgData>();
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.CrossArenaCPManager;
            chatManager = GameDocument.Instance.ChatManager;
            sendMsgBtn_ButtonEx.onClick.Add(OnSendMsg);
            simpleUIBehaviour = chatMsgList_UIControlPool.gameObject.GetComponent<SimpleUIBehaviour>();
            simpleUIBehaviour.SizeChangeAction += SimpleUIBehaviour_SizeChangeAction;
            maskRect = mask.rectTransform;
            chatMsgRect = chatMsgList_UIControlPool.gameObject.transform as RectTransform;
        }

        private void SimpleUIBehaviour_SizeChangeAction()
        {
            if (maskRect.sizeDelta.y < chatMsgRect.sizeDelta.y)
            {
                if (cpChatMsgDatas.Count > 1)
                    cpChatMsgDatas.RemoveAt(0);
                needUpdate = true;
            }
        }

        private void OnSendMsg()
        {
            string ChannelId = GameDocument.Instance.ChatManager.CpTeamCopyChannel.ChannelId;
            var IsCrossServer = GameDocument.Instance.ChatManager.CpTeamCopyChannel.IsCrossServer;
            GameDocument.Instance.ChatManager.SendMsgWorldChatServices(ChannelId, inputField_InputField.text, () => { inputField_InputField.text = string.Empty; }, false, IsCrossServer);

        }

        protected override void OnShow()
        {
            manager.InitTeamAction += Manager_InitTeamAction;
            GameDocument.Instance.ChatManager.OnMessageUpdate += ChatManager_OnMessageUpdate;
            InitChatMsg();
        }
        protected override void OnHide()
        {
            cpChatMsgDatas.Clear();
            manager.InitTeamAction -= Manager_InitTeamAction;
            GameDocument.Instance.ChatManager.OnMessageUpdate -= ChatManager_OnMessageUpdate;
            GameDocument.Instance.ChatManager.ExitChannelChatServices(GameDocument.Instance.ChatManager.CpTeamCopyChannel.ChannelId);
        }
        private void UpdateMsg()
        {
            needUpdate = false;
            chatMsgList_UIControlPool.UpdateList<CpChatMsgData, CpChatMsgItem>(cpChatMsgDatas);
        }

        private void ChatManager_OnMessageUpdate(string ChannelId, string idx, string content, string playerName)
        {
            if (chatManager.CpTeamCopyChannel.ChannelId == ChannelId)
            {
                CpChatMsgData cpChat = new CpChatMsgData() { Content = content, PlayerIdx = idx, PlayerName = playerName };
                cpChatMsgDatas.Add(cpChat);
                UpdateMsg();
            }
        }
        void InitChatMsg()
        {
            if (manager.HasTeam)
                chatManager.JoinChannelChatServices(chatManager.CpTeamCopyChannel.ChannelId, chatManager.CpTeamCopyChannel.ChannelDesc, chatManager.CpTeamCopyChannel.IsCrossServer);
            UpdateMsg();
        }
        private void Manager_InitTeamAction()
        {
            InitChatMsg();
        }

        public void OnLateUpdate()
        {
            if (needUpdate)
                UpdateMsg();
        }
    }
}