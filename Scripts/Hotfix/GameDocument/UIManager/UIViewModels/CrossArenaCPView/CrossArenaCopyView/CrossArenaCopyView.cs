/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/9/17 17:36:12
* 文件名：CrossArenaCopyView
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
using GameClass.UI;

namespace ETHotfix
{
    public struct CPLayerData
    {
        /// <summary>
        /// 战斗层
        /// </summary>
        public int battleLayerIndex;
        public int eventLayerIndex;

    }
    /// <summary>
    /// 擂台赛组队副本
    /// </summary>
    [UIViewModel("CrossArenaCopyView", EnumUIType.Page)]
    public partial class CrossArenaCopyView : UIViewModelBase, IUIUpdator
    {
        CrossArenaCPManager manager;
        List<CPLayerData> layers = new List<CPLayerData>();
        List<int> tempLayers = new List<int>();
        float refreshCycle = 0.5f;
        float lastTime;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.CrossArenaCPManager;
            BackBtn_ButtonEx.onClick.Add(OnBack);
            tempLayers.Clear();
            BtnChat_ButtonEx.onClick.Add(OnChat);
        }

        private void OnBack()
        {
            MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[4509],
                MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL, (s) =>
             {
                 if (s == MessageBox.MessageBoxStyleFlag.BTN_OK)
                 {
                     GameDocument.Instance.CrossArenaCPManager.ReqCpLeaveOut();
                     Hide();
                 }
             });
        }

        private void OnChat()
        {
            GameDocument.Instance.UIManager.ShowUI<ChatMessageView>().SetChannel(GameDocument.Instance.ChatManager.CpTeamCopyChannel);
        }

        protected override void OnShow()
        {
            InitReq();
            MaskPanel.gameObject.SetActive(false);
            isPassLeave = false;
            manager.GetCpCopyInfoAction += Manager_GetCpCopyInfoAction;
            manager.CopyPlayerUpdateAction += Manager_CopyPlayerUpdateAction;
            manager.InCopyChange += Manager_InCopyChange;
            manager.LeaveCopyAction += Manager_LeaveCopyAction;
            GameDocument.Instance.ChatManager.OnMessageUpdate += ChatManager_OnMessageUpdate;
            EventManager.Regist(HotfixEventId.CrossArenaCopyEndLineEnd, OnCrossArenaCopyEndLineEnd);
            EventManager.Regist(HotfixEventId.CrossArenaCopyDrawRealLineEnd, OnCrossArenaCopyDrawOneLineEnd);
            manager.PassPointAction += Manager_PassPointAction;
            manager.CpFinshAction += Manager_CpFinshAction;
            GameDocument.Instance.ChatManager.JoinChannelChatServices(GameDocument.Instance.ChatManager.CpTeamCopyChannel.ChannelId, GameDocument.Instance.ChatManager.CpTeamCopyChannel.ChannelDesc, GameDocument.Instance.ChatManager.CpTeamCopyChannel.IsCrossServer);
        }
        public void InitReq()
        {
            manager.ReqCS_CpEnterScene();
            manager.RedPoint_LookCopy();
            manager.ReqCS_ClaimCpCopyInfo();
        }
        /// <summary>
        /// 副本过期
        /// </summary>
        private void CopyExpire()
        {
            MessageBox.Invoke(GameDocument.Instance.StrLib[1820019], GameDocument.Instance.StrLib[1860005], MessageBox.MessageBoxStyleFlag.BTN_OK, (s) =>
                      {
                          Hide();
                      });
        }

        private void Manager_CpFinshAction()
        {
            CopyExpire();
        }

        private void ChatManager_OnMessageUpdate(string ChannelId, string idx, string content, string playerName)
        {
            if (GameDocument.Instance.ChatManager.CpTeamCopyChannel.ChannelId == ChannelId)
            {
                EventManager.Dispatch(HotfixEventId.BarrageMsgReceived, new BarrageMsgData(string.Format(ColorStringUtil.FenHaoFormat, playerName.SetColorByForamt(ColorStringUtil.yellowForamt), content), idx == GameDocument.Instance.PlayerManager.PlayerId));
            }
        }

        private void ShowLeaveTip(bool obj)
        {
            MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[obj ? 80037 : 80038], MessageBox.MessageBoxStyleFlag.BTN_OK, (s) =>
                               {
                                   Hide();
                                   manager.ReqCS_CpTeamFunctionInit();
                               });
        }
        /// <summary>
        /// 是否通过离开
        /// </summary>
        bool isPassLeave = false;
        private void Manager_LeaveCopyAction(bool obj)
        {
            {//通关提示
                if (manager.LastPassPointId < 0)
                {
                    ShowLeaveTip(obj);
                    isPassLeave = false;
                }
                else
                {
                    isPassLeave = true;
                }
            }
        }

        protected override void OnHide()
        {
            if (!GameDocument.Instance.UIManager.IsUIViewShowing<CrossArenaCPView>())
                manager.ReqCS_CpLeaveScene();
            manager.GetCpCopyInfoAction -= Manager_GetCpCopyInfoAction;
            manager.CopyPlayerUpdateAction -= Manager_CopyPlayerUpdateAction;
            manager.InCopyChange -= Manager_InCopyChange;
            manager.LeaveCopyAction -= Manager_LeaveCopyAction;
            GameDocument.Instance.ChatManager.OnMessageUpdate -= ChatManager_OnMessageUpdate;
            GameDocument.Instance.ChatManager.ExitChannelChatServices(GameDocument.Instance.ChatManager.CpTeamCopyChannel.ChannelId);
            EventManager.UnRegist(HotfixEventId.CrossArenaCopyEndLineEnd, OnCrossArenaCopyEndLineEnd);
            EventManager.UnRegist(HotfixEventId.CrossArenaCopyDrawRealLineEnd, OnCrossArenaCopyDrawOneLineEnd);
            manager.PassPointAction -= Manager_PassPointAction;
            manager.CpFinshAction -= Manager_CpFinshAction;
            MaskPanel.gameObject.SetActive(false);
            isPassLeave = false;
            manager.LastPassPointId = -1;
        }
        /// <summary>
        /// 播放通关新点的动画
        /// </summary>
        private void PlayNewPassPointAnimation()
        {
            if (manager.LastPassPointId > 0)
            {
                CrossArenaCopyStartShowLine();
            }
        }

        private void Manager_PassPointAction(int obj)
        {
            if (manager.LastPassPointId == obj)
                PlayNewPassPointAnimation();
        }

        private async void CrossArenaCopyStartShowLine()
        {
            MaskPanel.gameObject.SetActive(true);
            Proto.CpCopyPoint cpPoint = manager.GetCpPointByPointId(manager.LastPassPointId);
            if (cpPoint != null && cpPoint.Event == CpFunctionEvent.CfeBattle)//战斗点才需要延迟播放
            {
                //await 0.5f;//界面过度过后才开始播放
            }
            else
            {
                EventManager.Dispatch(HotfixEventId.PreCrossArenaCopyStartShowLine, manager.LastPassPointId);
                //await 0.04f;//等待线完成后延迟播放动画
            }
            // EventManager.Dispatch(HotfixEventId.CrossArenaCopyStartShowLine, manager.LastPassPointId);
            OnCrossArenaCopyDrawOneLineEnd(manager.LastPassPointId);

            //await 6f;
            //防止程序bug完全屏蔽操作
            MaskPanel.gameObject.SetActive(false);
        }

        private async void OnCrossArenaCopyDrawOneLineEnd(object obj)
        {
            MaskPanel.gameObject.SetActive(false);
            manager.LastPassPointId = -1;//关闭标记
            EventManager.Dispatch(HotfixEventId.CrossArenaCopyRefreshPoint, obj);
            await ShowTriggerEvent();
            if (isPassLeave)
            {
                await 0.2f;
                ShowLeaveTip(true);
            }
        }
        private void OnCrossArenaCopyEndLineEnd(object obj)
        {

        }

        private async ETTask ShowTriggerEvent()
        {
            var floor = manager.SelfCopyPlayer.PassPoint.count;
            var point = manager.AllFloors[floor - 1].Points[0];
            if (point.Event != CpFunctionEvent.CfeBattle && point.Event != CpFunctionEvent.CfeNull)
            {//如果为事件层
                await 0.5f;
                var lastTriggerCpEvent = manager.lastTriggerCpEvent;
                var cfg = manager.GetEventCfg((int)lastTriggerCpEvent.Event);
                if (lastTriggerCpEvent.Event == CpFunctionEvent.CfeBuff)
                {
                    string desc = GameDocument.Instance.BuffDisplayManager.GetBuffDispById(lastTriggerCpEvent.BuffId).GetBuffDesc();
                    MessageBox.Invoke(GameDocument.Instance.StrLib[333], desc, MessageBox.MessageBoxStyleFlag.BTN_OK);
                }
                else if (lastTriggerCpEvent.Event == CpFunctionEvent.CfeDoubleReward)
                {
                    MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[100060004], MessageBox.MessageBoxStyleFlag.BTN_OK);
                }
            }

        }
        private void Manager_InCopyChange()
        {
            //if (!GameDocument.Instance.CrossArenaCPManager.IsInCpTeamCopy)//自己退出后，关闭界面
            //    Hide();
            UpdatePlayerView();
        }
        private void Manager_CopyPlayerUpdateAction(CpCopyPlayer player)
        {
            UpdatePlayerView();
        }

        private void MoveToCurrentIndex()
        {

            var floor = manager.GetPlayerFloor(GameDocument.Instance.PlayerManager.PlayerId);
            //if (manager.PassNewPointId > 0)
            //{
            //    floor = manager.GetPlayerFloor manager.PassNewPointId;
            //}
            LoopListScrollView_LoopListView.MovePanelToItemIndex(Mathf.Max(0, (floor - 1) / 2), 0);

            //if (manager.LastPassPointId > 0)
            //{
            //    if (floor % 2 == 0)//当自己刚通过了事件点时
            //    {
            //        LoopListScrollView_ScrollRect.content.localPosition += new Vector3(0, -360, 0);
            //    }
            //    else//当自己刚通过了战斗点时
            //    {
            //    }
            //}
            //else
            //{
            //    LoopListScrollView_ScrollRect.content.localPosition += new Vector3(0, -180, 0);
            //}
        }

        private void UpdatePlayerView()
        {
            PlayerList_UIControlPool.UpdateList<CpCopyPlayer, CopyPlayerItem>(manager.CopyPlayers);
        }
        void InitView()
        {
            PlayerList_UIControlPool.UpdateList<CpCopyPlayer, CopyPlayerItem>(manager.CopyPlayers);
            LoopListScrollView_LoopListView.UpdateList<CPLayerData, CpLayerItem>(this, layers);
        }

        private void Manager_GetCpCopyInfoAction()
        {

            if (manager.MyTeam == null || (!GameDocument.Instance.CrossArenaCPManager.IsInCpTeamCopy))
            {
                Hide();
                manager.ReqCS_CpTeamFunctionInit();
                MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[manager.IsWin ? 80037 : 80038], MessageBox.MessageBoxStyleFlag.BTN_OK);
                return;
            }

            if (manager.CopyEndTime < CommonTools.CurrentTimestamp)//过期显示提示
            {
                CopyExpire();
            }
            else
            {
                manager.TryShowReviveMsgBox();
            }

            tempLayers.Clear();
            layers.Clear();
            for (int i = 0; i < manager.AllFloors.Count; i++)
            {
                tempLayers.Add(i);
                if (tempLayers.Count >= 2)
                {
                    layers.Add(new CPLayerData() { battleLayerIndex = tempLayers[0], eventLayerIndex = tempLayers[1] });
                    tempLayers.Clear();
                }
            }
            InitView();
            MoveToCurrentIndex();
            PlayNewPassPointAnimation();
        }


        public void OnUpdate()
        {
            if (Time.time - lastTime > refreshCycle)
            {
                var time = manager.CopyEndTime - CommonTools.CurrentTimestamp;
                AutoDisabandTime.text = string.Format(GameDocument.Instance.StrLib[1820003], TimeSpan.FromMilliseconds(time).ToAutoDayOrHMS());
                lastTime = Time.time;
            }
        }
    }
}