using System;
using System.Collections.Generic;
using System.Linq;
using ETHotfix;
using ETHotfix.Proto;
using ETModel;
using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using GameClass;
using Google.Protobuf.Collections;
using UnityEngine;

namespace ETHotfix.GameManager
{
    public class ContestArenaManager : GameDocManagerBase
    {
        public int LastMaxSceneId { get; set; }
        public SC_CrossArenaPanel CrossArenaInfo { get; private set; }
        public List<ContestArenaScreenData> ScreenDataList = new List<ContestArenaScreenData>();
        public Dictionary<int, CrossArenaOneInfo> TempTableInfos = new Dictionary<int, CrossArenaOneInfo>();
        public IList<CrossArenaQueue> SceneFightPlayer = null;
        /// <summary>
        /// 奇遇事件
        /// </summary>
        public Dictionary<int, CrossArenaEventMsg> AdventureEventMsgs = new Dictionary<int, CrossArenaEventMsg>();
        /// <summary>
        /// 闯关事件
        /// </summary>
        // public Dictionary<int, CrossArenaEventMsg> PassThroughEventMsgs = new Dictionary<int, CrossArenaEventMsg>();
        /// <summary>
        /// 十连胜事件
        /// </summary>
        public List<ContestArenaTenWinningData> EventTenWinningDatas = new List<ContestArenaTenWinningData>();
        // private RepeatedField<CrossArenaOneInfo> cachedTableInfos = new RepeatedField<CrossArenaOneInfo>();
        private Dictionary<int, bool> tenWinningGotIds = new Dictionary<int, bool>();
        public int EventTenWinningScore;
        public bool IsInitWeekBoxAnim = true;
        private bool isCacheTableInfos;
        private bool isReqEnterView;
        public bool IsLoseGuide { get; set; }
        /// <summary>
        /// 十连胜确定框，打开只提示一次
        /// </summary>
        public bool IsTenWinningBossMsg { set; get; }
        public bool IsInUI { set; get; }
        /// <summary>
        /// 有效任务
        /// </summary>
        public int CanTenWinningCount { set; get; }
        private CrossArenaOneInfo currTableInfo;
        public List<CrossArenaOneInfo> QueueTableTempDataSource;
        public ContestArenaPlayerHandle PlayerHandle;

        public event Action OnCrossArenaInfo;
        public event Action OnCrossArenaMove;
        public event Action OnCrossArenaRefreshPlayer;
        public event Action<IList<CrossArenaOneInfo>> OnCrossArenaTableInfo;
        public event Action<SC_CrossArenaTableOneInfo> OnCrossArenaTableDetail;
        public event Action OnCrossArenaEventList;
        public event Action OnCrossArenaQueueAll;
        public event Action OnCrossArenaChangeLevel;
        public event Action OnCrossArenaWeekBoxReward;
        public event Action OnCrossArenaWinTask;
        [Obsolete("擂主更换已废弃，然并卵")]
        public event Action OnTablePlayerDefChanged;
        public event Action OnCrossArenaActivityTime;
        public event Action OnCrossArenaMatching;
        public event Action<int> OnCrossArenaEvent;
        public Action<CrossArenaEvent> OnSetCurrentEvent;
        public event Action<SC_CrossArenaTablePage> OnCrossArenaTablePage;
        public event Action<SC_CrossArenaQueuePanel> OnCrossArenaQueuePage;

        /// <summary>
        /// 擂台赛自己的特权配置
        /// </summary>
        public Excel.CrossArenaLvCfg SelfVipCfg => LogicConfigManager.Instance.CrossArenaLvCfg_lv[LvGrade];

        /// <summary>
        /// 上擂剩余免费次数
        /// </summary>
        public int FreeAttRemainTimes => SelfVipCfg.freeltatt - CrossArenaInfo.CurFreeAttTime;
        private int m_LvGrade;
        /// <summary>
        /// 荣誉等级
        /// </summary>
        public int LvGrade
        {
            get => Mathf.Max(1, m_LvGrade);
            set
            {
                m_LvGrade = value;
                GameVipSeting.CrossArenaVip = m_LvGrade;
                EventManager.Dispatch(EventId.CrossArenaVipChange);
            }
        }

        public int CurrSceneLevel => CrossArenaInfo?.SceneId ?? 0;
        /// <summary>
        /// 道场等级
        /// </summary>
        public int SceneLevel
        {
            get
            {
                if (CrossArenaInfo == null)
                {
                    return GameDoc.PlayerManager.CrossAreaScienceId;
                }
                return CrossArenaInfo.MaxSceneId;
            }
        }

        private List<CrossArenaScene> crossArenaSceneCfgs;
        public List<CrossArenaScene> CrossArenaSceneCfgs
        {
            get
            {
                if (crossArenaSceneCfgs == null)
                {
                    crossArenaSceneCfgs = GameDocument.Instance.ExcelLoader.GetExcelData<CrossArenaScene>().ToList();
                }
                return crossArenaSceneCfgs;
            }
        }

        private int vsTime_;
        public int VsTime
        {
            get
            {
                if (vsTime_ > 0)
                {
                    return vsTime_;
                }

                var cfg = LogicConfigManager.Instance.CrossArenaScene_id[CurrSceneLevel];
                if (cfg != null)
                {
                    vsTime_ = cfg.vstime;
                }

                return vsTime_;
            }
        }

        public bool IsWinningActivity()
        {
            if (CrossArenaInfo == null || CrossArenaInfo.TenCloseTime == 0)
            {
                return false;
            }
            var dt = CommonTools.BaseTime.AddMilliseconds(CrossArenaInfo.TenCloseTime) - CommonTools.ServerTime;
            return dt > TimeSpan.Zero;
        }

        public string GetTitleText()
        {
            var cfg = LogicConfigManager.Instance.CrossArenaLvCfg_lv[LvGrade];
            if (cfg != null)
            {
                return GameDocument.Instance.StrLib[cfg.name];
            }

            return "";
        }

        public ContestArenaScreenData GetScreenDataById(int screenId)
        {
            if (screenId > ScreenDataList.Count)
            {
                return null;
            }

            return ScreenDataList[screenId - 1];
        }
        public void SetScreenDataLength(int screenId)
        {
            if (screenId > ScreenDataList.Count)
            {
                var count = screenId - ScreenDataList.Count;
                for (int j = 0; j < count; j++)
                {
                    ScreenDataList.Add(new ContestArenaScreenData(ScreenDataList.Count + 1));
                }
            }
        }
        private void AddScreenTableInfo(CrossArenaOneInfo info)
        {
            var screenId = info.GetScreenId();
            SetScreenDataLength(screenId);
            var screenData = GetScreenDataById(screenId);

            screenData.AddTableInfo(info);
        }

        private void RemoveScreenTableInfo(int tableId)
        {
            var tableSort = ContestArenaUtil.GetTableSortByTableId(tableId);
            var screenId = ContestArenaUtil.GetScreenIdBySort(tableSort);
            var screenData = GetScreenDataById(screenId);
            screenData?.RemoveTable(tableId);
        }
        
        private void UpdateScreenPlayer()
        {
            //TODO 随机分配玩家
            // SetScreenDataLength(playerInfo.CurrScreenIdId == 0 ? 1 : playerInfo.CurrScreenIdId);
            // var screenData = GetScreenDataById(playerInfo.CurrScreenIdId);

            // if (!screenData.IsPlayerFull())
            // {
            //     var playerData = PlayerAction.RandomPlayer();
            // }

            for (int i = 0; i < ScreenDataList.Count; i++)
            {
                var screen = ScreenDataList[i];
                for (int j = 0; j < ContestArenaConst.ONE_SCREEN_MAX_PLAYER_COUNT; j++)
                {
                    if (screen.IsPlayerFull())
                    {
                        continue;
                    }
                    var playerData = PlayerHandle.RandomPlayer();
                    if (playerData == null)
                    {
                        return;
                    }
                    screen.AddOrUpdatePlayerInfo(playerData);
                }
            }
        }

        private bool IsTablePlayerDefChanged(CrossArenaOneInfo info)
        {
            if (CrossArenaInfo.TableId == info.TableId)
            {
                if (currTableInfo != null &&
                    // info.PlayerDef.PlayerId != GameDoc.PlayerManager.PlayerId &&
                    currTableInfo.PlayerDef.PlayerId != info.PlayerDef.PlayerId)
                {
                    return true;
                }
                currTableInfo = info;
            }
            return false;
        }

        /// <summary>
        /// 返回分钟
        /// </summary>
        /// <returns></returns>
        public int GetMatchingTime()
        {
            float sec = 0;
            if (CrossArenaInfo.QueId > 0)
            {
                sec = CrossArenaInfo.QueId;
            }
            else
            {
                sec = GetTableMatchingTime();
            }

            return Mathf.CeilToInt(sec / 60.0f);
        }

        /// <summary>
        /// 返回秒
        /// </summary>
        /// <returns></returns>
        public int GetTableMatchingTime()
        {
            if (CrossArenaInfo.TableId == 0) return 3 * 60;

            for (int i = 0; i < ScreenDataList.Count; i++)
            {
                var screenData = ScreenDataList[i];
                for (int j = 0; j < screenData.Tables.Count; j++)
                {
                    var tableInfo = screenData.Tables[j];
                    if (tableInfo.TableId == CrossArenaInfo.TableId)
                    {
                        if (tableInfo.PlayerAtt.PlayerId == GameDocument.Instance.PlayerManager.PlayerId ||
                            tableInfo.PlayerDef.PlayerId == GameDocument.Instance.PlayerManager.PlayerId)
                        {
                            return 0;
                        }

                        for (int k = 0; k < tableInfo.Queue.Count; k++)
                        {
                            if (tableInfo.Queue[k].PlayerId == GameDocument.Instance.PlayerManager.PlayerId)
                            {
                                return (k + 1) * VsTime;
                            }
                        }
                    }
                }
            }

            return VsTime;
        }

        // public int GetMatchingRound()
        // {
        //     if (CrossArenaInfo.TableId > 0)
        //     {
        //         for (int i = 0; i < ScreenDataList.Count; i++)
        //         {
        //             var screenData = ScreenDataList[i];
        //             for (int j = 0; j < screenData.Tables.Count; j++)
        //             {
        //                 var tableInfo = screenData.Tables[j];
        //                 if (tableInfo.TableId == CrossArenaInfo.TableId)
        //                 {
        //                     for (int k = 0; k < tableInfo.Queue.Count; k++)
        //                     {
        //                         if (tableInfo.Queue[k].PlayerId == GameDocument.Instance.PlayerManager.PlayerId)
        //                         {
        //                             return k + 1;
        //                         }
        //                     }
        //                 }
        //             }
        //         }
        //     }
        //     return 1;
        // }

        public bool IsQueuing()
        {
            if (CrossArenaInfo == null)
            {
                return false;
            }

            return CrossArenaInfo.TableId > 0 || CrossArenaInfo.QueId > 0;
        }
        public override void Reset()
        {
            CrossArenaInfo = null;
            ScreenDataList.Clear(); ;
            SceneFightPlayer?.Clear();
            currTableInfo = null;
            QueueTableTempDataSource?.Clear();
            PlayerHandle?.Reset();
        }

        public void EnterView()
        {
            isReqEnterView = true;
            ReqCrossArenaInfo();
        }

        public bool IsTenWinningGotReward(int winning = 0)
        {
            if (winning == 0)
            {
                return tenWinningGotIds.Count > 0;
            }

            return tenWinningGotIds.ContainsKey(winning);
        }

        public int GetTenWinningGotCount()
        {
            return tenWinningGotIds.Count;
        }

        public int GetWinTaskId(ContestArenaTenRewardType t, int winning)
        {
            return 1000000 * (int)t + 1000 * CurrSceneLevel + winning;
        }
        #region 消息协议

        public void ReqCrossArenaInfo()
        {
            //TODO:测试
            // CrossArenaInfo = new SC_CrossArenaPanel()
            // {
            //     RetCode = new RetCode() {RetCode_ = RetCodeEnum.RceSuccess },
            //     
            // };
            //
            // OnRespCrossArenaInfo(CrossArenaInfo);
            // return;
            CS_CrossArenaPanel request = new CS_CrossArenaPanel();
            MessageSendHelper.Send(request);

            EventManager.UnRegist(HotfixEventId.FightResultByBattleSubType, OnEventFightResult);
            EventManager.Regist(HotfixEventId.FightResultByBattleSubType, OnEventFightResult);
        }

        public void ReqCrossArenaClose()
        {
            GameDoc.ChatManager.ExitChannelChatServices(GameDocument.Instance.ChatManager.LeiTaiChannel.ChannelId, GameDocument.Instance.ChatManager.LeiTaiChannel.IsCrossServer);
            MessageSendHelper.Send(new CS_CrossArenaClose());
            EventManager.UnRegist(HotfixEventId.FightResultByBattleSubType, OnEventFightResult);
        }

        [MessageHandler(MessageId.SC_CrossArenaPanel)]
        private void OnRespCrossArenaInfo(SC_CrossArenaPanel response)
        {
            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                return;
            }
            if (PlayerHandle == null)
            {
                PlayerHandle = new ContestArenaPlayerHandle(this);
            }

            //if (CrossArenaInfo == null)
            {
                GameDoc.ChatManager.JoinChannelChatServices(GameDocument.Instance.ChatManager.LeiTaiChannel.ChannelId, GameDocument.Instance.ChatManager.LeiTaiChannel.ChannelDesc, GameDocument.Instance.ChatManager.LeiTaiChannel.IsCrossServer);
            }
            // if (CrossArenaInfo != null && CrossArenaInfo.SceneId != response.SceneId)
            // {
            //     ScreenDataList.Clear();
            //     OnCrssArenaChangeLevel?.Invoke();
            // }            
            CrossArenaInfo = response;

            // if (isReqEnterView)
            // {
            //     GameDocument.Instance.UIManager.ShowUI<ContestArenaView>();
            //     isReqEnterView = false;
            // }

            if (currTableInfo != null && currTableInfo.TableId != CrossArenaInfo.TableId)
            {
                currTableInfo = null;
            }
            // CrossArenaInfo.SceneId = 1;
            OnCrossArenaInfo?.Invoke();

            if (IsQueuing())
            {
                GameDocument.Instance.UIManager.ShowUI<ContestArenaMatchingView>().SetData();
            }
            else
            {
                var view = GameDocument.Instance.UIManager.GetUIViewShowing<ContestArenaMatchingView>();
                if (view != null)
                {
                    view.Hide();
                }
            }

            if (isReqEnterView)
            {
                if (!GameDocument.Instance.UIManager.IsUIViewShowing<ContestArenaView>())
                    GameDocument.Instance.UIManager.ShowUI<ContestArenaView>();
                isReqEnterView = false;
            }
        }

        public async void ReqCrossArenaMove(int screenIdView, int screenIdCurr, bool isPlayer)
        {
            // await Awaiters.Seconds(1.0f);
            // //TODO: 测试数据
            // var respTable = new SC_CrossArenaTableInfo();
            // respTable.Tables = new RepeatedField<CrossArenaOneInfo>();
            // int startScreenId = ScreenDataList.Count + 1;
            // int count = ScreenDataList.Count * 4;
            // for (int i = count; i < count + 12; i++)
            // {
            //     var info = new CrossArenaOneInfo();
            //     info.TableSort = i + 1;
            //     info.TableId = 10000 + info.TableSort;
            //     info.PlayerDef = new PlayerBaseInfo()
            //     {
            //         PlayerId = GameDocument.Instance.PlayerManager.PlayerId,
            //         PlayerName = "玩家守擂" + info.TableSort,
            //         Avatar = GameDocument.Instance.PlayerManager.AvatarId,
            //         AvatarBorder = GameDocument.Instance.PlayerManager.AvatarBorderId,
            //         AvatarBorderRank = GameDocument.Instance.PlayerManager.AvatarBorderId
            //     };
            //     info.PlayerAtt = new PlayerBaseInfo()
            //     {
            //         PlayerId = GameDocument.Instance.PlayerManager.PlayerId,
            //         PlayerName = "玩家挑战" + info.TableSort,
            //         Avatar = GameDocument.Instance.PlayerManager.AvatarId,
            //         AvatarBorder = GameDocument.Instance.PlayerManager.AvatarBorderId,
            //         AvatarBorderRank = GameDocument.Instance.PlayerManager.AvatarBorderId
            //     };                
            //     respTable.Tables.Add(info);                
            // }
            // OnRespCrossArenaTableInfo(respTable);
            // var respPlayer = new SC_CrossArenaPlayers();
            // respPlayer.Infos = new RepeatedField<CrossArenaPlyInfoBase>();
            // for (int i = startScreenId; i < startScreenId + 3; i++)
            // {
            //     for (int j = 0; j < 30; j++)
            //     {
            //         var playerId = (i * 10000 + j + 1).ToString();
            //         var palyerInfo = new CrossArenaPlyInfoBase()
            //         {
            //             PlayerIdx = playerId,
            //             Name = "玩家" + playerId,
            //             Head = GameDocument.Instance.PlayerManager.AvatarId,
            //             TitleId = GameDocument.Instance.PlayerManager.PlayerTitle,
            //             CurrScreenIdId = i
            //         };
            //         respPlayer.Infos.Add(palyerInfo);
            //     }
            // }
            // OnRespCrossArenaPlayers(respPlayer);
            // return;
            CS_CrossArenaMove request = new CS_CrossArenaMove()
            {
                ScreenIdView = screenIdView,
                ScreenIdCurr = screenIdCurr,
                IsPlayerInfo = isPlayer ? 1 : 0
            };
            request.ScreenIdView = screenIdView;
            request.ScreenIdCurr = screenIdCurr;
            request.IsPlayerInfo = isPlayer ? 1 : 0;
            var response = await MessageSendHelper.CsCrossarenamove(request);
            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                return;
            }

            OnCrossArenaMove?.Invoke();
        }


        [MessageHandler(MessageId.SC_CrossArenaTableInfo)]
        private void OnRespCrossArenaTableInfo(SC_CrossArenaTableInfo response)
        {
            // if (isCacheTableInfos)
            // {
            //     AddCacheTableInfos(response.Tables);
            //     return;
            // }
            TempTableInfos.Clear();;
            // bool isChange = false;
            for (int i = 0; i < response.Tables.Count; i++)
            {
                var info = response.Tables[i];
                TempTableInfos.Add(info.TableId,info);
                AddScreenTableInfo(info);
                // if (isChange)
                // {
                //     continue;
                // }
                // if (IsTablePlayerDefChanged(info))
                // {
                //     isChange = true;
                //     OnTablePlayerDefChanged?.Invoke();
                // }
            }

            OnCrossArenaTableInfo?.Invoke(response.Tables);
        }
        [MessageHandler(MessageId.SC_CrossArenaPlayers)]
        private void OnRespCrossArenaPlayers(SC_CrossArenaPlayers response)
        {
            //屏蔽玩家
            if (!ContestArenaConst.IS_ROBOT_PLAYERS)
            {
                return;
            }
            SetScreenDataLength(2);

            for (int i = 0; i < response.Infos.Count; i++)
            {
                var playerInfo = response.Infos[i];
                PlayerHandle.AddFreePlayer(playerInfo);
            }

            UpdateScreenPlayer();
            OnCrossArenaRefreshPlayer?.Invoke();
        }

        public async void ReqCrossArenaViewFight(int tableId)
        {
            CS_CrossArenaViewFight request = new CS_CrossArenaViewFight()
            {
                LeitaiId = tableId
            };
            var response = await MessageSendHelper.CsCrossarenaviewfight(request);
            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                return;
            }
        }
        /// <summary>
        ///  挑战擂台
        /// </summary>
        /// <param name="tableId">0快速匹配,-1退出快速匹配,其他上擂</param>
        /// <param name="successAction"></param>
        public async void ReqCrossArenaAttack(int tableId, Action successAction)
        {
            if (tableId == -1)
            {
                CrossArenaInfo.QueId = 0;
                CrossArenaInfo.TableId = 0;
            }

            CS_CrossArenaAtt request = new CS_CrossArenaAtt()
            {
                LeitaiId = tableId
            };
            var response = await MessageSendHelper.CsCrossarenaatt(request);
            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                return;
            }

            currTableInfo = null;
            successAction?.Invoke();
            OnCrossArenaMatching?.Invoke();
        }
        /// <summary>
        /// 下擂台
        /// </summary>
        /// <param name="tableId"></param>
        public async void ReqCrossArenaQuit(int tableId, Action successAction)
        {
            CS_CrossArenaQuit request = new CS_CrossArenaQuit()
            {
                LeitaiId = tableId
            };
            var response = await MessageSendHelper.CsCrossarenaquit(request);
            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                return;
            }
            successAction?.Invoke();
        }

        public async void ReqCrossArenaLike(int tableId, bool isAttackWin, Action successAction)
        {
            CS_CrossArenaGuess request = new CS_CrossArenaGuess()
            {
                LeitaiId = tableId,
                IsWin = isAttackWin ? 1 : 2
            };
            var response = await MessageSendHelper.CsCrossarenaguess(request);
            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                return;
            }
            successAction?.Invoke();
        }

        [MessageHandler(MessageId.SC_CrossArenaEvents)]
        private void OnRespCrossArenaEvents(SC_CrossArenaEvents response)
        {
            AdventureEventMsgs.Clear();
            // PassThroughEventMsgs.Clear();
            EventTenWinningDatas.Clear();
            CanTenWinningCount = 0;

            for (int i = 0; i < response.Events.count; i++)
            {
                var evt = response.Events[i];
                var cfg = LogicConfigManager.Instance.CrossArenaEvent_id[evt.EventId];
                if (cfg == null)
                {
                    continue;
                }

                if (cfg.type == 1)
                {
                    AdventureEventMsgs[evt.EventId] = evt;
                }
                // else if (cfg.type == 2)
                // {
                //     PassThroughEventMsgs[evt.EventId] = evt;
                // }
            }


            for (int i = 0; i < response.TenWIN.EventIdsCurr.Count; i++)
            {
                int evtId = response.TenWIN.EventIdsCurr[i];
                bool isFinish = response.TenWIN.EventIdsFlish.Contains(evtId);
                ContestArenaTenEnum status = ContestArenaTenEnum.None;

                var data = new ContestArenaTenWinningData()
                {
                    EventId = evtId,
                    CurStatus = status
                };

                if (isFinish)
                {
                    status = ContestArenaTenEnum.Finish;
                }
                else
                {
                    status = ContestArenaTenEnum.Unlock;
                    CanTenWinningCount += 1;
                }

                data.CurStatus = status;

                EventTenWinningDatas.Add(data);
            }

            EventTenWinningScore = response.TenWIN.Jifen;
            EventTenWinningDatas = EventTenWinningDatas.OrderBy((a) => a.EventId).ToList();
            for (int i = 0; i < EventTenWinningDatas.Count; i++)
            {
                var data = EventTenWinningDatas[i];
                if (data.CurStatus == ContestArenaTenEnum.Unlock)
                {
                    data.CurStatus = ContestArenaTenEnum.Curr;
                    break;
                }
            }
            OnCrossArenaEventList?.Invoke();
        }

        public async void ReqCrossArenaEvent(int eventId, string parm = null)
        {
            CS_CrossArenaEvent request = new CS_CrossArenaEvent()
            {
                EventId = eventId,
            };
            if (!string.IsNullOrEmpty(parm))
            {
                request.Parm = parm;
            }

            var response = await MessageSendHelper.CsCrossarenaevent(request);
            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                return;
            }

            OnCrossArenaEvent?.Invoke(eventId);
        }

        public async void ReqCrossArenaTableDetail(int tableId)
        {
            CS_CrossArenaTableOneInfo request = new CS_CrossArenaTableOneInfo()
            {
                TableId = tableId
            };
            var response = await MessageSendHelper.CsCrossarenatableoneinfo(request);
            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                return;
            }
            OnCrossArenaTableDetail?.Invoke(response);
        }

        public async void ReqCrossArenaQueAll()
        {
            CS_CrossArenaQueAll request = new CS_CrossArenaQueAll()
            {
                SceneId = CrossArenaInfo.SceneId
            };
            var response = await MessageSendHelper.CsCrossarenaqueall(request);
            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                return;
            }
            SceneFightPlayer?.Clear();
            // response.QueueTable.AddRange(response.Queue);
            SceneFightPlayer = response.Queue;
            OnCrossArenaQueueAll?.Invoke();
        }

        public async void ReqCrossArenaChoose(int sceneId)
        {
            CS_CrossArenaChoose request = new CS_CrossArenaChoose()
            {
                SceneId = sceneId
            };
            // StartCacheTableInfos();
            var response = await MessageSendHelper.CsCrossarenachoose(request);
            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                return;
            }

            if (response.SceneId == 0)
            {
                return;
            }

            // EndCacheTableInfos();
            if (CrossArenaInfo.SceneId != response.SceneId)
            {
                ScreenDataList.Clear();
                CrossArenaInfo.SceneId = response.SceneId;
                OnCrossArenaChangeLevel?.Invoke();
            }
        }

        public async ETTask<SC_CrossArenaGradePanel> ReqCrossArenaGradePanel()
        {
            CS_CrossArenaGradePanel request = new CS_CrossArenaGradePanel();
            var response = await MessageSendHelper.CsCrossarenagradepanel(request);
            return response;
        }

        public async ETTask<SC_CrossArenaWeekBoxPanel> ReqCrossArenaWeekBoxPanel()
        {
            CS_CrossArenaWeekBoxPanel request = new CS_CrossArenaWeekBoxPanel();
            return await MessageSendHelper.CsCrossarenaweekboxpanel(request);
        }

        public async void ReqCrossArenaWeekBoxReward(int taskId)
        {
            CS_CrossArenaWeekBoxReward request = new CS_CrossArenaWeekBoxReward()
            {
                Pos = taskId
            };
            var response = await MessageSendHelper.CsCrossarenaweekboxreward(request);
            if (response.Ret.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.Ret.RetCode_, response.Ret.Params);
                return;
            }

            OnCrossArenaWeekBoxReward?.Invoke();
        }

        public async ETTask ReqCrossArenaWinPanel()
        {
            CS_CrossArenaWinPanel request = new CS_CrossArenaWinPanel();
            var response = await MessageSendHelper.CsCrossarenawinpanel(request);
            tenWinningGotIds.Clear();
            for (int i = 0; i < response.Ids.Count; i++)
            {
                tenWinningGotIds.Add(response.Ids[i], true);
            }
        }
        public async void ReqCrossArenaWinTask(int winning)
        {
            CS_CrossArenaWinTask request = new CS_CrossArenaWinTask();

            var response = await MessageSendHelper.CsCrossarenawintask(request);
            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                return;
            }

            foreach (var id in response.Ids)
            {
                if (!tenWinningGotIds.ContainsKey(id))
                {
                    tenWinningGotIds.Add(id, true);
                }
            }
            OnCrossArenaWinTask?.Invoke();
        }

        public async void ReqCrossArenaActivityTime()
        {
            CS_Claim10WinActivityTime request = new CS_Claim10WinActivityTime();
            var response = await MessageSendHelper.CsClaim10winactivitytime(request);
            CrossArenaInfo.TenOpenTime = response.TenOpenTime;
            CrossArenaInfo.TenCloseTime = response.TenCloseTime;
            OnCrossArenaActivityTime?.Invoke();
        }

        public async void ReqCrossArenaUseProtect()
        {
            CS_UseWinProtectCard request = new CS_UseWinProtectCard();
            var response = await MessageSendHelper.CsUsewinprotectcard(request);
            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                return;
            }

            TipsView.ShowTipsView(8884);
        }
        
        [MessageHandler(MessageId.SC_CrossArenaLtDel)]
        public void OnRespCrossArenaLtDel(SC_CrossArenaLtDel response)
        {
            RemoveScreenTableInfo(response.TableId);
        }

        public async void ReqCrossArenaTablePage(int page)
        {
            CS_CrossArenaTablePage request = new CS_CrossArenaTablePage()
            {
                Page = page
            };
            var response = await MessageSendHelper.CsCrossarenatablepage(request);
            if (response.Ret.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.Ret.RetCode_, response.Ret.Params);
                return;
            }

            var screenId =  0;
            bool isClear = false;
            for (int i = 0; i < response.Tables.Count; i++)
            {
                var info = response.Tables[i];
                screenId = info.GetScreenId();
                if (isClear == false)
                {
                    var screenData = GetScreenDataById(screenId);
                    screenData?.ClearTableInfos();
                    isClear = true;
                }
                AddScreenTableInfo(info);
            }

            response.TotalPage = screenId - 1;
            OnCrossArenaTablePage?.Invoke(response);
        }
        
        public async void ReqCrossArenaQueuePage(int page)
        {
            CS_CrossArenaQueuePanel request = new CS_CrossArenaQueuePanel()
            {
                Page = page
            };
            var response = await MessageSendHelper.CsCrossarenaqueuepanel(request);
            if (response.Ret.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.Ret.RetCode_, response.Ret.Params);
                return;
            }

            response.TotalPage = page;
            OnCrossArenaQueuePage?.Invoke(response);
        }

        public void ReqCrossArenaLeaveQueuePanel()
        {
            CS_PlayerLeaveQueuePanel request = new CS_PlayerLeaveQueuePanel();
            MessageSendHelper.CsPlayerleavequeuepanel(request);
        }
        #endregion

        #region 新修改，准备阶段场景填充

        public bool EnterReadyView { get; private set; }
        private SC_CrossArenaTableReadyFight temp_TableReady;

        public SC_CrossArenaTableReadyFight Temp_TableReady
        {
            get
            {
                EnterReadyView = false;
                return temp_TableReady;
            }
        }

        [MessageHandler(MessageId.SC_CrossArenaTableReadyFight)]
        private void OnSC_CrossArenaTableReadyFight(SC_CrossArenaTableReadyFight request)
        {
            if (GameDocument.Instance.FightManager.IsInBattle || SceneSwitcher.IsLoading)
            {
                temp_TableReady = request;
                EnterReadyView = true;
            }
            else
            {
                temp_TableReady = null;
                EnterReadyView = false;
                GameDocument.Instance.UIManager.ShowUI<ContestArenaReadyView>().Init(request);
            }
        }

        /// <summary>
        /// state != 0  代表玩家准备
        /// </summary>
        public async ETTask<bool> Send_CS_CrossArenaReadyFight(int state = 1)
        {
            CS_CrossArenaReadyFight send = new CS_CrossArenaReadyFight();
            send.State = state;
            var reqeust = await MessageSendHelper.CsCrossarenareadyfight(send);
            if (reqeust.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                return true;
            }
            return false;
        }
        #endregion

        private void OnEventFightResult(object arg1, object arg2)
        {
            BattleSubTypeEnum battleSubType = (BattleSubTypeEnum)arg1;
            if (battleSubType != BattleSubTypeEnum.BsteMatchArenaLeitai)
            {
                return;
            }
            PetFightSettleView.FightResult fightResult = (PetFightSettleView.FightResult)arg2;

            IsLoseGuide = fightResult != PetFightSettleView.FightResult.Win;
        }
    }
}