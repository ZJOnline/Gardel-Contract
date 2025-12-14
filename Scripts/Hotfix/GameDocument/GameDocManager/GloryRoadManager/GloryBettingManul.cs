using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using GPCommon;
using JetBrains.Annotations;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ETHotfix.GameManager
{
    /// <summary> 荣誉之路竞猜类 </summary>
    public class GloryBettingManul
    {
        public int CHATMSG_LIMIT_WEIGHT => GloryInfo.GetConstConfig.betflymsgmaxweight;
        public int CHATMSG_SEND_CD => GloryInfo.GetConstConfig.commentsendinterval;

        /// <summary> 当前存在的竞猜 </summary>
        public BettingInstance CurrentBetting { get; private set; }
        /// <summary> 竞猜记录列表 </summary>
        public List<BettingRecord> BettingRecordList { get; private set; } = new List<BettingRecord>();

        /// <summary> 竞猜外部信息获取接口 </summary>
        public IGloryBettingInfo GloryInfo { get; }

        /// <summary> 聊天信息 </summary>
        List<BettingChatMsg> m_cachedChatMsg = new List<BettingChatMsg>();
        /// <summary> 是否查看了红点/// </summary>
        public bool IsLookRecord = false;
        public GloryBettingManul(IGloryBettingInfo gloryInfo)
        {
            GloryInfo = gloryInfo;
            MessageDispatcher.AddListener(MessageId.SC_ClaimGloryRoadBattleTree, OnClaimGloryRoadBattleTreeReceived);
            MessageDispatcher.AddListener(MessageId.SC_RefreshGloryRoadQuizInfo, OnRefreshGloryRoadQuizInfoReceived);
            MessageDispatcher.AddListener(MessageId.SC_RefreshGloryRoadQuizOdds, OnRefreshGloryRoadQuizOddsReceived);
            MessageDispatcher.AddListener(MessageId.SC_GloryRoadAddComment, OnReceivedNewComment);
            MessageDispatcher.AddListener(MessageId.SC_GloryRoadQuizRecordAdd, OnQuizRecordAdd);
            MessageDispatcher.AddListener(MessageId.SC_GloryRoadQuizRecord, OnQuizRecordUpdate);
        }

        public async ETTask<bool> BeginSendChatMsg(string chatMsg)
        {
            int strWeight = chatMsg.GetStringWeight();
            if (CHATMSG_LIMIT_WEIGHT < strWeight)
            {
                TipsView.ShowTipsView(string.Format(GameDocument.Instance.StrLib[9231], CHATMSG_LIMIT_WEIGHT));
                return false;
            }

            var response = await MessageSendHelper.CsGloryroadquizcomment(new CS_GloryRoadQuizComment { Content = chatMsg });
            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.RetCode);
                return false;
            }
            else
            {
                return true;
            }
        }

        /// <summary> 获取缓存弹幕记录 </summary>
        public List<BettingChatMsg> DequeueCacheChatMsg()
        {
            List<BettingChatMsg> res = new List<BettingChatMsg>(m_cachedChatMsg);
            m_cachedChatMsg.Clear();
            return res;
        }

        private void OnQuizRecordUpdate(object obj)
        {
            if (obj is SC_GloryRoadQuizRecord msg)
            {
                BettingRecordList.Clear();
                foreach (var record in msg.Records)
                    BettingRecordList.Add(new BettingRecord(record));
                EventManager.Dispatch(HotfixEventId.OnInitGloryRoadBettingRecord);
            }
        }

        private void OnClaimGloryRoadBattleTreeReceived(object obj)
        {
            if (obj is SC_ClaimGloryRoadBattleTree msg)
            {
                UpdateBetData(msg.QuizInfo);
                m_cachedChatMsg.Clear();
                if (msg.Comment != null)
                {
                    foreach (var chatMsg in msg.Comment)
                        m_cachedChatMsg.Add(new BettingChatMsg(chatMsg.Content, chatMsg.FromIdx));
                }
            }
        }

        private void OnQuizRecordAdd(object obj)
        {
            if (obj is SC_GloryRoadQuizRecordAdd msg)
            {
                var newBettingRec = new BettingRecord(msg.Records);
                BettingRecordList.Add(newBettingRec);
                EventManager.Dispatch(HotfixEventId.OnGloryRoadBettingDataChanged, newBettingRec);
                EventManager.Dispatch(HotfixEventId.OnGloryRoadBettingRecordReceived, newBettingRec);
                GameDocument.Instance.UIManager.ShowWindowWithSequence<GloryBettingNoticeView>((s) => ((GloryBettingNoticeView)s).SetData(newBettingRec));
            }
        }

        private void OnReceivedNewComment(object obj)
        {
            if (obj is SC_GloryRoadAddComment msg)
            {
                EventManager.Dispatch(HotfixEventId.OnGloryRoadBettingMsgReceived,
                    new BettingChatMsg(msg.Content.Content, msg.Content.FromIdx));
            }
        }

        private void OnRefreshGloryRoadQuizOddsReceived(object obj)
        {
            if (obj is SC_RefreshGloryRoadQuizOdds msg)
            {
                if (CurrentBetting != null)
                {
                    CurrentBetting.UpdateOdds(msg);
                }
            }
        }

        private void OnRefreshGloryRoadQuizInfoReceived(object obj)
        {
            if (obj is SC_RefreshGloryRoadQuizInfo msg)
            {
                UpdateBetData(msg.Info);
            }
        }

        public void UpdateBetData(GloryRoadQuizInfo info)
        {
            if (info == null)
            {
                CurrentBetting = null;
                return;
            }

            if (CurrentBetting != null)
            {
                CurrentBetting.UpdateInfo(info);
            }
            else
            {
                CurrentBetting = new BettingInstance(GloryInfo, info);
            }

            EventManager.Dispatch(HotfixEventId.OnGloryRoadBettingDataChanged);
            EventManager.Dispatch(HotfixEventId.OnGloryRoadBettingEnaleChange);
        }

        public void Reset()
        {
            CurrentBetting = null;
            BettingRecordList.Clear();
        }

        /// <summary> 竞猜记录 </summary>
        public class BettingRecord
        {
            public NodePlayerInfo Left
            {
                get
                {
                    var players = GameDocument.Instance.GloryRoadManager.GetPlayersOnMatchNode(m_matchNodeId);
                    return players[0];
                }
            }
            public NodePlayerInfo Right
            {
                get
                {
                    var players = GameDocument.Instance.GloryRoadManager.GetPlayersOnMatchNode(m_matchNodeId);
                    return players[1];
                }
            }
            /// <summary> 竞猜结果 </summary>
            public bool IsWin => BettingIncoming.Num > 0;
            /// <summary> 竞猜盈亏 </summary>
            public RewardView BettingIncoming { get; }
            public int QuizCostCount { get; }
            /// <summary> 获胜方 </summary>
            public NodePlayerInfo Winner
            {
                get
                {
                    var players = GameDocument.Instance.GloryRoadManager.GetPlayersOnMatchNode(m_matchNodeId);
                    foreach (var player in players)
                    {
                        if (player.PlayerIdx == m_winPlayerIdx) return player;
                    }
                    return default;
                }
            }

            public string NameOfMatch
            {
                get
                {
                    var stage = GameDocument.Instance.GloryRoadManager.GetMatchSchedule(m_matchNodeId);
                    var conf = GameDocument.Instance.GloryRoadManager.GetGloryRoadStageConfig((int)stage);
                    return GameDocument.Instance.StrLib[conf.name];
                }
            }
            public long BattleRecordId
            {
                get
                {
                    if (!string.IsNullOrEmpty(m_recordId))
                        return long.Parse(m_recordId);
                    return 0;
                }
            }

            private readonly int m_matchNodeId;
            private readonly string m_winPlayerIdx;
            private readonly string m_recordId;

            public BettingRecord(GloryRoadQuizRecord records)
            {
                m_matchNodeId = records.BattleIndex;
                m_winPlayerIdx = records.WinPlayerIdx;
                BettingIncoming = new RewardView(records.Reward);
                m_recordId = records.LinkBattleRecordId;
                QuizCostCount = records.QuizCostCount;
            }

            public bool IsWinner(NodePlayerInfo player)
            {
                return player.PlayerIdx == m_winPlayerIdx;
            }
        }

        /// <summary> 竞猜聊天信息 </summary>
        public struct BettingChatMsg
        {
            public string Content { get; }
            public string PlayerId { get; }

            public BettingChatMsg(string content, string playerId)
            {
                Content = content;
                PlayerId = playerId;
            }

            public override string ToString()
            {
                return Content;
            }
        }

        /// <summary> 竞猜实例 </summary>
        public class BettingInstance
        {
            /// <summary> 对应比赛ID </summary>
            public int MatchNodeId { get; private set; }
            /// <summary> 竞猜外部信息获取接口 </summary>
            IGloryBettingInfo m_gloryInfo;
            /// <summary> 竞猜结束时间 </summary>
            public long BettingEndTime { get; private set; }
            /// <summary> 竞猜选项 </summary>
            Dictionary<string, BettingOption> m_options = new Dictionary<string, BettingOption>();
            /// <summary> 竞猜选中玩家 </summary>
            string m_selPlayerIdx;
            private GPCommon.Timer _updateTimer;

            /// <summary> 下注选项 </summary>
            public BettingOption SelectOption
            {
                get
                {
                    m_options.TryGetValue(m_selPlayerIdx, out BettingOption value);
                    return value;
                }
            }

            /// <summary> 指示该竞猜是否还可以下注 </summary>
            public bool EnableBet => IsInOfTime && m_selPlayerIdx.IsNullOrEmpty();
            /// <summary> 指示该竞猜是否处于下注时间段 </summary>
            public bool IsInOfTime => CommonTools.ServerTime.DateTimeToTimestamp() < BettingEndTime;
            public BettingInstance(IGloryBettingInfo gloryInfo, GloryRoadQuizInfo info)
            {
                m_gloryInfo = gloryInfo;
                UpdateInfo(info);
            }

            /// <summary> 更新竞猜数据 </summary>
            /// <param name="info"></param>
            public void UpdateInfo(GloryRoadQuizInfo info)
            {
                MatchNodeId = info != null ? info.BattleIndex : default;
                BettingEndTime = info != null ? info.QuizEndTime : default;
                m_selPlayerIdx = info != null ? info.PlayerSupport : default;

                m_options.Clear();
                if (info != null)
                {

                    foreach (var optionInfo in info.Odds)
                    {
                        if (m_options.TryGetValue(optionInfo.PlayerIdx, out BettingOption value))
                            value.SetOdds(optionInfo.NewOdds);
                        else
                            m_options.Add(optionInfo.PlayerIdx, new BettingOption(optionInfo.PlayerIdx, optionInfo.NewOdds));
                    }
                }
                float time = (float)(BettingEndTime - CommonTools.CurrentTimestamp) / 1000f;
                if (_updateTimer != null)
                {
                    _updateTimer.TryKill();
                    _updateTimer = null;
                }
                if (time > 0)
                {
                    _updateTimer = GPCommon.Timer.DelayAction(time, () =>
                     {
                         EventManager.Dispatch(HotfixEventId.OnGloryRoadBettingEnaleChange);
                     });
                }
                EventManager.Dispatch(HotfixEventId.OnGloryRoadBettingEnaleChange);
            }

            /// <summary> 玩家下注 </summary>
            /// <param name="betTarget"></param>
            /// <returns></returns>
            public async ETTask BeginBet(BettingOption betTarget)
            {
                if (!EnableBet) return;
                if (!m_options.ContainsKey(betTarget.PlayerId)) return;

                var response = await MessageSendHelper.CsGloryroadquizsupportplayer(new CS_GloryRoadQuizSupportPlayer { SupportedPlayer = betTarget.PlayerId });
                if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
                {
                    TipsView.ShowTipsView(response.RetCode);
                }
                else
                {
                    m_selPlayerIdx = betTarget.PlayerId;

                    EventManager.Dispatch(HotfixEventId.OnGloryRoadSupportPlayerChanged);
                    EventManager.Dispatch(HotfixEventId.OnGloryRoadBettingEnaleChange);
                }
            }

            /// <summary> 获取双方玩家 </summary>
            /// <returns></returns>
            public List<NodePlayerInfo> GetPlayers()
            {
                return m_gloryInfo.GetPlayersOnMatchNode(MatchNodeId);
            }

            /// <summary> 根据玩家ID获取玩家信息 </summary>
            /// <param name="playerId"></param>
            /// <returns></returns>
            public NodePlayerInfo GetPlayerInfoByPlayerId(long playerId)
            {
                return m_gloryInfo.GetPlayerInfoByPlayerId(playerId.ToString());
            }

            public EnumGloryRoadSchedule GetMatchSchedule()
            {
                return m_gloryInfo.GetMatchSchedule(MatchNodeId);
            }

            /// <summary> 更新赔率信息 </summary>
            /// <param name="msg"></param>
            public void UpdateOdds(SC_RefreshGloryRoadQuizOdds msg)
            {
                foreach (var oddInfo in msg.NewOdds)
                {
                    if (m_options.TryGetValue(oddInfo.PlayerIdx, out BettingOption value))
                        value.SetOdds(oddInfo.NewOdds);
                }

                EventManager.Dispatch(HotfixEventId.OnGloryRoadOddChanged);
            }

            public List<BettingOption> GetOptins()
            {
                return m_options.Values.ToList();
            }
        }

        /// <summary> 竞猜项 </summary>
        public class BettingOption
        {
            /// <summary> 玩家ID </summary>
            public string PlayerId { get; }
            /// <summary> 赔率 </summary>
            public double Odds { get; private set; }

            public BettingOption(string playerId, double odds)
            {
                PlayerId = playerId;
                Odds = odds;
            }

            public void SetOdds(double odds)
            {
                Odds = odds;
            }
        }
    }
}
