using ETHotfix.Proto;
using ETModel;
using Excel;
using ExcelModelBase;
using GPCommon;
using HotfixExcel;
using LitJson;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static ETHotfix.GameManager.DailyMissionInfo;

namespace ETHotfix.GameManager
{
    public class PlotStoryrecord
    {
        public int CheckLineNodeId;
        public bool Showbeforeplot;
        public bool Showlaterplot;
    }

    public struct NodeItemStatus
    {
        public int Item1;
        public NodeInfoStaus Item2;
        public NodeInfoStaus Item3;

        public override bool Equals(object obj)
        {
            return GetHashCode() == obj.GetHashCode();
        }
        public override int GetHashCode()
        {
            return Item1.GetHashCode() ^ Item2.GetHashCode() ^ Item3.GetHashCode();
        }
    }

    public enum NodeInfoStaus
    {
        None,
        Pass,
        Lock,
        UnLock,
        Hide,
    }

    public class LogicNodeInfo
    {
        public MainLineNode LineNode;
        public MainLineCheckPoint CheckPoint;
        public NodeInfoStaus staus;
        public int Pos;
        private int SpecialType;
        public List<int> BeforedPlots
        {
            get
            {
                var config = GetAffect();
                return config != null ? config.beforeplot : LineNode.beforeplot;
            }
        }

        public bool isLoad
        {
            get
            {

                return staus == NodeInfoStaus.UnLock ||
                        staus == NodeInfoStaus.Pass ||
                      CheckPoint.id <= GameDocument.Instance.MainLineManager.MainLineProgress.CurCheckPoint ||
                        LineNode.nodetype == 2 || SpecialType == 1;
            }

        }

        public List<int> LaterPlots
        {
            get
            {
                var config = GetAffect();
                return config != null ? config.laterplot : LineNode.laterplot;
            }
        }
        public int FightMakeId
        {
            get
            {
                var config = GetAffect();
                return config != null ? config.fightmakeid : LineNode.fightmakeid;
            }
        }
        public LogicNodeInfo(MainLineNode node, MainLineCheckPoint checkPoint, int pos, bool isPass = false)
        {
            var config = GameDocument.Instance.MainLineManager.GetHotfixNodeSpecialConfigByNodeId(node.id);
            SpecialType = config != null ? config.nodetype : 0;
            LineNode = node;
            CheckPoint = checkPoint;
            Pos = pos;
            if (isPass == false)
            {
                if (GameDocument.Instance.MainLineManager.PassCheckNode.Contains(LineNode.id))
                {
                    staus = NodeInfoStaus.Pass;
                }
                else if (GameDocument.Instance.MainLineManager.MainLineProgress != null && GameDocument.Instance.MainLineManager.MainLineProgress.UnlockNodes.Contains(LineNode.id))
                {
                    staus = NodeInfoStaus.UnLock;
                }
                else if (node.nodetype == 2 || SpecialType == 1)//boss节点要显示 宝箱节点显示
                {
                    staus = NodeInfoStaus.Lock;
                }
                else if (CheckPoint.type == 5 && GameDocument.Instance.MainLineManager.MainLineProgress == null ||
                   CheckPoint.type == 5 && GameDocument.Instance.MainLineManager.MainLineProgress != null && GameDocument.Instance.MainLineManager.MainLineProgress.CurCheckPoint < CheckPoint.id)
                {
                    staus = NodeInfoStaus.Hide;
                }
                else
                {
                    staus = NodeInfoStaus.Hide;
                }
            }
            else
            {
                staus = NodeInfoStaus.Pass;
            }
        }

        private MainLineNode GetAffect()
        {
            var config = GameDocument.Instance.MainLineManager.GetPlotAffectConfigByNodeId(LineNode.id);
            if (config != null)
            {
                if (GameDocument.Instance.MainLineManager.PersonalPlot.Contains(config.plotid))
                {
                    return GameDocument.Instance.MainLineManager.GetConfigByNodePointId(config.newnodeid);
                }
            }
            return null;
        }

        public NodeItemStatus SetNodeStatus(MainLineProgress pro)
        {   // 1密码 2破阵 3歧路 4迷阵 5秘境
            if (NodeInfoStaus.Pass != staus && CheckPoint.type != 4 && GameDocument.Instance.MainLineManager.PassCheckNode.Contains(LineNode.id))
            {
                var befstaus = staus;
                staus = NodeInfoStaus.Pass;
                return new NodeItemStatus() { Item1 = LineNode.id, Item2 = befstaus, Item3 = NodeInfoStaus.Pass };
            }
            else if (NodeInfoStaus.UnLock != staus && CheckPoint.type != 4 && !GameDocument.Instance.MainLineManager.PassCheckNode.Contains(LineNode.id) && GameDocument.Instance.MainLineManager.MainLineProgress.UnlockNodes.Contains(LineNode.id))
            {
                var befstaus = staus;
                staus = NodeInfoStaus.UnLock;
                // return (LineNode.id, befstaus, NodeInfoStaus.UnLock);
                return new NodeItemStatus() { Item1 = LineNode.id, Item2 = befstaus, Item3 = NodeInfoStaus.UnLock };
            }
            else if (CheckPoint.type != 4 && CheckPoint.type != 5 && NodeInfoStaus.Lock != staus && !GameDocument.Instance.MainLineManager.PassCheckNode.Contains(LineNode.id) && !GameDocument.Instance.MainLineManager.MainLineProgress.UnlockNodes.Contains(LineNode.id) ||
                    CheckPoint.type == 5 && NodeInfoStaus.Hide == staus && GameDocument.Instance.MainLineManager.MainLineProgress != null && GameDocument.Instance.MainLineManager.MainLineProgress.CurCheckPoint >= CheckPoint.id)
            {
                if (CheckPoint.type == 3)//歧路支路的状态根据前置节点显示
                {
                    MainLineNode MistakeConfig = null;
                    foreach (var item in CheckPoint.nodelist)
                    {
                        MistakeConfig = GameDocument.Instance.MainLineManager.GetConfigByNodePointId(item);
                        if (MistakeConfig != null && MistakeConfig.afternodeid.Count > 1)
                        {
                            break;
                        }
                    }
                    if (MistakeConfig != null && !MistakeConfig.afternodeid.Contains(LineNode.id))
                    {
                        bool FristPass = MistakeFrist(CheckPoint.nodelist, MistakeConfig.afternodeid, LineNode);
                        if (FristPass)
                        {
                            var befstausTemp = staus;
                            staus = NodeInfoStaus.Lock;
                            //return (LineNode.id, befstausTemp, NodeInfoStaus.Lock);
                            return new NodeItemStatus() { Item1 = LineNode.id, Item2 = befstausTemp, Item3 = NodeInfoStaus.Lock };
                        }
                    }
                }
                else if (CheckPoint.type == 5 || LineNode.nodetype == 2)
                {
                    var tbefstaus = staus;
                    staus = NodeInfoStaus.Lock;
                    // return (LineNode.id, tbefstaus, NodeInfoStaus.Lock);
                    return new NodeItemStatus() { Item1 = LineNode.id, Item2 = tbefstaus, Item3 = NodeInfoStaus.Lock };
                }
                var befstaus = staus;
                staus = NodeInfoStaus.Hide;
                //return (LineNode.id, befstaus, NodeInfoStaus.Hide);
                return new NodeItemStatus() { Item1 = LineNode.id, Item2 = befstaus, Item3 = NodeInfoStaus.Hide };
            }
            else if (CheckPoint.type == 4 && GameDocument.Instance.MainLineManager.MainLineProgress.UnlockNodes.Contains(LineNode.id))
            {
                var befstaus = staus;
                staus = NodeInfoStaus.UnLock;
                //return (LineNode.id, befstaus, NodeInfoStaus.UnLock);
                return new NodeItemStatus() { Item1 = LineNode.id, Item2 = befstaus, Item3 = NodeInfoStaus.UnLock };
            }
            else if (CheckPoint.type == 4 && !GameDocument.Instance.MainLineManager.UnLockOvers.Contains(LineNode.id) &&
                !GameDocument.Instance.MainLineManager.PassCheckNode.Contains(LineNode.id) &&
                GameDocument.Instance.MainLineManager.MainLineProgress.CurCheckPoint == CheckPoint.id)
            {
                var befstaus = staus;
                staus = NodeInfoStaus.Lock;
                //return (LineNode.id, befstaus, NodeInfoStaus.Lock);
                return new NodeItemStatus() { Item1 = LineNode.id, Item2 = befstaus, Item3 = NodeInfoStaus.Lock };
            }
            else if (CheckPoint.type == 4 && GameDocument.Instance.MainLineManager.PassCheckNode.Contains(LineNode.id))
            {
                var befstaus = staus;
                staus = NodeInfoStaus.Pass;
                //return (LineNode.id, befstaus, NodeInfoStaus.Pass);
                return new NodeItemStatus() { Item1 = LineNode.id, Item2 = befstaus, Item3 = NodeInfoStaus.Pass };
            }
            else if (CheckPoint.type == 4 && GameDocument.Instance.MainLineManager.UnLockOvers.Contains(LineNode.id))
            {
                var befstaus = staus;
                staus = NodeInfoStaus.None;
                //return (LineNode.id, befstaus, NodeInfoStaus.None);
                return new NodeItemStatus() { Item1 = LineNode.id, Item2 = befstaus, Item3 = NodeInfoStaus.None };
            }
            else
            {
                // return (LineNode.id, staus, staus);
                return new NodeItemStatus() { Item1 = LineNode.id, Item2 = staus, Item3 = staus };
            }

        }

        private bool MistakeFrist(List<int> nodelist, List<int> frists, MainLineNode node)
        {
            if (node != null)
            {
                foreach (var item in node.prevnodeid)
                {

                    if (nodelist.Contains(item) && !frists.Contains(item))
                    {
                        var tempnode = GameDocument.Instance.MainLineManager.GetConfigByNodePointId(item);
                        return MistakeFrist(nodelist, frists, tempnode);
                    }
                    else
                    {

                        return (frists.Contains(item) && GameDocument.Instance.MainLineManager.PassCheckNode.Contains(item));
                    }
                }
            }
            return false;

        }

    }

    public class MainLineDescRewardInfo
    {
        public MainLineCheckPointDesc DescConfig;
        public bool Receive;
        public string NeedStr;
        public MainLineDescRewardInfo(MainLineCheckPointDesc config, bool isGet)
        {
            DescConfig = config;
            Receive = isGet;
            NeedStr = string.Empty;
            if (isGet == false)
            {
                var nodeConfig = GameDocument.Instance.MainLineManager.GetConfigByNodePointId(config.nodelist[config.nodelist.Count - 1]);
                if (nodeConfig != null)
                {
                    NeedStr = string.Format(GameDocument.Instance.StrLib[69], GameDocument.Instance.MainLineManager.GetNodeName(nodeConfig.id));
                }
            }
        }
    }
    public class MainLineManager : GameDocManagerBase
    {

        public delegate void OnMainLineUpdateHandle();
        public event OnMainLineUpdateHandle OnMainLineUpdate;

        public delegate void OnMainLinePassUpdateHandle();
        public event OnMainLinePassUpdateHandle OnMainLinePassUpdate;

        public delegate void OnHookrewardUpdateHandle();
        public event OnHookrewardUpdateHandle OnHookrewardUpdate;

        public delegate void OnSettleOnHookRewardHandle();
        public event OnSettleOnHookRewardHandle OnSettleOnHookRewardUpdate;

        public delegate void OnClaimRecentPasseHandle();
        public event OnClaimRecentPasseHandle OnClaimRecentPasseUpdate;

        public delegate void OnClaimMainlineRankHandle();
        public event OnClaimMainlineRankHandle OnClaimMainlineRankUpdate;

        public delegate void OnClaimMainlineDescRewardHandle();
        public event OnClaimMainlineDescRewardHandle OnClaimMainlineDescRewardUpdate;


        public delegate void OnMainlineQuickHookTimesUpdateHandle(int times);
        public event OnMainlineQuickHookTimesUpdateHandle OnMainlineQuickHookTimesUpdateHandleUpdate;

        public Action QuickHookTimeEnd;

        public Action AdditionRewardsAction;

        public Action KeyNodeMissonUpdate;

        public Action<int, int> OnChangeKeyNodeByToggle;//点击子任务节点切换任务
        public Action<int> OnChangeKeyNodeByArrow;//点击左右按钮来切换任务

        public System.Action<bool> NewDescRewardAction;
        //章节对应的已通过的关卡
        public Dictionary<int, List<MainLineCheckPoint>> ChapterPassCheckPoint;

        //已通过的节点
        public List<int> PassCheckNode;
        //配置表里面章节对应的所有关卡
        public Dictionary<int, List<MainLineCheckPoint>> ChapterPassCheckPointConfig;

        public Dictionary<int, List<MainLineCheckPointDesc>> ChapterCheckPointDescConfig;

        /// <summary> 关键节点按章节对应</summary>
        public Dictionary<int, List<KeyNodeConfig>> ChapterKeyNodeConfigDic = new Dictionary<int, List<KeyNodeConfig>>();
        //逻辑上的章节对应的关卡对应的节点
        public Dictionary<int, List<LogicNodeInfo>> LogicNodesInfos { get => LogicNodesInfo; set => LogicNodesInfo = value; }
        private Dictionary<int, List<LogicNodeInfo>> LogicNodesInfo;
        //配置表
        public MultiKeyDictionary<Plot> PlotConfig => GameDoc.ExcelLoader.GetExcelData<Plot>();
        public MultiKeyDictionary<PlotAffect> PlotAffectConfig => GameDoc.ExcelLoader.GetExcelData<PlotAffect>();

        private MultiKeyDictionary<MainLineCheckPoint> CheckPointConfig;
        private MultiKeyDictionary<MainLineNode> NodePointConfig => GameDoc.ExcelLoader.GetExcelData<MainLineNode>();

        private MultiKeyDictionary<Hotfix_MainLineNode> HotfixNodePointConfig => GameDoc.HotfixExcelLoader.GetExcelData<Hotfix_MainLineNode>();

        private MultiKeyDictionary<Hotfix_MainLineCheckPoint> HotfixCheckPointConfig => GameDoc.HotfixExcelLoader.GetExcelData<Hotfix_MainLineCheckPoint>();

        private MultiKeyDictionary<Hotfix_MainLineNodeSpecial> HotfixMainLineNodeSpecial => GameDoc.HotfixExcelLoader.GetExcelData<Hotfix_MainLineNodeSpecial>();

        private MultiKeyDictionary<MainLineMission> MainLineMissiontConfig => GameDoc.ExcelLoader.GetExcelData<MainLineMission>();
        private MultiKeyDictionary<MainLineQuickOnHook> MainLineQuickHookConfig => GameDoc.ExcelLoader.GetExcelData<MainLineQuickOnHook>();
        //private MultiKeyDictionary<MainLineCheckPointDesc> CheckPointDescConfig;

        private MultiKeyDictionary<KeyNodeConfig> keyNodeConfigs => GameDoc.ExcelLoader.GetExcelData<KeyNodeConfig>();
        private MultiKeyDictionary<MainLineNodeShowReward> MainLineNodeShowReward => GameDoc.ExcelLoader.GetExcelData<MainLineNodeShowReward>();

        public MultiKeyDictionary<Hotfix_PlotReplaceStr> PlotReplaceStr => GameDocument.Instance.HotfixExcelLoader.GetExcelData<HotfixExcel.Hotfix_PlotReplaceStr>();

        //服务器数据
        public MainLineProgress MainLineProgress { get => mainLineProgress; }
        private MainLineProgress mainLineProgress;

        private List<MainLineProgress> mainLineProgresses;

        public MainLineProgress NewMainLineProgress;
        public List<MainLineProgress> MainLineProgressesList { get => mainLineProgresses; }
        //当前挂机关卡
        public int MainLineHookCheckNode { get => mainLineHookCheckNode; }
        private int mainLineHookCheckNode;

        public int PreviousHookCheckNode { get => previousHookCheckNode; }
        private int previousHookCheckNode;
        //当前挂机奖励
        public List<Reward> Hookrewards { get => hookrewards; }
        private List<Reward> hookrewards;

        //最近通关
        public List<RecentPassed> RecentPasseds { get => recentPasseds; }
        private List<RecentPassed> recentPasseds;

        public List<int> PersonalPlot => personalPlot;
        public List<int> personalPlot;
        public int ShowChapterId;
        /// <summary>
        /// 传送的目标
        /// </summary>
        public int TransferTarget;
        //当前关卡的章节Id
        public int CurChapterId;

        public int PuzzleNodeId;
        public int OldChapterId { get; private set; }

        public int ReallyOldChapterId { get; private set; }
        public int ChapterName
        {
            get
            {
                var config = GetConfigByMainLineMissionId(CurChapterId);
                return config != null ? config.title : 0;
            }
        }

        public int LastOperationt
        {
            get
            {
                if (mainLineProgress != null)
                {
                    return mainLineProgress.LastOperationtNode;
                }
                return 0;
            }
        }
        //当前章节是否通关
        public bool CurChapterisPass
        {
            get
            {
                if (mainLineProgress.AlreadyPassed >= mainLineProgress.CurCheckPoint)
                {
                    var config = GetConfigByCheckPointId(mainLineProgress.CurCheckPoint);
                    return config != null && config.isthelastpoint;
                }
                return false;
            }
        }

        public List<MainLineRankingInfo> mainLineRankingInfos;

        public List<PlotStoryrecord> PlotStoryrecords { get => plotStoryrecords; }

        private List<PlotStoryrecord> plotStoryrecords;

        /// <summary> 通关奖励展示 </summary>
        public List<Reward> PassCheckReward;

        public List<PswMap> pswMaps;

        /// <summary> 剧情奖励展示 </summary>
        public List<Reward> PlotReward;
        /// <summary>
        /// 已领取的剧情奖励
        /// </summary>
        public List<int> CheckPointDescRewardList;
        public DateTime StartOnHookTime
        {
            get => startOnHookTime; private set
            {
                startOnHookTime = value;
                if (startOnHookTime != CommonTools.BaseTime &&
                     MainLineHookCheckNode != 0)
                {
                    var timeSpace = CommonTools.ServerTime - startOnHookTime;
                    var Maxhour = GameDocument.Instance.PlayerManager.VipAddition.onhooktime;
                    timer.TryKill();
                    if (timeSpace.TotalHours < Maxhour)
                    {
                        GameDocument.Instance.RedNoticeManager.SetNodeStateFalse(RedTreeNodeName.MAINLINEQUICKHOOK_LEAF);
                        var totalSpan = new System.TimeSpan(Maxhour, 0, 0);
                        timer = GPCommon.Timer.DelayAction((float)totalSpan.TotalSeconds, UpdateTime);
                    }
                    else
                    {
                        QuickHookTimeEnd?.Invoke();
                    }
                }
            }
        }
        public int TodayOnHookTimeQuick { get; private set; }
        public int FreeQuickTimes { get; private set; }
        public int TodayFreeMaxOnHookTimeQuick
        {
            get
            {
                if (todayFreeMaxOnHookTimeQuick == 0)
                {
                    todayFreeMaxOnHookTimeQuick = GetMaxFreeQuickHookByCount();
                }
                return todayFreeMaxOnHookTimeQuick;
            }
        }
        private int todayFreeMaxOnHookTimeQuick { get; set; }

        /// <summary>
        /// 迷阵型已经解锁过的节点
        /// </summary>
        public List<int> UnLockOvers;
        public int MyRank;
        public int MyPassNode;
        public List<NodeItemStatus> AllEvents;

        /// <summary>
        /// 新解锁的章节
        /// </summary>
        public List<int> NewUnLockChapterId;
        /// <summary>
        /// 新通过的节点
        /// </summary>
        public List<int> NewPassNode;
        /// <summary>
        /// 关键节点Id
        /// </summary>
        public int CurKeyNodeId { get; private set; }
        /// <summary>
        /// 关键节点是否领取
        /// </summary>
        public bool CurKeyNodeClaim { get; private set; }
        /// <summary>
        /// 已领取奖励的节点
        /// </summary>
        public List<int> ReceivedAdditionRewardsNodeId = new List<int>();
        public Dictionary<int, RewardView> ShowRewards = new Dictionary<int, RewardView>();
        private bool isPass;
        private DateTime startOnHookTime;
        private GPCommon.Timer timer;

        public MainLineLoadEventConfig CurEventConfig;
        public bool IsPass { get => isPass; }
        public Dictionary<int, Dictionary<int, List<PlotInfoMssion>>> MainLineMissionDic { get => mainLineMissionDic; set => mainLineMissionDic = value; }

        private bool initialization;

        public Queue<ShowUIData> ShowUIQueue = new Queue<ShowUIData>();


        protected override void OnInit()
        {
            initialization = false;
            NewUnLockChapterId = new List<int>();
            AllEvents = new List<NodeItemStatus>();
            mainLineRankingInfos = new List<MainLineRankingInfo>();
            PassCheckReward = new List<Reward>();
            pswMaps = new List<PswMap>();
            hookrewards = new List<Reward>();
            recentPasseds = new List<RecentPassed>();
            ChapterPassCheckPoint = new Dictionary<int, List<MainLineCheckPoint>>();
            //ChapterCheckPointDescConfig = new Dictionary<int, List<MainLineCheckPointDesc>>();
            LogicNodesInfo = new Dictionary<int, List<LogicNodeInfo>>();
            PassCheckNode = new List<int>();
            UnLockOvers = new List<int>();
            PassCheckNode.Add(0);
            NewPassNode = new List<int>();
            mainLineProgresses = new List<MainLineProgress>();
            CheckPointConfig = GameDoc.ExcelLoader.GetExcelData<MainLineCheckPoint>();
            //MainLineMissiontConfig = GameDoc.ExcelLoader.GetExcelData<MainLineMission>();
            ChapterPassCheckPointConfig = new Dictionary<int, List<MainLineCheckPoint>>();
            //MainLineQuickHookConfig = GameDoc.ExcelLoader.GetExcelData<MainLineQuickOnHook>();
            //CheckPointDescConfig = GameDoc.ExcelLoader.GetExcelData<MainLineCheckPointDesc>();
            //读取配置里面所有的关卡
            foreach (MainLineCheckPoint item in CheckPointConfig)
            {
                if (!ChapterPassCheckPointConfig.ContainsKey(item.mainlinemissionid))
                {
                    ChapterPassCheckPointConfig[item.mainlinemissionid] = new List<MainLineCheckPoint>();
                }
                ChapterPassCheckPointConfig[item.mainlinemissionid].Add(item);
            }
            //最早的剧情任务
            //foreach (MainLineCheckPointDesc item in CheckPointDescConfig)
            //{
            //    if (!ChapterCheckPointDescConfig.ContainsKey(item.mainlinemissionid))
            //    {
            //        ChapterCheckPointDescConfig[item.mainlinemissionid] = new List<MainLineCheckPointDesc>();
            //    }
            //    ChapterCheckPointDescConfig[item.mainlinemissionid].Add(item);
            //}

            foreach (KeyNodeConfig item in keyNodeConfigs)
            {
                if (!ChapterKeyNodeConfigDic.ContainsKey(item.mainlinemissionid))
                {
                    ChapterKeyNodeConfigDic[item.mainlinemissionid] = new List<KeyNodeConfig>();
                }
                ChapterKeyNodeConfigDic[item.mainlinemissionid].Add(item);
            }

            MainlineEventDispatcher.EventListenerControl();
            CurEventConfig = new MainLineLoadEventConfig();
        }
        public void RestOnHookTimeQuick()
        {
            TodayOnHookTimeQuick = 0;
        }
        public override void Reset()
        {
            initialization = false;
            mainLineRankingInfos.Clear();
            recentPasseds.Clear();
            ChapterPassCheckPoint.Clear();
            PassCheckNode.Clear();
            AllEvents.Clear();
            isPass = false;
            PassCheckReward.Clear();
            timer.TryKill();
            startOnHookTime = DateTime.MaxValue;
            NewPassNode.Clear();
            NewUnLockChapterId.Clear();
            MyRank = -1;
            MyPassNode = 0;
            hookrewards.Clear();
            TodayOnHookTimeQuick = 0;
            FreeQuickTimes = 0;
            OldChapterId = 0;
            ReallyOldChapterId = 0;
            LogicNodesInfo.Clear();
            mainLineProgress = null;
            mainLineProgresses.Clear();
            NewMainLineProgress = null;
            mainLineHookCheckNode = 0;
            ShowChapterId = 0;
            TransferTarget = 0;
            CurChapterId = 0;
            PuzzleNodeId = 0;
            pswMaps.Clear();
            ReceivedAdditionRewardsNodeId.Clear();
            if (plotStoryrecords != null)
            {
                plotStoryrecords.Clear();
            }
            mainLineMissionDic.Clear();
            ShowRewards.Clear();
            ShowUIQueue.Clear();
        }

        public bool TriggerNodeBeforePlot(int nodeId)
        {
            var record = plotStoryrecords.FirstOrDefault<PlotStoryrecord>(s => s.CheckLineNodeId == nodeId);
            return record != null && record.Showbeforeplot == true;
        }

        public bool TriggerNodeLaterPlot(int nodeId)
        {
            var record = plotStoryrecords.FirstOrDefault<PlotStoryrecord>(s => s.CheckLineNodeId == nodeId);
            return record != null && record.Showlaterplot == true;
        }
        public void SetTriggerNodeBeforePlot(int nodeId)
        {
            var record = plotStoryrecords.FirstOrDefault<PlotStoryrecord>(s => s.CheckLineNodeId == nodeId);
            if (record == null)
            {
                record = new PlotStoryrecord();
                record.CheckLineNodeId = nodeId;
                plotStoryrecords.Add(record);
            }
            record.Showbeforeplot = true;
            PlayerPrefsUtils.SetStoryrecord(JsonMapper.ToJson(plotStoryrecords));
        }
        public void OpenEnterableStage()
        {
            var view = GameDoc.UIManager.GetUIViewModel<MainLineView>();
            if (view != null && view.Map != null)
            {
                view.Map.AutoOpenReadyFight();
            }
        }
        public void SetTriggerNodeLaterPlot(int nodeId)
        {
            var record = plotStoryrecords.FirstOrDefault<PlotStoryrecord>(s => s.CheckLineNodeId == nodeId);
            if (record == null)
            {
                record = new PlotStoryrecord();
                record.CheckLineNodeId = nodeId;
                plotStoryrecords.Add(record);
            }
            record.Showlaterplot = true;
            PlayerPrefsUtils.SetStoryrecord(JsonMapper.ToJson(plotStoryrecords));
        }

        public async ETTask ClaimMainLine()
        {
            var response = await MessageSendHelper.CsClaimmainline(new CS_ClaimMainLine());
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                initialization = true;
                ShowRewards.Clear();
                plotStoryrecords = JsonMapper.ToObject<List<PlotStoryrecord>>(PlayerPrefsUtils.GetStoryrecord());
                if (plotStoryrecords == null)
                {
                    plotStoryrecords = new List<PlotStoryrecord>();
                }
                ReceivedAdditionRewardsNodeId = response.ClaimedAdditionRewardsNodeId.ToList();
                foreach (MainLineNodeShowReward item in MainLineNodeShowReward)
                {
                    if (item.onshowreward.Count == 3 && !ReceivedAdditionRewardsNodeId.Contains(item.id))
                    {
                        ShowRewards.Add(item.id, new RewardView(item.onshowreward));
                    }
                }
                //foreach (var item in ReceivedAdditionRewardsNodeId)
                //{
                //    if (ShowRewards.ContainsKey(item))
                //    {
                //        ShowRewards.Remove(item);
                //    }
                //}
                pswMaps = response.MainLinePro.PswRecord.ToList();
                CheckPointDescRewardList = response.AlreadyGetRewardIndex.ToList();
                mainLineHookCheckNode = response.CurOnHookNode;
                TodayOnHookTimeQuick = response.TodayQuickTimes;
                FreeQuickTimes = response.FreeQuickTimes;
                StartOnHookTime = DateTime.MaxValue;
                if (response.StartOnHookTime > 0)
                {
                    StartOnHookTime = CommonTools.TimestampToDateTime(response.StartOnHookTime);
                }
                var CheckPointConfig = GetConfigByCheckPointId(response.MainLinePro.CurCheckPoint);
                if (CheckPointConfig != null)
                {
                    CurChapterId = CheckPointConfig.mainlinemissionid;
                }
                else
                {
                    for (int i = response.MainLinePro.CurCheckPoint - 1; i > 0; i--)
                    {
                        var config = GetConfigByCheckPointId(i);
                        if (config != null)
                        {
                            CurChapterId = config.mainlinemissionid;
                            break;
                        }
                    }
                }


                //根据当前关卡获取当前章节
                //判断当前章节是否存在逻辑节点 不存在逻辑节点就创建逻辑节点
                foreach (var ChapterId in ChapterPassCheckPointConfig.Keys)
                {
                    var pos = 0;
                    if (ChapterId <= CurChapterId)
                    {
                        if (!LogicNodesInfo.ContainsKey(ChapterId))
                        {
                            var CurConfigCheckPoint = GameDocument.Instance.MainLineManager.ChapterPassCheckPointConfig[ChapterId];
                            var LogicNode = new List<LogicNodeInfo>();
                            foreach (var CheckPoint in CurConfigCheckPoint)
                            {
                                foreach (var item in CheckPoint.nodelist)
                                {
                                    var NodeConfig = GameDocument.Instance.MainLineManager.GetConfigByNodePointId(item);
                                    if (NodeConfig != null)
                                    {
                                        LogicNode.Add(new LogicNodeInfo(NodeConfig, CheckPoint, pos++, ChapterId < CurChapterId));
                                    }
                                }
                            }
                            LogicNodesInfo[ChapterId] = LogicNode;
                            CurEventConfig.Init(ChapterId);
                        }
                    }
                }
                KeyNodeMisson();
                if (NewMainLineProgress != null)
                {
                    GameDocument.Instance.MainLineManager.AllEvents = differenceMainline(response.MainLinePro);
                }
                else
                {
                    OldChapterId = CurChapterId;
                    differenceMainline(response.MainLinePro);
                }
                NewMainLineProgress = response.MainLinePro;
                //mainLineProgresses.Add(response.MainLinePro);

                //OnMainLineUpdate?.Invoke();
                OnMainlineQuickHookTimesUpdateHandleUpdate?.Invoke(TodayOnHookTimeQuick);
                ClaimKeynodemissioninfo();
                GameDoc.MainLineEpisodeManager.SetInit(response.Episodes);
                personalPlot = response.PersonalPlot.ToList();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }

        public async void CsClaimmainlineAdditionRewards(int iNodeId)
        {
            var response = await MessageSendHelper.CsClaimmainlineadditionrewards(new CS_ClaimMainLineAdditionRewards() { NodeId = iNodeId }, SessionType.GameServer, true);
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                if (!ReceivedAdditionRewardsNodeId.Contains(iNodeId))
                {
                    ReceivedAdditionRewardsNodeId.Add(iNodeId);
                    ShowRewards.Remove(iNodeId);
                }
                AdditionRewardsAction?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }

        [MessageHandler(MessageId.SC_RefreashMainLine)]
        private void scRefreashMainLine(SC_RefreashMainLine response)
        {
            if (initialization)
            {
                if (response.MainLinePro != null && mainLineProgress != null &&
                   response.MainLinePro.CurCheckPoint == mainLineProgress.CurCheckPoint)
                {
                    bool isEqual = true;
                    for (int i = 0; i < response.MainLinePro.UnlockNodes.count; i++)
                    {
                        if (response.MainLinePro.UnlockNodes[i] != mainLineProgress.UnlockNodes[i])
                        {
                            isEqual = false;
                            break;
                        }
                    }
                    if (isEqual)
                    {
                        return;
                    }

                }
                if (response.MainLinePro != null)
                {
                    if (response.CurOnHookNode != 0)
                    {
                        previousHookCheckNode = mainLineHookCheckNode;
                        mainLineHookCheckNode = response.CurOnHookNode;
                        if (StartOnHookTime == DateTime.MaxValue)
                        {
                            StartOnHookTime = CommonTools.ServerTime;
                        }
                    }

                    if (mainLineProgress != null)
                    {
                        var isClear = response.MainLinePro.AlreadyPassed < mainLineProgress.AlreadyPassed;
                        if (isClear)
                        {
                            for (int i = response.MainLinePro.AlreadyPassed + 1; i <= mainLineProgress.AlreadyPassed; i++)
                            {
                                var CheckPoint = GetConfigByCheckPointId(i);
                                if (CheckPoint != null)
                                {
                                    foreach (var item in CheckPoint.nodelist)
                                    {
                                        if (PassCheckNode.Contains(item))
                                        {
                                            PassCheckNode.Remove(item);
                                        }
                                    }
                                }
                            }
                        }
                    }
                    TransferTarget = 0;
                    NewMainLineProgress = response.MainLinePro;
                    pswMaps = response.MainLinePro.PswRecord.ToList();
                    if (mainLineProgress != null)
                    {
                        mainLineProgress.AlreadyPassed = response.MainLinePro.AlreadyPassed;
                        mainLineProgress.CurCheckPoint = response.MainLinePro.CurCheckPoint;
                    }

                    var CheckPointConfig = GetConfigByCheckPointId(response.MainLinePro.CurCheckPoint);
                    if (CheckPointConfig != null)
                    {
                        ShowChapterId = CurChapterId = CheckPointConfig.mainlinemissionid;
                    }
                    else
                    {
                        for (int i = response.MainLinePro.CurCheckPoint - 1; i > 0; i--)
                        {
                            var config = GetConfigByCheckPointId(i);
                            if (config != null)
                            {
                                ShowChapterId = CurChapterId = config.mainlinemissionid;
                                break;
                            }
                        }
                    }

                    if (OldChapterId != CurChapterId)
                    {
                        ReallyOldChapterId = OldChapterId;
                        if (!NewUnLockChapterId.Contains(CurChapterId))
                            NewUnLockChapterId.Add(CurChapterId);
                    }
                    //根据当前关卡获取当前章节
                    //判断当前章节是否存在逻辑节点 不存在逻辑节点就创建逻辑节点

                    foreach (var ChapterId in ChapterPassCheckPointConfig.Keys)
                    {
                        var pos = 0;
                        if (ChapterId <= CurChapterId)
                        {
                            if (!LogicNodesInfo.ContainsKey(ChapterId))
                            {
                                var CurConfigCheckPoint = GameDocument.Instance.MainLineManager.ChapterPassCheckPointConfig[ChapterId];
                                var LogicNode = new List<LogicNodeInfo>();
                                foreach (var CheckPoint in CurConfigCheckPoint)
                                {
                                    foreach (var item in CheckPoint.nodelist)
                                    {
                                        var NodeConfig = GameDocument.Instance.MainLineManager.GetConfigByNodePointId(item);
                                        if (NodeConfig != null)
                                        {
                                            LogicNode.Add(new LogicNodeInfo(NodeConfig, CheckPoint, pos++, ChapterId < CurChapterId));
                                        }
                                    }
                                }
                                LogicNodesInfo[ChapterId] = LogicNode;
                                CurEventConfig.Init(ChapterId);
                            }
                        }

                    }

                    KeyNodeMisson();
                    //ReallyOldChapterId = OldChapterId;
                    //if (!NewUnLockChapterId.Contains(CurChapterId))
                    //{
                    //    NewUnLockChapterId.Add(CurChapterId);
                    //}

                    mainLineProgresses.Add(response.MainLinePro);
                    //differenceMainline(response.MainLinePro);
                    //var isClear = response.MainLinePro.AlreadyPassed < mainLineProgress.AlreadyPassed;
                    //if (isClear)
                    //{
                    //    foreach (var item in mainLineProgress.UnlockNodes)
                    //    {
                    //        SetUnLockAnimOver(item, false);
                    //        SetLineAnimOver(item, false);
                    //    }
                    //    foreach (var item in response.MainLinePro.UnlockNodes)
                    //    {
                    //        SetUnLockAnimOver(item, false);
                    //    }
                    //}
                    //pswMaps = response.MainLinePro.PswRecord.ToList();
                    //mainLineProgress = response.MainLinePro;
                    //var CheckPointConfig = GetConfigByCheckPointId(mainLineProgress.CurCheckPoint);
                    //CurChapterId = CheckPointConfig != null ? CheckPointConfig.mainlinemissionid : 0;
                    //PassCheckNodeByCheckPoint(isClear);
                    //var pointConfig2 = GetConfigByCheckPointId(mainLineProgress.AlreadyPassed);
                    //if (CheckPointConfig != null && CheckPointConfig.type == 1 ||
                    //    pointConfig2 != null && pointConfig2.type == 1)
                    //{
                    //    OnMainLinePassUpdate?.Invoke();
                    //}
                    //else
                    //{
                    //    OnMainLineUpdate?.Invoke();
                    //}
                }
            }


        }

        private void KeyNodeMisson()
        {
            foreach (var ChapterId in ChapterKeyNodeConfigDic.Keys)
            {
                if (ChapterId <= CurChapterId)
                {
                    if (!mainLineMissionDic.ContainsKey(ChapterId))
                    {
                        mainLineMissionDic[ChapterId] = new Dictionary<int, List<PlotInfoMssion>>();
                    }
                    foreach (var item in ChapterKeyNodeConfigDic[ChapterId])
                    {
                        if (!mainLineMissionDic[ChapterId].ContainsKey(item.id))
                        {
                            List<PlotInfoMssion> dailyMissions = new List<PlotInfoMssion>();
                            foreach (var missionId in item.missionids)
                            {
                                var mission = GameDocument.Instance.ExcelLoader.GetExcelData<Mission>()["id"][missionId];
                                if (mission != null)
                                {
                                    PlotInfoMssion plotInfoMssion = null;
                                    if (ChapterId < CurChapterId)
                                    {
                                        plotInfoMssion = new PlotInfoMssion(mission, MissionStatusEnum.MseFinished, mission.targetcount);
                                    }
                                    else
                                    {
                                        plotInfoMssion = new PlotInfoMssion(mission, MissionStatusEnum.MseUnFinished, 0);
                                    }
                                    dailyMissions.Add(plotInfoMssion);
                                }
                            }
                            mainLineMissionDic[ChapterId].Add(item.id, dailyMissions);
                        }
                    }
                }
            }
        }

        public List<PlotInfoMssion> GetKeyNodeMissionInfoByKeyNodeId(int keynodeId)
        {
            foreach (var item in mainLineMissionDic)
            {
                if (item.Value.ContainsKey(keynodeId))
                {
                    return item.Value[keynodeId];
                }
            }
            return new List<PlotInfoMssion>();
        }

        /// <summary>
        /// 更新在线挂机次数
        /// </summary>
        /// <param name="response"></param>
        [MessageHandler(MessageId.SC_RefreshMainLineInfo)]
        private void scRefreshMainLineInfo(SC_RefreshMainLineInfo response)
        {
            TodayOnHookTimeQuick = response.TodayQuickTimes;
            FreeQuickTimes = response.FreeQuickTimes;
            OnMainlineQuickHookTimesUpdateHandleUpdate?.Invoke(TodayOnHookTimeQuick);
        }

        //比较上一次消息跟这样一次消息的数据差异
        public List<NodeItemStatus> differenceMainline(MainLineProgress responseProgress)
        {
            List<NodeItemStatus> allEvent = new List<NodeItemStatus>();
            if (AllEvents.Count > 0)
            {
                allEvent.AddRange(AllEvents);
            }
            var PassCount = PassCheckNode.Count;
            mainLineProgress = responseProgress;
            PassCheckNodeByCheckPoint();
            PassUnLockOversCheckPoint();
            isPass = PassCheckNode.Count > PassCount;
            var CheckPoint = GetConfigByCheckPointId(responseProgress.CurCheckPoint);
            if (DebugConsole.NeedToLog)
            {
                Debug.Log($"0======>{OldChapterId},{CurChapterId}");
            }
            if (OldChapterId != CurChapterId)
            {
                //ReallyOldChapterId = OldChapterId;
                //if (!NewUnLockChapterId.Contains(CurChapterId))
                //    NewUnLockChapterId.Add(CurChapterId);
                //if (LogicNodesInfo.ContainsKey(CurChapterId))
                //{
                if (LogicNodesInfo.ContainsKey(OldChapterId))
                {
                    foreach (var item in LogicNodesInfo[OldChapterId])
                    {
                        var result = item.SetNodeStatus(responseProgress);
                        ////如果状态不相同 迷阵型 歧路状态相同也要触发事件  
                        if (result.Item2 != result.Item3 ||
                            mainLineProgress.CurCheckPoint == item.CheckPoint.id && item.CheckPoint.type == 3 ||
                            item.CheckPoint.id == responseProgress.CurCheckPoint && item.CheckPoint.type == 4 ||
                            CheckPoint != null && CheckPoint.type == 4 && mainLineProgress.CurNode == item.LineNode.id)
                        {
                            allEvent.Add(result);
                            if (DebugConsole.NeedToLog)
                            {
                                Debug.Log($"1======>{result.Item1},{result.Item2},{result.Item3}");
                            }
                        }
                    }
                    OldChapterId = CurChapterId;
                }
                // }
            }
            if (LogicNodesInfo.ContainsKey(CurChapterId))
            {
                foreach (var item in LogicNodesInfo[CurChapterId])
                {
                    var result = item.SetNodeStatus(responseProgress);
                    //如果状态不相同 迷阵型 歧路状态相同也要触发事件  
                    if (result.Item2 != result.Item3 ||
                        mainLineProgress.CurCheckPoint == item.CheckPoint.id && item.CheckPoint.type == 3 ||
                        item.CheckPoint.id == mainLineProgress.CurCheckPoint && item.CheckPoint.type == 4 ||
                        CheckPoint != null && CheckPoint.type == 4 && mainLineProgress.CurNode == item.LineNode.id)
                    {
                        allEvent.Add(result);
                        if (DebugConsole.NeedToLog)
                        {
                            Debug.Log($"2======>{result.Item1},{result.Item2},{result.Item3}");
                        }
                    }
                }
            }
            //var descReward = GetCurChapterDescReward();
            OnMainLinePassUpdate?.Invoke();
            AdditionRewardsAction?.Invoke();
            return allEvent;
        }

        //传送类型关卡移动验证
        public async void PuzzleCheckPoint(MainLineNode node, Action<SC_PuzzleCheckPoint> action)
        {
            var response = await MessageSendHelper.CsPuzzlecheckpoint(new CS_PuzzleCheckPoint() { NodeId = node.id });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                PuzzleNodeId = node.id;
                TransferTarget = response.TransferTarget;
                if (mainLineProgress != null)
                {
                    var isClear = response.MainLinePro.AlreadyPassed < mainLineProgress.AlreadyPassed;
                    if (isClear)
                    {
                        for (int i = response.MainLinePro.AlreadyPassed + 1; i <= mainLineProgress.AlreadyPassed; i++)
                        {
                            var CheckPoint = GetConfigByCheckPointId(i);
                            if (CheckPoint != null)
                            {
                                foreach (var item in CheckPoint.nodelist)
                                {
                                    if (PassCheckNode.Contains(item))
                                    {
                                        PassCheckNode.Remove(item);
                                    }
                                }
                            }
                        }
                    }
                }
                NewMainLineProgress = response.MainLinePro;
                pswMaps = response.MainLinePro.PswRecord.ToList();
                mainLineProgress.AlreadyPassed = response.MainLinePro.AlreadyPassed;
                mainLineProgress.CurCheckPoint = response.MainLinePro.CurCheckPoint;
                mainLineProgresses.Add(response.MainLinePro);

                switch (response.Operation)
                {
                    case OperationTypeEnum.OteTransfer:
                        {
                            //MainLineProgress. = response.TransferTarget;
                        }
                        OnMainLineUpdate?.Invoke();
                        break;
                    case OperationTypeEnum.OteEnterBattle:
                        break;
                    case OperationTypeEnum.OteTransferAndEnterbattle:
                        break;

                }
                action.Invoke(response);
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }

        }

        //请求最近通关玩家
        public async void ClaimRecentPassed(EnumFunction enumFunction, int mainLineId)
        {
            var response = await MessageSendHelper.CsClaimrecentpassed(new CS_ClaimRecentPassed() { Function = enumFunction, Params = mainLineId });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                recentPasseds = response.RecentPassed.ToList();
                OnClaimRecentPasseUpdate?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }

        public async void Choosemainlineplot(int plotId, int iType, int iEpisodeId)
        {
            var response = await MessageSendHelper.CsChoosemainlineplot(new CS_ChooseMainlinePlot() { PlotId = plotId, Type = iType, EpisodeId = iEpisodeId }, SessionType.GameServer, true);
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                if (iType == 0)
                {
                    personalPlot.Add(plotId);
                }
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }
        public async void ClaimMissDesc(int DescId)
        {
            var response = await MessageSendHelper.CsClaimmainmissionreward(new CS_ClaimMainMissionReward() { Index = DescId });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                CheckPointDescRewardList.Add(DescId);
                OnClaimMainlineDescRewardUpdate.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }
        //获取挂机信息
        public async void ClaimOnHookInfo()
        {
            var response = await MessageSendHelper.CsClaimonhookinfo(new CS_ClaimOnHookInfo());
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                //if (response.CurOnHookNode != 0)
                //{
                //    mainLineHookCheckNode = response.CurOnHookNode;
                //}

                hookrewards = response.GainReward.ToList();
                OnHookrewardUpdate?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }

        //结算挂机收益
        public async void SettleOnHookReward()
        {
            var response = await MessageSendHelper.CsSettleonhookreward(new CS_SettleOnHookReward(), SessionType.GameServer, true);
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                StartOnHookTime = CommonTools.ServerTime;
                AudioManager.PlaySound(81);
                OnSettleOnHookRewardUpdate?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }

        }

        public bool CheckNextBattle()
        {

            if (NewMainLineProgress != null && PassCheckNode.Contains(GameDoc.GameConfig.openmainlinenextbattle))
            {

                //var missionInfos = GameDocument.Instance.MainLineManager.GetKeyNodeMissionInfoByKeyNodeId(CurKeyNodeId);
                //if (missionInfos != null && missionInfos.Count > 0)
                //{
                //    bool isNextBattle = true;
                //    foreach (var item in missionInfos)
                //    {
                //        if (item.MissionStatus == MissionStatusEnum.MseUnFinished)
                //        {
                //            isNextBattle = false;
                //            break;
                //        }
                //    }
                //    ///任务完成 奖励没有领取不能进入下一场
                //    if (isNextBattle == true && GameDocument.Instance.MainLineManager.CurKeyNodeClaim == false)
                //    {
                //        return false;
                //    }
                //}这个判断做不了 刷新任务的消息在战斗结算后

                var config = GetConfigByCheckPointId(NewMainLineProgress.CurCheckPoint);
                var lastNode = GetConfigByNodePointId(NewMainLineProgress.LastOperationtNode);
                if (config != null && config.type == 0 && NewMainLineProgress.UnlockNodes.count == 1)
                {
                    if (GameDoc.PlayerManager.CloseMainlinePlot)
                    {
                        return true;
                    }
                    else
                    {
                        var newNode = GetConfigByNodePointId(NewMainLineProgress.UnlockNodes[0]);
                        return (lastNode != null && lastNode.laterplot.Count == 0 && newNode.nodetype == 1 && newNode != null && newNode.beforeplot.Count == 0 ||
                                lastNode != null && lastNode.laterplot.Count == 0 && newNode.nodetype == 2 && newNode != null && newNode.beforeplot.Count == 0 ||
                               lastNode == null && NewMainLineProgress.LastOperationtNode == 0 && newNode.nodetype == 2 && newNode != null && newNode.beforeplot.Count == 0 ||
                               lastNode == null && NewMainLineProgress.LastOperationtNode == 0 && newNode.nodetype == 1 && newNode != null && newNode.beforeplot.Count == 0);

                    }
                }
            }
            return false;
        }


        public async ETTask<bool> EnterNextBattle(bool skipBattle)
        {
            // 当前关键节点的任务是否
            var missionInfos = GameDocument.Instance.MainLineManager.GetKeyNodeMissionInfoByKeyNodeId(CurKeyNodeId);
            if (missionInfos != null && missionInfos.Count > 0)
            {
                bool isNextBattle = false;
                foreach (var item in missionInfos)
                {
                    if (item.MissionStatus == MissionStatusEnum.MseUnFinished)
                    {
                        isNextBattle = true;
                        break;
                    }
                }
                //没有未完成的任务
                if (isNextBattle == false && GameDocument.Instance.MainLineManager.CurKeyNodeClaim == false)
                {
                    TipsView.ShowTipsView(1000423);
                    return false;
                }
            }


            var config = GetConfigByCheckPointId(NewMainLineProgress.CurCheckPoint);
            if (config != null && GameDoc.PlayerManager.PlayerLv >= config.unlocklv)
            {
                var responese = await GameDoc.FightManager.TosFightEnter(BattleSubTypeEnum.BsteMainLineCheckPoint, skipBattle, NewMainLineProgress.UnlockNodes[0].ToString());
                if (responese.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
                {
                    if (mainLineProgresses.Count > 0)
                    {
                        var pro = mainLineProgresses[0];
                        differenceMainline(pro);
                        mainLineProgresses.Remove(pro);
                    }
                    return true;
                }
            }
            else
            {
                TipsView.ShowTipsView(string.Format(GameDoc.StrLib[981], config.unlocklv));

            }
            return false;
        }


        //发送密码
        public async void InputPassword(int passWord, Action<bool> action)
        {

            var response = await MessageSendHelper.CsInputpassword(new CS_InputPassword() { PswOrder = passWord });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {

            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }

        }

        public void DirectEnterMainLineFight()
        {

            var infos = GameDocument.Instance.MainLineManager.LogicNodesInfos[ShowChapterId];
            for (int i = 0; i < infos.Count; i++)
            {
                if (infos[i].staus == NodeInfoStaus.UnLock)
                {
                    GameDocument.Instance.FightManager.TosFightEnter(BattleSubTypeEnum.BsteMainLineCheckPoint, false, infos[i].LineNode.id.ToString());
                }
            }

        }


        public async void Completekeynodemission()
        {
            var response = await MessageSendHelper.CsCompletekeynodemission(new CS_CompleteKeyNodeMission());
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {

            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }

        /// <summary>
        /// 主线闯关排行榜
        /// </summary>
        public async void ClaimPassedRanking()
        {
            var response = await MessageSendHelper.CsClaimpassedranking(new CS_ClaimPassedRanking() { });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                mainLineRankingInfos = response.Ranking.ToList();
                MyRank = response.PlayerRank;
                MyPassNode = response.PlayerNode;
                OnClaimMainlineRankUpdate?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }

        }


        /// <summary>
        /// 宝箱节点
        /// </summary>
        public async void CsPassmainlineBoxNode(int nodeid)
        {
            var response = await MessageSendHelper.CsPassmainlinenode(new CS_PassMainlineNode() { NodeId =nodeid });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
          
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }

        }


        public void ClaimQuickOnHook()
        {
            MessageSendHelper.CsQuickonhook(new CS_QuickOnHook() { });

        }

        public void ClaimKeynodemissioninfo()
        {
            MessageSendHelper.CsKeynodemissioninfo(new CS_KeyNodeMissionInfo());
        }

        [MessageHandler(MessageId.SC_KeyNodeMissionInfo)]
        private void scKeyNodeMissionInfo(SC_KeyNodeMissionInfo response)
        {
            if (response != null)
            {
                CurKeyNodeId = response.KeyNodeId;
                CurKeyNodeClaim = response.CurKeyNodeClaim;
                var config = GetKeyNodeConfigById(CurKeyNodeId);
                if (config != null)
                {
                    if (mainLineMissionDic.ContainsKey(config.mainlinemissionid) && mainLineMissionDic[config.mainlinemissionid].ContainsKey(config.id))
                    {
                        foreach (var item in response.Missions)
                        {
                            var miss = mainLineMissionDic[config.mainlinemissionid][config.id].FirstOrDefault(s => s.MisisonId == item.CfgId);
                            if (miss != null)
                            {
                                miss.Updata(item.Status, item.Progress);
                            }
                        }
                    }
                    KeyNodeMissonUpdate?.Invoke();
                }
            }
        }

        Dictionary<int, Dictionary<int, List<PlotInfoMssion>>> mainLineMissionDic = new Dictionary<int, Dictionary<int, List<PlotInfoMssion>>>();

        public List<int> GetCurKeyNodeList()
        {
            return GetKeyNodeListByChapterId(CurChapterId);
        }

        public List<int> GetKeyNodeListByChapterId(int iChapterId)
        {
            if (mainLineMissionDic.ContainsKey(iChapterId))
            {
                return mainLineMissionDic[iChapterId].Keys.ToList();
            }
            return new List<int>();
        }


        [MessageHandler(MessageId.SC_QuickOnHook)]
        private void sc_QuickOnHook(SC_QuickOnHook response)
        {
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                TodayOnHookTimeQuick = response.TodayOnHookTime;
                FreeQuickTimes = response.FreeQuickTimes;
                AudioManager.PlaySound(82);
                OnMainlineQuickHookTimesUpdateHandleUpdate?.Invoke(TodayOnHookTimeQuick);
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }

        }

        public List<ChapterDesc> GetChapterDesc(MainLineMission mainLineMission)
        {
            List<ChapterDesc> Descs = new List<ChapterDesc>();
            if (ChapterCheckPointDescConfig.ContainsKey(mainLineMission.id))
            {
                var Configs = ChapterCheckPointDescConfig[mainLineMission.id];
                bool newPlot = true;
                bool newChapter = false;
                bool isBreak = false;
                foreach (var item in Configs)
                {
                    bool flag = false;
                    ChapterDesc desc = new ChapterDesc();
                    desc.isTitle = true;
                    desc.content = GameDocument.Instance.StrLib[item.title];
                    Descs.Add(desc);
                    foreach (var node in item.nodelist)
                    {
                        if (PassCheckNode.Contains(node))
                        {
                            var nodeConfig = GetConfigByNodePointId(node);
                            if (nodeConfig != null)
                            {
                                desc = new ChapterDesc();
                                desc.isTitle = false;
                                desc.content = string.Empty;
                                foreach (var nodedesc in nodeConfig.nodedesc)
                                {
                                    desc.content += GameDocument.Instance.StrLib[nodedesc];
                                }
                                Descs.Add(desc);
                            }
                            Descs[Descs.Count - 1].isEnd = ChapterCheckPointDescConfig.Last().Value.Last().nodelist.Last() == node;
                        }
                        else
                        {
                            var nodeConfig = GetConfigByNodePointId(node);
                            if (nodeConfig != null)
                            {
                                newPlot = !(node == item.nodelist[item.nodelist.Count - 1]);
                                desc = new ChapterDesc();
                                desc.isTitle = false;
                                desc.content = string.Format(GameDocument.Instance.StrLib[69], GetNodeName(node));
                                Descs.Add(desc);
                            }
                            flag = true;
                            newChapter = item.id == Configs[Configs.Count - 1].id && node == item.nodelist[item.nodelist.Count - 1];
                            break;
                        }
                    }
                    if (flag)
                    {
                        isBreak = true;
                        break;
                    }
                }

                if (isBreak == true)
                {
                    if (newChapter == true && newPlot == false)
                    {
                        Descs[Descs.Count - 1].content += GameDoc.StrLib[80];
                    }
                    else if (newPlot == false)
                    {
                        Descs[Descs.Count - 1].content += GameDoc.StrLib[81];
                    }
                    else
                    {
                        Descs[Descs.Count - 1].content += GameDoc.StrLib[82];
                    }
                }

            }

            return Descs;
        }

        public MainLineDescRewardInfo GetCurChapterDescReward()
        {
            foreach (var ChapterId in GameDocument.Instance.MainLineManager.LogicNodesInfos.Keys)
            {
                if (ChapterCheckPointDescConfig.ContainsKey(ChapterId))
                {
                    var Configs = ChapterCheckPointDescConfig[ChapterId];
                    foreach (var item in Configs)
                    {
                        if (!CheckPointDescRewardList.Contains(item.id))
                        {
                            foreach (var nodeId in item.nodelist)
                            {
                                if (!PassCheckNode.Contains(nodeId))
                                {
                                    NewDescRewardAction?.Invoke(false);
                                    return new MainLineDescRewardInfo(item, false);
                                }
                            }
                            NewDescRewardAction?.Invoke(true);
                            return new MainLineDescRewardInfo(item, true);
                        }
                    }
                }
            }
            NewDescRewardAction?.Invoke(false);
            return null;
        }

        public string GetCurChapterDescTitle()
        {
            var config = GetConfigByMainLineMissionId(CurChapterId);
            if (config != null)
            {
                var title = GetChapterDesc(config).LastOrDefault(s => s.isTitle);
                return title != null ? title.content : string.Empty;

            }
            return string.Empty;
        }

        public string GetLastChapterDescTitle()
        {
            var last = ChapterCheckPointDescConfig.Keys.LastOrDefault();
            var config = GetConfigByMainLineMissionId(last);
            if (config != null)
            {
                var title = GetChapterDesc(config).LastOrDefault(s => s.isTitle);
                return title != null ? $"{GameDoc.StrLib[config.title]}|{title.content}" : string.Empty;

            }
            return string.Empty;
        }

        public MainLineMission GetLastChapter()
        {
            var last = ChapterCheckPointDescConfig.Keys.LastOrDefault();
            return GetConfigByMainLineMissionId(last);
        }




        //根据通过的关卡查找已经通关的节点
        private void PassCheckNodeByCheckPoint()
        {
            NewPassNode.Clear();
            for (int i = 1; i <= mainLineProgress.AlreadyPassed; i++)
            {
                var CheckPoint = GetConfigByCheckPointId(i);
                if (CheckPoint != null)
                {
                    foreach (var item in CheckPoint.nodelist)
                    {
                        if (!PassCheckNode.Contains(item))
                        {
                            PassCheckNode.Add(item);
                            NewPassNode.Add(item);
                        }
                    }
                }
            }
            foreach (var item in mainLineProgress.Progress)
            {
                if (!PassCheckNode.Contains(item))
                {
                    PassCheckNode.Add(item);
                    NewPassNode.Add(item);
                }
            }
        }

        /// <summary>
        /// 迷阵型节点里面根据进度查找已经解锁的节点
        /// </summary>
        private void PassUnLockOversCheckPoint()
        {
            //如果是当前是迷阵型 要记录已经解锁的节点
            var CheckPointConfig = GetConfigByCheckPointId(mainLineProgress.CurCheckPoint);
            if (CheckPointConfig != null && CheckPointConfig.type == 4)
            {
                UnLockOvers.Clear();
                foreach (var item in mainLineProgress.Progress)
                {
                    if (!UnLockOvers.Contains(item) && !PassCheckNode.Contains(item))
                    {
                        UnLockOvers.Add(item);
                    }
                    var config = GetConfigByNodePointId(item);
                    if (config != null && config.afternodeid.Count > 0)
                    {
                        foreach (var UnlockOver in config.afternodeid)
                        {
                            if (!UnLockOvers.Contains(UnlockOver) && !PassCheckNode.Contains(UnlockOver))//
                            {
                                UnLockOvers.Add(UnlockOver);
                            }
                        }
                    }
                }
            }
        }
        //剧情
        public Plot GetConfigByPlotId(int plotId)
        {
            var config = PlotConfig["Id"][plotId];
            return config;
        }

        public PlotAffect GetPlotAffectConfigByNodeId(int nodeId)
        {
            var config = PlotAffectConfig["Id"][nodeId];
            return config;
        }

        public Hotfix_PlotReplaceStr GetPlotReplaceStr(string id)
        {
            var config = PlotReplaceStr["Id"][id];
            return config;
        }

        public KeyNodeConfig GetKeyNodeConfigById(int id)
        {
            var config = keyNodeConfigs["Id"][id];
            return config;
        }

        public RewardView GetShowRewardConfigByNodeId(int nodeId)
        {
            var config = MainLineNodeShowReward["Id"][nodeId];

            if (config != null && config.onshowreward.Count == 3)
            {
                return new RewardView(config.onshowreward);
            }
            return null;
        }

        //关卡
        public MainLineCheckPoint GetConfigByCheckPointId(int CheckPointId)
        {
            var config = CheckPointConfig["Id"][CheckPointId];
            return config;
        }

        //节点
        public MainLineNode GetConfigByNodePointId(int NodeId)
        {
            var config = NodePointConfig["Id"][NodeId];
            return config;
        }

        public Hotfix_MainLineNode GetHotfixConfigByNodePointId(int NodeId)
        {
            var config = HotfixNodePointConfig["Id"][NodeId];
            return config;
        }


        public Hotfix_MainLineCheckPoint GetHotfixConfigByCheckPointId(int NodeId)
        {
            var config = HotfixCheckPointConfig["Id"][NodeId];

            return config;
        }

        public Hotfix_MainLineNodeSpecial GetHotfixNodeSpecialConfigByNodeId(int NodeId)
        {
            var config = HotfixMainLineNodeSpecial["Id"][NodeId];
            return config;
        }

        public string GetNodeSpecialRes(int NodeId)
        {
            var config = GetHotfixNodeSpecialConfigByNodeId(NodeId);
            var res = MainLineItem.AssetList.MainLineItem;
            if (config != null)
            {
                switch (config.nodetype)
                {
                    case 1:
                        res = MainLineItem.AssetList.MainLineItemImage;
                        break;
                    default:
                        res = MainLineItem.AssetList.MainLineItem;
                        break;
                }
            }
            return res;
        }

        //获得章节
        public MainLineMission GetConfigByMainLineMissionId(int MissionId)
        {
            var config = MainLineMissiontConfig["Id"][MissionId];
            return config;
        }

        public MainLineQuickOnHook GetConfigMainLineQuickHookByCount(int count)
        {
            if (count >= MainLineQuickHookConfig.Count())
            {
                count = count - 1;
            }
            var config = MainLineQuickHookConfig["Id"][count];
            return config;

        }

        public int GetMaxFreeQuickHookByCount()
        {
            var count = 0;
            foreach (var item in MainLineQuickHookConfig.ToList())
            {
                if (item.consumes.Count > 0)
                {
                    var cost = new RewardView(item.consumes);
                    if (cost.Num == 0)
                    {
                        count++;
                    }
                }
                else
                {
                    count++;
                }
            }
            return count;
        }

        public List<MainLineMission> GetAllChapterMission(int mapType = 1)
        {
            return MainLineMissiontConfig.Where(s => s.maptype == mapType).ToList();
        }

        public string GetNodeName(int nodeId)
        {
            var nodeConfig = GetConfigByNodePointId(nodeId);
            if (nodeConfig != null)
            {
                return string.Format(GameDoc.StrLib[nodeConfig.showname], nodeConfig.nameargs.ToArray());
            }
            return string.Empty;
        }

        public bool IsNodePassByNodeId(int nodeId)
        {
            return PassCheckNode.Contains(nodeId);
        }

        private void UpdateTime()
        {
            var Maxhour = GameDocument.Instance.PlayerManager.VipAddition.onhooktime;
            var timeSpace = CommonTools.ServerTime - StartOnHookTime;
            if (timeSpace.TotalHours < Maxhour)
            {
                GameDocument.Instance.RedNoticeManager.SetNodeStateFalse(RedTreeNodeName.MAINLINEQUICKHOOK_LEAF);
            }
            else
            {
                QuickHookTimeEnd?.Invoke();
            }
        }

        public void AddFunctionToShowUISequence(Func<UIViewModelBase> func)
        {
            ShowUIQueue.Enqueue(new ShowUIData { specialAction = func });
        }
        public class ShowUIData
        {
            public Func<UIViewModelBase> specialAction;
        }
    }
    public class PlotInfoMssion : InfoMission
    {
        public PlotInfoMssion(Mission missionConf, MissionStatusEnum statusEnum, int step) : base(missionConf)
        {
            MissionStatus = statusEnum;
            m_step = step;

        }
    }

}
