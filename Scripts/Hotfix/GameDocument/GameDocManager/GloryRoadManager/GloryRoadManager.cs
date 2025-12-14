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
    /// 赛程状态
    /// </summary>
    public enum ScheduleState
    {
        NotStarted,
        Doing,
        End
    }
    public struct GloarySchedule
    {
        /// <summary>
        /// 阶段
        /// </summary>
        public EnumGloryRoadSchedule Stage;
        /// <summary>
        /// 状态
        /// </summary>
        public ScheduleState State;
        /// <summary>
        /// 开始时间(当未开始表示的到达stage的时间，当一开始表示的到达stage下一阶段的时间)
        /// </summary>
        public long StartTime;
    }
    public enum EnumScheduleGroup
    {
        Egrs21 = 1,
        Egrs84 = 3,
        Egrs6432 = 6,
    }
    /// <summary> 战斗记录 </summary>
    public class GloryBattleRecord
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
                if (GameDocument.Instance.GloryRoadManager.NodeMessageDic.ContainsKey(m_matchNodeId))
                {
                    var nodeMessage = GameDocument.Instance.GloryRoadManager.NodeMessageDic[m_matchNodeId];
                    if (!string.IsNullOrEmpty(nodeMessage.LinkBattleRecordId))
                        return int.Parse(nodeMessage.LinkBattleRecordId);
                }
                return 0;
            }
        }
        public BinaryTreeNode<int> MatchNode => m_matchNode;

        private readonly BinaryTreeNode<int> m_matchNode;
        private readonly int m_matchNodeId;
        private readonly string m_winPlayerIdx;

        public GloryBattleRecord(BinaryTreeNode<int> matchNode)
        {
            m_matchNode = matchNode;
            m_matchNodeId = m_matchNode.Data;

        }

        public bool IsLeftWin()
        {
            int id = m_matchNode.LeftTree.Data;
            if (GameDocument.Instance.GloryRoadManager.NodeMessageDic.ContainsKey(id))
            {
                var nodeMessage = GameDocument.Instance.GloryRoadManager.NodeMessageDic[id];
                return nodeMessage.Win == 1;
            }
            return false;
        }
        public bool IsRightWin()
        {
            int id = m_matchNode.RightTree.Data;
            if (GameDocument.Instance.GloryRoadManager.NodeMessageDic.ContainsKey(id))
            {
                var nodeMessage = GameDocument.Instance.GloryRoadManager.NodeMessageDic[id];
                return nodeMessage.Win == 1;
            }
            return false;
        }
    }


    public partial class GloryRoadManager : GameDocManagerBase, IRevertableManager, IGloryBettingInfo, IFunctionUnLock
    {
        public const bool EnableRecord = true;
        /// <summary>
        /// 当前赛程
        /// </summary>
        public EnumGloryRoadSchedule CurSchedule { private set; get; }
        private EnumGloryRoadSchedule NextSchedule;
        private long NextStartTime;
        const EnumGloryRoadSchedule FirstSchedule = EnumGloryRoadSchedule.Egrs6432;
        const int MaxCount = 64;
        int maxLayer;
        bool isGetRefresh = false;

        public int TopRank { get; private set; }
        public int LocalAreanaRank { get; private set; }
        public long NextOpenTime { get; private set; }

        public GloarySchedule CurrentSchedule;

        public int RedPacketCount;

        private string mRedTip;
        private string mNoticeTip;
        public DateTime RedPacketEndTime { get; private set; }

        public Excel.GloryRoadConfig GetConstConfig => GameDoc.ExcelLoader.GetExcelData<Excel.GloryRoadConfig>()["id"][1];

        public SC_ClaimRanking RankingInfo;
        public Dictionary<string, NodePlayerInfo> NodePlayerDic = new Dictionary<string, NodePlayerInfo>();
        public Dictionary<int, NodeMessage> NodeMessageDic = new Dictionary<int, NodeMessage>();
        public List<BinaryTreeNode<int>> TreeNodes = new List<BinaryTreeNode<int>>();
        public BinaryTreeCollection<int> TreeCollection;
        public Dictionary<int, BinaryTreeNode<int>> TreeDic = new Dictionary<int, BinaryTreeNode<int>>();
        public GloryBettingManul BettingManul { get; private set; }
        public bool IsGetTreeData { get => isGetTreeData; }


        public event System.Action InitRoadInfoAction;
        public event System.Action UpdateRanking;
        public event System.Action GloryRoadBattleUpdate;
        public event System.Action<List<int>> GloryRoadBattleRefresh;
        public event System.Action RefreshBattleScheduleAction;
        public event System.Action ClaimGloryRoadBattleTreeAction;
        public Action RedPacketEvent;
        /// <summary>
        /// 包含阶段的范围
        /// </summary>
        public Dictionary<EnumScheduleGroup, List<int>> StageGroupRange = new Dictionary<EnumScheduleGroup, List<int>> { };
        /// <summary>
        /// 显示二叉树节点层级范围
        /// </summary>
        public Dictionary<EnumScheduleGroup, List<int>> StageGroupLayerRange = new Dictionary<EnumScheduleGroup, List<int>>{ { EnumScheduleGroup.Egrs21,new List<int>() {1,2} } ,
        { EnumScheduleGroup.Egrs84,new List<int>() {1,4} },{ EnumScheduleGroup.Egrs6432,new List<int>() {4,7} }};
        private bool isGetTreeData = false;
        public Dictionary<int, GloryBattleRecord> BattleRecords = new Dictionary<int, GloryBattleRecord>();
        #region 配置

        private MultiKeyDictionary<GloryRoadStageConfig> gloryRoadStageConfig;

        public Excel.GloryRoadConfig gloryRoadConfig;
        public GloryRoadStageConfig GetGloryRoadStageConfig(int stage)
        {
            GloryRoadStageConfig config = gloryRoadStageConfig["id"][stage];
            if (config == null)
            {
                Debug.LogError($"not find {stage} in GloryRoadStageConfig");
            }
            return config;
        }

        #endregion

        protected override void OnInit()
        {
            BettingManul = new GloryBettingManul(this);
            maxLayer = (int)Mathf.Log(MaxCount, 2) + 1;
            CurrentSchedule.Stage = EnumGloryRoadSchedule.Egrs6432;
            gloryRoadConfig = GameDoc.ExcelLoader.GetExcelData<Excel.GloryRoadConfig>()["id"][1];
            gloryRoadStageConfig = GameDoc.ExcelLoader.GetExcelData<GloryRoadStageConfig>();
            InitGloryRoadStageConfig();
            InitGloryTreeNodes();
            TreeCollection.InorderSearch((node) =>//初始化录像列表
            {
                if (!node.IsLeaf)
                {
                    BattleRecords.Add(node.Data, new GloryBattleRecord(node));
                }
            });
            GameDoc.UIManager.OnViewModelShow += UIManager_OnViewModelShow;

        }

        private void InitGloryRoadStageConfig()
        {
            StageGroupRange.Clear();
            foreach (GloryRoadStageConfig item in gloryRoadStageConfig)
            {
                if (item.range.Count == 2)
                {
                    StageGroupRange.Add((EnumScheduleGroup)item.id, item.range);
                }
            }
        }

        public override void Reset()
        {
            isGetRefresh = false;
            NextOpenTime = 0;
            CurSchedule = EnumGloryRoadSchedule.EgrsNull;
            NextSchedule = EnumGloryRoadSchedule.EgrsNull;
            RedPacketCount = 0;
            RedPacketEndTime = DateTime.MinValue;
            isReqTree = false;
            TopRank = -1;
            LocalAreanaRank = -1;
            CurrentSchedule.Stage = EnumGloryRoadSchedule.Egrs6432;
            CurrentSchedule.StartTime = 0;
            CurrentSchedule.State = ScheduleState.NotStarted;
            RedPacketCount = 0;
            RankingInfo = null;
            isGetTreeData = false;
            NodePlayerDic.Clear();
            NodeMessageDic.Clear();
        }

        public void RevertManager()
        {
            isReqTree = false;
            isGetRefresh = false;
        }
        #region 比赛二叉树
        private void InitGloryTreeNodes()
        {
            int index = 0;
            TreeDic.Clear();
            for (int i = 1, j = 1; i <= MaxCount; i = (int)Mathf.Pow(2, j), j++)
            {
                for (int n = 0; n < i; n++)
                {
                    BinaryTreeNode<int> node = new BinaryTreeNode<int>(index);
                    TreeNodes.Add(node);
                    int nodeId = node.Data;
                    TreeDic.Add(nodeId, node);
                    index++;
                }
            }

            TreeCollection = new BinaryTreeCollection<int>(TreeNodes, maxLayer);
        }



        public void SetSchedule()
        {
            if (NextOpenTime > CommonTools.CurrentTimestamp)//整个赛程未开始
            {
                CurrentSchedule.Stage = EnumGloryRoadSchedule.EgrsNull;
                CurrentSchedule.StartTime = NextOpenTime;
                CurrentSchedule.State = ScheduleState.NotStarted;
            }
            else
            {
                if (CurSchedule == EnumGloryRoadSchedule.EgrsNull && NextSchedule == EnumGloryRoadSchedule.EgrsNull)
                {
                    Debug.LogError("服务器数据有误：活动已开始，当前和下个状态却为空闲");
                    return;
                }
                if (CurSchedule != EnumGloryRoadSchedule.EgrsNull && NextSchedule != EnumGloryRoadSchedule.EgrsNull)
                {
                    Debug.LogError("服务器数据有误：当前和下个状态均不为空闲");
                    return;
                }
                //正常情况为：空闲和赛程交替出现
                if (CurSchedule == EnumGloryRoadSchedule.EgrsNull)//表示当前阶段未开始
                {
                    CurrentSchedule.Stage = NextSchedule;
                    CurrentSchedule.StartTime = NextStartTime;
                    CurrentSchedule.State = ScheduleState.NotStarted;
                }
                else
                {
                    CurrentSchedule.Stage = CurSchedule;
                    CurrentSchedule.StartTime = NextStartTime;
                    CurrentSchedule.State = ScheduleState.Doing;
                }

            }
            Debug.Log($"GloryRoad=》NextOpenTime：{NextOpenTime} CurrentTimestamp：{CommonTools.CurrentTimestamp}");
            Debug.Log($"GloryRoad=》NextSchedule：{NextSchedule} NextStartTime：{NextStartTime}");
            Debug.Log($"GloryRoad=》Stage：{CurrentSchedule.Stage} StartTime：{CurrentSchedule.StartTime} state:{CurrentSchedule.State}");
        }
        public GloarySchedule GetScheduleState(EnumGloryRoadSchedule stage)
        {
            GloarySchedule gloarySchedule = default;
            var config = GetGloryRoadStageConfig((int)stage);
            if (config.range.Count == 0)
            {
                Debug.LogError("传入数据有误");
                return gloarySchedule;
            }
            var list = StageGroupRange[(EnumScheduleGroup)stage].OrderBy((s) => GetScheduleNumber(s)).ToList();
            int startStage = list[0];
            int endStage = list[list.Count - 1];
            int currentNumber = GetScheduleNumber((int)CurrentSchedule.Stage);
            int startNumber = GetScheduleNumber(startStage);
            int endNumber = GetScheduleNumber(endStage);
            if (currentNumber < startNumber)
            { //还未开始，并且不知道开始时间
                gloarySchedule.Stage = stage;
                gloarySchedule.State = ScheduleState.NotStarted;
                gloarySchedule.StartTime = -1;
            }
            else if ((currentNumber >= startNumber) && (currentNumber <= endNumber))
            { //正在进行中或者未开始并指导开始时间
                gloarySchedule.Stage = CurrentSchedule.Stage;
                gloarySchedule.State = CurrentSchedule.State;
                gloarySchedule.StartTime = CurrentSchedule.StartTime;
            }
            else if ((currentNumber > endNumber))
            { //已经结束
                gloarySchedule.Stage = stage;
                gloarySchedule.State = ScheduleState.End;
                gloarySchedule.StartTime = -1;
            }
            return gloarySchedule;
        }

        public int GetScheduleNumber(int enumGlory)
        {
            if (enumGlory == 0)
            {
                return int.MaxValue;
            }
            return (int)enumGlory;
        }
        /// <summary>
        /// -1表示未参赛
        /// </summary>
        /// <param name="playerId"></param>
        /// <returns></returns>
        public int GetMinLayerByIdx(string playerId)
        {
            int minLayer = maxLayer + 1;
            TreeCollection.InorderSearch((s) =>
            {
                int id = s.Data;
                if (NodeMessageDic.ContainsKey(id))
                {
                    if (playerId == NodeMessageDic[id].PlayerIdx)
                    {
                        if (minLayer > s.Layer)
                        {
                            minLayer = s.Layer;
                        }
                    }
                }
            });
            if (maxLayer < minLayer)
            {
                return -1;
            }
            return minLayer;
        }
        public EnumGloryRoadSchedule GetGloryRoadSchedule(int layer)
        {
            return (EnumGloryRoadSchedule)(layer - 1);
        }
        public EnumGloryRoadSchedule GetPlayerSchedule(string playerIdx)
        {
            int layer = GetMinLayerByIdx(playerIdx);
            if (layer < 0)
            {
                return EnumGloryRoadSchedule.EgrsNull;
            }
            return GetGloryRoadSchedule(layer);
        }
        public EnumScheduleGroup GetGroup(int schedule)
        {
            foreach (var it in StageGroupRange)
            {
                if (schedule >= it.Value[0] && schedule <= it.Value[1])
                {
                    return it.Key;
                }
            }
            return default;
        }
        public NodePlayerInfo GetNodePlayerInfoByNodeId(int nodeId)
        {
            if (NodeMessageDic.ContainsKey(nodeId))
            {
                string idx = NodeMessageDic[nodeId].PlayerIdx;
                if (NodePlayerDic.ContainsKey(idx))
                {
                    return NodePlayerDic[idx];
                }
            }
            return null;
        }
        /// <summary>
        /// 通过层级显示数字（如1 为1 2为2 3为4 4为8...）
        /// </summary>
        /// <param name="layer"></param>
        /// <returns></returns>
        public int GetNodeNumberByLayer(int layer)
        {
            return (int)Mathf.Pow(2, layer - 1);
        }
        #endregion

        private void UIManager_OnViewModelShow(UIViewModelBase obj)
        {
            if (obj is MainView || obj is GloryRoadView || obj is GloryRoadRaceView)
            {
                if (isShowMessage())
                {
                    ShowMeesage();
                }
            }
        }


        private void ShowMeesage()
        {
            if (string.IsNullOrEmpty(mRedTip) && string.IsNullOrEmpty(mNoticeTip))
            {
                return;
            }
            var tip = string.Empty;
            var isRedTip = false;
            var TipsId = 0;
            if (!string.IsNullOrEmpty(mRedTip))
            {
                tip = mRedTip;
                isRedTip = true;
            }
            else
            {
                tip = mNoticeTip;
                TipsId = 3998;
            }

            mNoticeTip = string.Empty;
            mRedTip = string.Empty;
            GameDoc.UIManager.AddFunctionToShowUISequence(async () =>
            {
                MessageBox.Invoke(GameDocument.Instance.StrLib[333], tip, MessageBox.MessageBoxStyleFlag.BTN_OK, (flag) =>
                {
                    if (flag == MessageBox.MessageBoxStyleFlag.BTN_OK)
                    {
                        if (isRedTip)
                        {
                            GameDocument.Instance.UIManager.ShowUI<RedPacketView>();
                        }
                    }
                    else
                    {

                    }
                }, null, null, TipsId);

            });
        }
        private bool isShowMessage()
        {
            var view = GameDoc.UIManager.GetUIViewModel<MainView>();

            if (view != null && view.UIState == UIObject.EnumViewState.Shown)
            {
                return true;
            }

            var view2 = GameDoc.UIManager.GetUIViewModel<GloryRoadView>();
            if (view2 != null && view2.UIState == UIObject.EnumViewState.Shown)
            {
                return true;
            }

            var view3 = GameDoc.UIManager.GetUIViewModel<GloryRoadRaceView>();
            if (view3 != null && view3.UIState == UIObject.EnumViewState.Shown)
            {
                return true;
            }

            return false;

        }




        #region 红包
        public bool DayAdIsShow()
        {
            string str = PlayerPrefsUtils.GetString(PlayerPrefsUtils.GloryRoadAdFlag);
            if (str != null)
            {
                var dayOfYear = 0; var year = 0;
                int.TryParse(str.Split('^')[1], out dayOfYear);
                int.TryParse(str.Split('^')[0], out year);
                if (year == CommonTools.ServerTime.Year && dayOfYear == CommonTools.ServerTime.DayOfYear)//不是当天则需要显示红点
                {
                    return false;
                }
            }
            return true;
        }

        public void SetAdShowFlag()
        {
            string OldShowStr = PlayerPrefsUtils.GetString(PlayerPrefsUtils.GloryRoadAdFlag);
            string NewShowStr = CommonTools.ServerTime.Year + "^" + CommonTools.ServerTime.DayOfYear;
            if (OldShowStr == null)
            {
                PlayerPrefsUtils.SetString(PlayerPrefsUtils.GloryRoadAdFlag, NewShowStr);
            }
            else
            {
                string newStr = OldShowStr.Replace(OldShowStr, NewShowStr);
                PlayerPrefsUtils.SetString(PlayerPrefsUtils.GloryRoadAdFlag, newStr);
            }
        }
        #endregion
        #region 协议
        public void ReqClaimGloryRoadInfo()
        {
            _ = MessageSendHelper.CsClaimgloryroadinfo(new CS_ClaimGloryRoadInfo());
        }
        [MessageHandler(MessageId.SC_ClaimGloryRoadInfo)]
        public void OnClaimGloryRoadInfo(SC_ClaimGloryRoadInfo response)
        {
            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                return;
            }
            CurSchedule = response.CurSchedule;
            TopRank = response.TopRank;
            LocalAreanaRank = response.LocalArenaRank;
            NextOpenTime = response.NextOpenTime;
            if (isGetRefresh)
                SetSchedule();
            InitRoadInfoAction?.Invoke();
        }
        bool isReqTree = false;
        public void ReqClaimGloryRoadBattleTree()
        {
            if (isReqTree)
                return;
            isReqTree = true;
            _ = MessageSendHelper.CsClaimgloryroadbattletree(new CS_ClaimGloryRoadBattleTree());
        }
        [MessageHandler(MessageId.SC_ClaimGloryRoadBattleTree)]
        public void OnClaimGloryRoadBattleTree(SC_ClaimGloryRoadBattleTree response)
        {
            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                return;
            }
            _ = MessageSendHelper.CsGloryroadquizrecord(new CS_GloryRoadQuizRecord());
            isGetTreeData = true;
            NodePlayerDic.Clear();
            NodeMessageDic.Clear();
            foreach (var it in response.PlayerInfo)
            {
                NodePlayerDic.Add(it.PlayerIdx, it);
            }
            foreach (var it in response.Nodes)
            {
                NodeMessageDic.Add(it.NodeIndex, it);
            }
            ClaimGloryRoadBattleTreeAction?.Invoke();
        }
        [MessageHandler(MessageId.SC_RefreshBattleResult)]
        public void OnRefreshBattleResult(SC_RefreshBattleResult response)
        {
            foreach (var it in response.PlayerInfo)
            {
                if (!NodePlayerDic.ContainsKey(it.PlayerIdx))
                {
                    NodePlayerDic.Add(it.PlayerIdx, it);
                }
                else
                {
                    NodePlayerDic[it.PlayerIdx] = it;
                }
            }
            List<int> changeIds = new List<int>();
            foreach (var it in response.Nodes)
            {
                if (!NodeMessageDic.ContainsKey(it.NodeIndex))
                {
                    NodeMessageDic.Add(it.NodeIndex, it);
                }
                else
                {
                    NodeMessageDic[it.NodeIndex] = it;
                }
                changeIds.Add(it.NodeIndex);
            }
            GloryRoadBattleUpdate?.Invoke();
            GloryRoadBattleRefresh?.Invoke(changeIds);
        }
        [MessageHandler(MessageId.SC_RefreshBattleSchedule)]
        public void OnRefreshBattleSchedule(SC_RefreshBattleSchedule result)
        {
            CurSchedule = result.CurSchedule;
            NextSchedule = result.NextSchedule;
            NextStartTime = result.NextStartTime;
            isGetRefresh = true;
            if (NextOpenTime > 0)
                SetSchedule();
            if (CurSchedule == EnumGloryRoadSchedule.EgrsNull && NextSchedule == EnumGloryRoadSchedule.EgrsNull)
            {//赛季结束请求刷新排行榜
                ReqGetRank(true);
            }
            RefreshBattleScheduleAction?.Invoke();
        }

        public async void ReqGetRank(bool forceUpdate = false)
        {
            var data = await GameDocument.Instance.HonorWallManager.GetRankInstanceByRankDataTypeAsync(EnumRankingType.ErtGloryRoad);
            if (data != null)
            {
                RankingInfo = await data.GetRankingInfo(forceUpdate);
                UpdateRanking?.Invoke();
            }
        }

        public void ShowGloryRoadAd()
        {
            var islocked = GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.EfGloryRoad);
            if (NextOpenTime > 0 && DayAdIsShow() && islocked == false)
            {
                GameDoc.UIManager.ShowWindowWithSequence<GloryRoadAdView>();
            }
        }

        //领取红包奖励
        public async void Claimredbagrewards()
        {
            var response = await MessageSendHelper.CsClaimredbagrewards(new CS_ClaimRedBagRewards() { RedBagCount = RedPacketCount }, SessionType.GameServer, true);
            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                return;
            }
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                RedPacketEndTime = DateTime.MinValue;
                RedPacketEvent?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }

        //玩家选择操作
        public async void OperateBattleEnsuer(bool bManual)
        {
            var response = await MessageSendHelper.CsGloryroadmanualoperatebattle(new CS_GloryRoadManualOperateBattle() { Manual = bManual }, SessionType.GameServer, true);
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {

            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }

        [MessageHandler(MessageId.SC_GloryRoadManualOperateBattleEnsure)]
        private async void SC_GloryRoadManualOperateBattleEnsure(SC_GloryRoadManualOperateBattleEnsure sC_GloryRoadManualOperateBattleEnsure)
        {
            var endTime = CommonTools.TimestampToDateTime(sC_GloryRoadManualOperateBattleEnsure.WaitEndTime);
            var totalSeconds = (float)(endTime - CommonTools.ServerTime).TotalSeconds;
            var newTip = new CommonTipInfo
            {
                RemainHandleTime = totalSeconds,
                OperatingAfterStringResId = 9237,
                OperatingBeforeStringResId = 9236,
                EndTime = endTime,
                action = (flag) =>
                {
                    OperateBattleEnsuer(flag);
                }
            };
            await Awaiters.Until(() => GameClass.SceneSwitcher.IsLoading == false);
            MinecraftTipView.PopUI(newTip);
        }



        //提示
        [MessageHandler(MessageId.SC_RedBagMessage)]
        private void scRedBagMessage(SC_RedBagMessage sC_RedBagMessage)
        {
            mRedTip = string.Empty;
            if (sC_RedBagMessage.Type == 1) //晋级玩家
            {
                mRedTip = GameDocument.Instance.StrLib[3999];
            }
            else if (sC_RedBagMessage.Type == 2) //普通玩家
            {
                string names = string.Empty;
                for (int i = 0; i < sC_RedBagMessage.PlayerName.count; i++)
                {
                    names += sC_RedBagMessage.PlayerName[i];
                    if (i != sC_RedBagMessage.PlayerName.count - 1)
                    {
                        names += "、";
                    }
                }
                mRedTip = string.Format(GameDocument.Instance.StrLib[4202], names);
            }
            if (isShowMessage())
            {
                ShowMeesage();
            }
        }

        //红包开启
        [MessageHandler(MessageId.SC_RedBagOpen)]
        private void scRedBagOpen(SC_RedBagOpen sc_RedBagOpen)
        {
            RedPacketEndTime = CommonTools.TimestampToDateTime(sc_RedBagOpen.EndTime);
            RedPacketCount = 0;
            RedPacketEvent?.Invoke();

        }

        /// <summary>
        /// 入围通知
        /// </summary>
        /// <param name="sC_GloryRoadJoinNotice"></param>
        [MessageHandler(MessageId.SC_GloryRoadJoinNotice)]
        private void scGloryRoadJoinNotice(SC_GloryRoadJoinNotice sC_GloryRoadJoinNotice)
        {
            var starttime = CommonTools.TimestampToServerZoneDateTime(sC_GloryRoadJoinNotice.StartTime);
            mNoticeTip = string.Format(GameDocument.Instance.StrLib[3996], starttime);
            if (isShowMessage())
            {
                ShowMeesage();
            }
        }

        /// <summary>
        /// 晋级通知
        /// </summary>
        /// <param name="sC_GloryRoadPromotionNotice"></param>
        [MessageHandler(MessageId.SC_GloryRoadPromotionNotice)]
        private void scGloryRoadPromotionNotice(SC_GloryRoadPromotionNotice sC_GloryRoadPromotionNotice)
        {
            var config = GetGloryRoadStageConfig((int)sC_GloryRoadPromotionNotice.Schedule);
            if (config != null)
            {
                mNoticeTip = GameDoc.StrLib[sC_GloryRoadPromotionNotice.PromotionSuccess ? config.tipsid : config.failtipsid];
            }
            if (isShowMessage())
            {
                ShowMeesage();
            }
        }
        public async void ReqClaimGloryRoadNodeTeamRecord(int nodeId, System.Action<RecentPassed> action)
        {
            var response = await MessageSendHelper.CsClaimgloryroadnodeteamrecord(new CS_ClaimGloryRoadNodeTeamRecord() { NodeIndex = nodeId });
            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                return;
            }
            action?.Invoke(response.RecentPassed);
        }

        #endregion
        #region 流程测试代码
        public int TestStep = -1;
        const int time = 20000;
        /// <summary>
        /// 测试数据
        /// </summary>
        public void SetStep(int currentStep, int nextStep)
        {
            Debug.Log("currentStep:" + (EnumGloryRoadSchedule)currentStep + "nextStep:" + (EnumGloryRoadSchedule)nextStep);
            long addTime = time;
            if (currentStep == 0 && nextStep == 0)
            {
                addTime = 0;
                SC_ClaimGloryRoadInfo response = new SC_ClaimGloryRoadInfo()
                {
                    CurSchedule = EnumGloryRoadSchedule.EgrsNull,
                    NextOpenTime = (long)(CommonTools.CurrentTimestamp + time),
                    LocalArenaRank = -1,
                    TopRank = -1,
                    RetCode = new RetCode() { RetCode_ = RetCodeEnum.RceSuccess }
                };
                OnClaimGloryRoadInfo(response);
            }
            long currentTime = (long)CommonTools.CurrentTimestamp + addTime;
            CommonTools.DoResetNowTime(currentTime);
            SC_RefreshBattleSchedule result = new SC_RefreshBattleSchedule() { CurSchedule = (EnumGloryRoadSchedule)currentStep, NextSchedule = (EnumGloryRoadSchedule)nextStep, NextStartTime = currentTime + time };
            OnRefreshBattleSchedule(result);
        }

        public void AddStep()
        {
            int i = TestStep % 2;
            int j = TestStep / 2;
            int curStep = 0;
            int nextStep = 0;
            if (TestStep >= 0)
            {
                if (TestStep <= ((int)EnumGloryRoadSchedule.Egrs6432 * 2))
                {
                    if (i == 0)
                    {
                        curStep = j;
                        nextStep = 0;
                    }
                    else
                    {
                        curStep = 0;
                        nextStep = j;
                    }
                }
            }
            else
            {
                TestStep = (int)EnumGloryRoadSchedule.Egrs6432 * 2 + 1;
                AddStep();
                return;
            }


            SetStep(curStep, nextStep);
            TestStep--;
        }
        public void Restart()
        {
            TestStep = -1;
            float endTime = (float)(CommonTools.CurrentTimestamp + time * 1000);
            AddStep();
            GPCommon.Timer.Repeat(endTime, time / 1000, () =>
              {
                  AddStep();
              });
        }
        #endregion

        #region 竞猜

        public List<NodePlayerInfo> GetPlayersOnMatchNode(int matchNodeId)
        {
            List<NodePlayerInfo> list = new List<NodePlayerInfo>();

            NodePlayerInfo leftPlayer = null;
            NodePlayerInfo rightPlayer = null;
            if (TreeDic.ContainsKey(matchNodeId))
            {
                var node = TreeDic[matchNodeId];
                int leftId = node.LeftTree.Data;
                int rightId = node.RightTree.Data;
                if (NodeMessageDic.ContainsKey(leftId))
                {
                    string leftNodeIdx = NodeMessageDic[leftId].PlayerIdx;
                    if (NodePlayerDic.ContainsKey(leftNodeIdx))
                    {
                        leftPlayer = NodePlayerDic[leftNodeIdx];
                    }
                }
                if (NodeMessageDic.ContainsKey(rightId))
                {
                    string rightNodeIdx = NodeMessageDic[rightId].PlayerIdx;
                    if (NodePlayerDic.ContainsKey(rightNodeIdx))
                    {
                        rightPlayer = NodePlayerDic[rightNodeIdx];
                    }
                }
            }
            list.Add(leftPlayer);
            list.Add(rightPlayer);
            return list;
        }

        public NodePlayerInfo GetPlayerInfoByPlayerId(string playerId)
        {
            if (NodePlayerDic.ContainsKey(playerId))
            {
                return NodePlayerDic[playerId];
            }
            return null;
        }

        public EnumGloryRoadSchedule GetMatchSchedule(int matchNodeId)
        {
            if (TreeDic.ContainsKey(matchNodeId))
            {
                var node = TreeDic[matchNodeId];
                return (EnumGloryRoadSchedule)node.Layer;
            }
            return default;
        }
        #endregion

        #region 战斗记录
        List<GloryBattleRecord> tempRecords = new List<GloryBattleRecord>();
        public List<GloryBattleRecord> GetGloryBattleRecords(string playerId)
        {
            tempRecords.Clear();
            TreeCollection.InorderSearch((s) =>
            {
                if (!s.IsLeaf && NodeMessageDic.ContainsKey(s.Data))//该节点有值时，才表示子节点已战斗过
                {
                    if ((NodeMessageDic.ContainsKey(s.LeftTree.Data) && NodeMessageDic[s.LeftTree.Data].PlayerIdx == playerId)
                        || (NodeMessageDic.ContainsKey(s.RightTree.Data) && NodeMessageDic[s.RightTree.Data].PlayerIdx == playerId))
                    {
                        if (BattleRecords.ContainsKey(s.Data))
                        {
                            tempRecords.Add(BattleRecords[s.Data]);
                        }
                        else
                        {
                            Debug.LogError(s.Data + " not find record");
                        }
                    }
                }
            });
            return tempRecords.OrderByDescending((s) => s.MatchNode.Layer).ToList();
        }
        #endregion

        #region 功能解锁
        bool IFunctionUnLock.IsReqMessageAtLogin => true;
        EnumFunction IFunctionUnLock.Type => EnumFunction.EfGloryRoad;
        async ETTask IFunctionUnLock.OnUnLockFunction()
        {
            GameDoc.GloryRoadManager.ReqClaimGloryRoadInfo();
            GameDoc.GloryRoadManager.ReqClaimGloryRoadBattleTree();
        }
        #endregion
    }
}