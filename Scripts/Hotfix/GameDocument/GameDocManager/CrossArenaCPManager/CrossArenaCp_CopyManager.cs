/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/12/13 10:23:21
* 文件名：CrossArenaCp_CopyManager
* 版本：V1.0.1
*
* 修改者： 时间： 
* 修改说明：
* ========================================================================
*/

using ETHotfix.Proto;
using ETModel;
using Excel;
using ExcelModelBase;
using Google.Protobuf.Collections;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix.GameManager
{
    /// <summary>
    /// 【本类功能简述】
    /// </summary>
    public partial class CrossArenaCPManager
    {
        /// <summary>
        /// 是否在副中
        /// </summary>
        public bool IsInCpTeamCopy => InitData?.InCpTeamCopy ?? false;


        public List<CpCopyFloor> AllFloors => allFloors;
        public List<CpCopyPlayer> CopyPlayers { get => copyPlayers; }

        private List<CpCopyFloor> allFloors;
        private List<CpCopyPlayer> copyPlayers;

        /// <summary>
        /// 副本结束时间
        /// </summary>
        public long CopyEndTime;
        public CpCopyPlayer SelfCopyPlayer { get; private set; }
        /// <summary>
        /// 玩家最后通过的楼层
        /// </summary>
        public int SelfLastPassFloor { get; private set; }
        /// <summary>
        /// 玩家最后通过的点
        /// </summary>
        public CpCopyPoint SelfLastPassPoint { get; private set; }
        /// <summary>
        /// 玩家所通过的楼层
        /// </summary>
        private Dictionary<string, int> PlayerPassFloor = new Dictionary<string, int>();
        /// <summary>
        /// 副本点字典
        /// </summary>
        public Dictionary<int, CpCopyPoint> PointDic = new Dictionary<int, CpCopyPoint>();
        /// <summary>
        /// key id value 楼层
        /// </summary>
        private Dictionary<int, int> FloorIds = new Dictionary<int, int>();
        public List<int> ClaimedRewardId { get; private set; } = new List<int>();
        public HashSet<string> CopyOnlinePlayrList = new HashSet<string>();
        /// <summary>
        /// 免费复活次数
        /// </summary>
        public int FreeReviveTimes;
        /// <summary>
        /// 购买复活次数
        /// </summary>
        public int BuyReviveTimes;
        #region 事件
        /// <summary>副本在线状态变化</summary>
        public event System.Action<string> CopyOnlineAction;
        /// <summary>获取副本信息</summary>
        public event System.Action GetCpCopyInfoAction;
        /// <summary>触发组队玩法事件</summary>
        public event System.Action<SC_TriggerCpEvent> TriggerCpEventAction;
        /// <summary>副本玩家更新</summary>
        public event System.Action<CpCopyPlayer> CopyPlayerUpdateAction;
        /// <summary>副本楼层更新</summary>
        public event System.Action<CpCopyFloor, CpCopyPoint> CopyFloorUpdateAction;
        /// <summary>是否在副本中状态更改</summary>
        public event System.Action InCopyChange;
        /// <summary>离开副本</summary>
        public event System.Action<bool> LeaveCopyAction;
        /// <summary>通过某个点</summary>
        public event System.Action<int> PassPointAction;
        /// <summary>副本过期结束 </summary>
        public event System.Action CpFinshAction;
        /// <summary>副本玩家状态变化 </summary>
        public event System.Action<SC_UpdatePlayerState> PlayerUpdateAction;
        /// <summary>副本玩家复活次数变化变化 </summary>
        public event Action<string> ReviveTimesUpdateAction;
        #endregion        

        #region 协议

        /// <summary>
        /// 获取副本信息
        /// </summary>
        public async void ReqCS_ClaimCpCopyInfo(System.Action onfinsh = null)
        {
            SC_ClaimCpCopyInfo response = await MessageSendHelper.CsClaimcpcopyinfo(new CS_ClaimCpCopyInfo());
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                InitCopyData(response);
                UpdateCopyData();

                if (!InitData.InCpTeamCopy)//队长开启副本时，请求功能初始化协议
                {
                    //TipsView.ShowTipsView(GameDoc.StrLib[80042]);
                    ReqCS_CpTeamFunctionInit();
                }
                GetCpCopyInfoAction?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode);
            }
        }
        public SC_TriggerCpEvent lastTriggerCpEvent;

        /// <summary>
        /// 触发组队玩法
        /// </summary>
        public async void ReqCS_TriggerCpEvento(int pointId)
        {
            lastTriggerCpEvent = await MessageSendHelper.CsTriggercpevent(new CS_TriggerCpEvent() { PointId = pointId });
            if (lastTriggerCpEvent.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                TriggerCpEventAction?.Invoke(lastTriggerCpEvent);
            }
            else
            {
                TipsView.ShowTipsView(lastTriggerCpEvent.RetCode);
            }
        }
        /// <summary>
        /// 标记自己上次通过的点
        /// </summary>
        public int LastPassPointId;
        [MessageHandler(MessageId.SC_UpdateCpTeamPoint)]
        public void OnUpdateCpTeamPoint(SC_UpdateCpTeamPoint response)
        {
            if (allFloors == null)
                return;
            if (response.UpdatePoint != null)
            {
                var floor = allFloors.FirstOrDefault(s => s.Points.FirstOrDefault((p) => p.PointId == response.UpdatePoint.PointId) != null);
                if (floor != null)
                {
                    var index = floor.Points.FindIndexEx((p) => p.PointId == response.UpdatePoint.PointId);
                    if (index >= 0)
                    {
                        var point = floor.Points[index];
                        point.Event = response.UpdatePoint.Event;
                        point.FightingPlayerIdx = response.UpdatePoint.FightingPlayerIdx;
                        if (string.IsNullOrEmpty(point.FightingPlayerIdx) || FindCopyPlayer(point.FightingPlayerIdx) != null)
                        {
                            CopyFloorUpdateAction?.Invoke(floor, point);
                        }
                        else
                        {
                            Debug.LogError($"服务器数据异常：not find {point.FightingPlayerIdx}");
                        }
                    }
                }

            }
            if (response.UpdatePlayer != null)
            {
                if (response.UpdatePlayer.PlayerIdx == GameDoc.PlayerManager.PlayerId)
                {
                    LastPassPointId = -1;
                }

                var playerIndex = FindCopyPlayerIndx(response.UpdatePlayer.PlayerIdx);
                if (playerIndex >= 0)
                {
                    var copyPlayer = CopyPlayers[playerIndex];
                    int passCount = copyPlayer.PassPoint.Count;
                    copyPlayer.PassPoint = response.UpdatePlayer.PassPoint;
                    copyPlayer.StarScore = response.UpdatePlayer.StarScore;
                    copyPlayer.IsLeave = response.UpdatePlayer.IsLeave;
                    CopyPlayerUpdateAction?.Invoke(copyPlayer);

                    if (passCount < response.UpdatePlayer.PassPoint.Count)
                    {
                        int point = response.UpdatePlayer.PassPoint.Max();
                        if (copyPlayer.PlayerIdx == GameDoc.PlayerManager.PlayerId)
                        {
                            LastPassPointId = point;
                        }
                        UpdateCopyData();
                        PassPointAction?.Invoke(point);
                    }
                }
            }
        }
        public async void ReqCS_QueryPointMonster(int pointId, System.Action<SC_QueryPointMonster> action)
        {
            var response = await MessageSendHelper.CsQuerypointmonster(new CS_QueryPointMonster() { PointId = pointId });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                action?.Invoke(response);
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode);
            }
        }
        public async void ReqCS_QueryCpPlayerDetail(string petIdx, System.Action<SC_QueryCpPlayerDetail> onfinsh)
        {
            SC_QueryCpPlayerDetail response = await MessageSendHelper.CsQuerycpplayerdetail(new CS_QueryCpPlayerDetail() { PlayerIdx = petIdx });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                onfinsh?.Invoke(response);
            }
        }
        /// <summary>
        /// 队长开启副本，队友广播
        /// </summary>
        /// <param name="notify"></param>
        [MessageHandler(MessageId.SC_CpFunctionUpdateBroadcast)]
        void OnSC_CpFunctionUpdateBroadcast(SC_CpFunctionUpdateBroadcast notify)
        {
            //RedPoint_CopyActiveAction?.Invoke(true);
            GameDoc.UIManager.ShowUI<CrossArenaCopyView>();
            //if (InitData != null)
            //{
            //    ReqCS_CpTeamFunctionInit();
            //    InitData.InCpTeamCopy = notify.ActiveCopy;
            //    if (!InitData.InCpTeamCopy)//离开队伍清空数据
            //    {
            //        myTeam = null;
            //    }
            //    InCopyChange?.Invoke();
            //}
            //else
            //{
            //    ReqCS_CpTeamFunctionInit();
            //}
        }
        [MessageHandler(MessageId.SC_PlayerLeaveCopy)]
        void OnSC_PlayerLeaveCopy(SC_PlayerLeaveCopy notify)
        {
            if (InitData != null)
            {
                if (copyPlayers != null)
                {
                    var player = copyPlayers.FirstOrDefault((s) => s.PlayerIdx == notify.PlayerIdx);
                    if (player != null)
                        player.IsLeave = true;
                }
                if (GameDoc.PlayerManager.PlayerId == notify.PlayerIdx)//自己离开副本时，队伍清空
                {
                    copyPlayers = null;
                    allFloors = null;
                    if (InitData != null)
                    {
                        InitData.InCpTeamCopy = false;
                        myTeam = null;

                    }
                    myTeam = null;
                    IsWin = notify.Win;

                    if (notify.LeaveType == 1)//服务器强制退出//TODO：zxl
                    {
                        MessageBox.Invoke(GameDoc.StrLib[333], GameDoc.StrLib[7557], MessageBox.MessageBoxStyleFlag.BTN_OK, (s) =>
                        {
                            var view = GameDoc.UIManager.GetUIViewModel<CrossArenaCopyView>();
                            if (view != null && view.UIState == UIObject.EnumViewState.Shown)
                            {
                                view.Hide();
                                ReqCS_CpTeamFunctionInit();
                            }
                        });
                    }
                    else
                    {
                        LeaveCopyAction?.Invoke(notify.Win);
                    }
                }
                InCopyChange?.Invoke();

            }
            else
            {
                ReqCS_CpTeamFunctionInit();
            }

        }
        public event System.Action<int> GetRewardAction;
        public async void ReqClaimCpScoreReward(int id)
        {
            var response = await MessageSendHelper.CsClaimcpscorereward(new CS_ClaimCpScoreReward() { Index = id });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                ClaimedRewardId.Add(id);
                GetRewardAction?.Invoke(id);
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode);
            }
        }
        public async void ReqCpRevive(bool pay)
        {
            var response = await MessageSendHelper.CsCprevive(new CS_CpRevive() { Pay = pay });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {

            }
            else
            {
                TipsView.ShowTipsView(response.RetCode);
            }
        }
        [MessageHandler(MessageId.SC_UpdatePlayerState)]
        public void OnUpdatePlayerState(SC_UpdatePlayerState msg)
        {
            if (CopyPlayers == null)
            {
                return;
            }
            var player = FindCopyPlayer(msg.PlayerIdx);
            if (player != null)
            {
                player.State = msg.State;
            }
            PlayerUpdateAction?.Invoke(msg);
        }
        /// <summary>
        /// 离开副本
        /// </summary>
        /// <param name="onfinsh"></param>
        public async void ReqCpLeaveOut(System.Action<bool> onfinsh = null)
        {
            var response = await MessageSendHelper.CsCpcopyleaveout(new CS_CpCopyLeaveOut());
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                onfinsh?.Invoke(true);
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode);
                onfinsh?.Invoke(false);

            }
        }
        [MessageHandler(MessageId.SC_CpCopyFinish)]
        public void OnSC_CpCopyFinish(SC_CpCopyFinish msg)
        {
            CpFinshAction?.Invoke();
        }
        [MessageHandler(MessageId.SC_UpdatePlayerOnlineState)]
        public void OnSC_UpdatePlayerOnlineState(SC_UpdatePlayerOnlineState msg)
        {
            if (msg.Online)
            {
                CopyOnlinePlayrList.Add(msg.PlayerIdx);
            }
            else
            {
                CopyOnlinePlayrList.Remove(msg.PlayerIdx);
            }
            CopyOnlineAction?.Invoke(msg.PlayerIdx);
        }
        [MessageHandler(MessageId.SC_UpCpCopyRevive)]
        public void OnSC_UpdateBuyCpTeamPlayTimes(SC_UpCpCopyRevive msg)
        {
            BuyReviveTimes = msg.BuyReviveTimes;
            FreeReviveTimes = msg.FreeReviveTimes;
        }
        [MessageHandler(MessageId.SC_UpdateCopyPlayerReviveTimes)]
        public void OnSC_UpdateCopyPlayerReviveTimes(SC_UpdateCopyPlayerReviveTimes msg)
        {
            var player = FindCopyPlayer(msg.PlayerIdx);
            player.LimitReviveTimes = msg.LimitReviveTimes;
            player.ReviveTimes = msg.ReviveTimes;
            ReviveTimesUpdateAction?.Invoke(msg.PlayerIdx);
        }
        #endregion

        public CpCopyPlayer FindCopyPlayer(string playerIdx)
        {
            return CopyPlayers.FirstOrDefault((s) => s.PlayerIdx == playerIdx);
        }
        public int FindCopyPlayerIndx(string playerIdx)
        {
            return CopyPlayers.FindIndexEx((s) => s.PlayerIdx == playerIdx);
        }
        public int GetPlayerFloor(string playerIdx)
        {
            if (PlayerPassFloor.TryGetValue(playerIdx, out int floor))
            {
                return floor;
            }
            return -1;
        }
        /// <summary>
        /// 获得该点的楼层
        /// </summary>
        /// <param name="pointId"></param>
        /// <returns></returns>
        public int GetFloorByPointId(int pointId)
        {
            if (FloorIds.TryGetValue(pointId, out int floor))
            {
                return floor;
            }
            else
            {
                Debug.LogError($"not find pointId {pointId} in FloorIds");
            }
            return -1;
        }
        public CpCopyPoint GetCpPointByPointId(int pointId)
        {
            if (PointDic.TryGetValue(pointId, out var value))
            {
                return value;
            }
            return null;
        }
        void InitCopyData(SC_ClaimCpCopyInfo response)
        {
            FreeReviveTimes = response.FreeReviveTimes;
            BuyReviveTimes = response.BuyReviveTimes;
            allFloors = response.Floors.ToList();
            copyPlayers = response.Players.ToList();
            SelfCopyPlayer = FindCopyPlayer(GameDocument.Instance.PlayerManager.PlayerId);
            var l = allFloors.OrderBy(s => s.Floor);
            FloorIds.Clear();
            foreach (var floor in l)
            {
                foreach (var item in floor.Points)
                {
                    FloorIds.Add(item.PointId, floor.Floor);
                }
            }
            PointDic.Clear();
            int allFloorsCount = AllFloors.Count;
            for (int i = 0; i < allFloorsCount; i++)
            {
                int pointsCount = AllFloors[i].Points.Count;
                for (int j = 0; j < pointsCount; j++)
                {
                    PointDic.Add(AllFloors[i].Points[j].PointId, AllFloors[i].Points[j]);
                }
            }
            if (InitData != null)
                InitData.InCpTeamCopy = true;
            CopyEndTime = response.ExpireTime;
            ClaimedRewardId = response.ClaimedRewardIndex.ToList();
            CopyOnlinePlayrList.Clear();
            for (int i = 0; i < response.OnlinePlayerIdx.Count; i++)
            {
                CopyOnlinePlayrList.Add(response.OnlinePlayerIdx[i]);
            }
        }
        /// <summary>
        /// 更新副本的数据
        /// </summary>
        void UpdateCopyData()
        {
            SelfLastPassFloor = 0;
            SelfLastPassPoint = null;
            foreach (var item in copyPlayers)
            {
                if (item.PassPoint.Count > 0)
                {
                    int lastPassPoint = item.PassPoint.Max();
                    int lastFloor = GetFloorByPointId(lastPassPoint);
                    if (lastFloor != -1)
                    {
                        PlayerPassFloor[item.PlayerIdx] = lastFloor;
                        if (item.PlayerIdx == GameDoc.PlayerManager.PlayerId)
                        {
                            SelfLastPassFloor = lastFloor;
                            SelfLastPassPoint = GetCpPointByPointId(lastPassPoint);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 失败弹出复活提示框
        /// </summary>
        public void TryShowReviveMsgBox()
        {
            switch (SelfCopyPlayer.State)
            {
                case CpCopyPlayerState.CcpsNull:
                    break;
                case CpCopyPlayerState.CcpsSurvive:
                    break;
                case CpCopyPlayerState.CcpsFail:
                    //已战败，不能复活
                    MessageBox.Invoke(GameDocument.Instance.StrLib[1820019], GameDocument.Instance.StrLib[1820018], MessageBox.MessageBoxStyleFlag.BTN_OK);
                    break;
                case CpCopyPlayerState.CcpsOut:
                    break;
                case CpCopyPlayerState.CcpsReviveAble:
                    //可以复活
                    if (FreeReviveTimes < CanFreeReviveCount || BuyReviveTimes < CanBuyReviveCount)
                    {
                        MessageBox.Invoke(GameDocument.Instance.StrLib[1820019], GameDocument.Instance.StrLib[1820017],
                            MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL, (r) =>
                            {
                                if (r == MessageBox.MessageBoxStyleFlag.BTN_OK)
                                {
                                    if (FreeReviveTimes >= CanFreeReviveCount)//购买复活
                                    {
                                        string str = ResUtil.GetTextResIconWithNumber(CpTeamCfg.buyreviceconsume);
                                        MessageBox.Invoke(GameDocument.Instance.StrLib[333], string.Format(GameDocument.Instance.StrLib[1820022], str), MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL, (s) =>
                                        {
                                            if (s == MessageBox.MessageBoxStyleFlag.BTN_OK)
                                            {
                                                ReqCpRevive(true);
                                            }
                                        }, GameDocument.Instance.StrLib[1820020]);
                                    }
                                    else
                                    { //使用免费复活
                                        MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[1820021], MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL, (s) =>
                                        {
                                            if (s == MessageBox.MessageBoxStyleFlag.BTN_OK)
                                            {
                                                ReqCpRevive(false);
                                            }
                                        }, GameDocument.Instance.StrLib[1820020]);
                                    }
                                }

                            });
                    }
                    break;
            }
        }

        /// <summary>
        /// 可以免费复活的次数
        /// </summary>
        /// <returns></returns>
        public int CanFreeReviveCount
        {
            get
            {
                return GameDoc.ContestArenaManager.SelfVipCfg.cprevivetimes;
            }
        }
        /// <summary>
        /// 可以购买复活的次数
        /// </summary>
        /// <returns></returns>
        public int CanBuyReviveCount
        {
            get
            {
                return GameDoc.PlayerManager.VipAddition.cpdailyrevive;
            }
        }
        public int TeamStar
        {
            get
            {
                int startCount = 0;
                for (int i = 0; i < copyPlayers.Count; i++)
                {
                    startCount += copyPlayers[i].StarScore;
                }
                return startCount;
            }
        }
    }
}