/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/9/14 16:21:56
* 文件名：CrossArenaCPManager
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
    /// 新擂台赛组队
    /// </summary>
    public partial class CrossArenaCPManager : GameDocManagerBase, IRevertableManager
    {
        /// <summary>
        /// 队伍玩家数量
        /// </summary>
        public const int TeamPlayerCount = 3;
        private CpPlayerTeam myTeam;
        public bool IsWin { get; private set; }

        public bool HasTeam => MyTeam != null && MyTeam.TeamId > 0;
        public CpPlayerTeam MyTeam => myTeam;
        public List<CPTeam> CPTeams;
        ///// <summary>
        ///// 玩家是否上传编队信息
        ///// </summary>
        //public bool UploadTeamInfo => InitData != null ? InitData.UploadTeamInfo : false;
        /// <summary>
        /// 是否有宠物编队
        /// </summary>
        public bool HasCpPrepare => GameDoc.PrepareWarManager.GetTeamInfoByTeamNumber(TeamNumEnum.TneLtCp1).PetMap.Where(s => s != null && !string.IsNullOrEmpty(s.PetIdx)).Count() > 0;

        /// <summary>
        /// 是否是队长
        /// </summary>
        public bool IsLeader => HasTeam && (MyTeam.LeaderIdx == GameDocument.Instance.PlayerManager.PlayerId);

        public SC_CpTeamFunctionInit InitData;

        public List<CpFriendPlayer> CanInviteFriendPlayerList { get; private set; } = new List<CpFriendPlayer>();
        public List<CPTeamPlayer> CanInviteCpPlayerList { get; private set; } = new List<CPTeamPlayer>();
        /// <summary>
        /// 已经邀请的玩家
        /// </summary>
        public HashSet<string> HasInviteCpPlayers { get; private set; } = new HashSet<string>();
        List<IPetDisplay> tempPetList = new List<IPetDisplay>();
        public long SelfTeamAbility
        {
            get
            {
                var team = GameDoc.PrepareWarManager.GetTeamInfoByTeamNumber(TeamNumEnum.TneLtCp1);
                tempPetList.Clear();
                foreach (var item in team.PetMap)
                {
                    if (!string.IsNullOrEmpty(item.PetIdx))
                    {
                        tempPetList.Add(GameDoc.PetViewManager.FindPetInfoByIdx(item.PetIdx));
                    }
                }
                long SumPower = tempPetList.GetPetSumFighting(true, true, GameDocument.Instance.PrepareWarManager.GetSelfTeamBuffs(BattleSubTypeEnum.BsteLtcpTeam));
                return SumPower;
            }
        }
        /// <summary>
        /// 战斗奖励的分数
        /// </summary>
        public Dictionary<int, int> BattleRewardStar = new Dictionary<int, int>();
        #region 事件

        #region 组队相关
        /// <summary> 初始化协议 </summary>
        public event System.Action InitAction;
        /// <summary> 队伍初始化协议 </summary>
        public event System.Action InitTeamAction;
        /// <summary> 队伍更新 </summary>
        public event System.Action UpdateTeamAction;
        /// <summary> 组队列表更新 </summary>
        public event System.Action<List<CPTeam>> CPTeamsUpdateAction;
        /// <summary>回复邀请</summary>
        public event System.Action<string, bool> ReplayCpInviteAction;
        /// <summary>邀请组队更新</summary>
        public event System.Action InvitePlayerListUpdateAction;
        ///// <summary>查看好友可邀请列表</summary>
        public event System.Action InviteCpFrinedPlayerAction;
        /// <summary>查看可邀请列表</summary>
        public event System.Action InviteCpPlayerAction;
        /// <summary>申请加入擂台队伍</summary>
        public event System.Action<int, bool> ApplyJoinTeamActoin;
        /// <summary>离开队伍</summary>
        public event System.Action LeaveCPTeamActoin;
        /// <summary>解散队伍</summary>
        public event System.Action DisbandCPTeamAction;
        /// <summary>回复玩家申请加入组队消息</summary>
        public event System.Action<string, bool> ReplyJoinTeamAction;
        /// <summary>删除所有申请加入队伍的玩家列表</summary>
        public event System.Action ClearApplyjointeamlistAction;
        /// <summary>删除所有邀请加入的玩家列表</summary>
        public event System.Action ClearreceivecpinvitelistAction;
        /// <summary>创建队伍</summary>
        public event System.Action CreateTeamAction;
        /// <summary>购买次数改变</summary>
        public event System.Action BuyTimesUpdateAction;
        #endregion
        #region 红点提示
        /// <summary>新的邀请，查看后消失</summary>
        public event Action<bool> RedPoint_NewReciveInviteAction;
        /// <summary>新的加入请求，查看后消失</summary>
        public event Action<bool> RedPoint_NewReciveJoinAction;
        /// <summary>队友接收到队长的同意进队，申请的人需要显示红点 </summary>
        public event Action<bool> RedPoint_CapterAgreeJoinTeamAction;
        /// <summary>队伍人数满</summary>
        public event Action<bool> RedPoint_TeamPlayerFullAction;
        /// <summary>队长激活副本</summary>
        public event Action<bool> RedPoint_CopyActiveAction;
        #endregion
        #endregion

        MultiKeyDictionary<CrossArenaCpEventConfig> CrossArenaCfg;
        MultiKeyDictionary<CrossArenaCpDifficultyConfig> DifficultyCfg;
        public CpTeamCfg CpTeamCfg { private set; get; }
        MultiKeyDictionary<CpTeamLvCfg> CpTeamLvCfgs;
        MultiKeyDictionary<CpTeamRewardCfg> CpTeamRewardCfgs;
        Dictionary<int, List<IStagePoint>> CpTeamRewardDataDic = new Dictionary<int, List<IStagePoint>>();
        public List<IStagePoint> CpTeamRewardDataList
        {
            get
            {
                int sceneLvl = GameDocument.Instance.ContestArenaManager.SceneLevel;
                if (CpTeamRewardDataDic.ContainsKey(sceneLvl))
                {
                    return CpTeamRewardDataDic[sceneLvl];
                }
                Debug.LogError($"策划配置出错:CpTeamRewardCfg未找到scenceid为{sceneLvl}的配置");
                return null;
            }
        }
        protected override void OnInit()
        {
            CrossArenaCfg = GameDoc.ExcelLoader.GetExcelData<CrossArenaCpEventConfig>();
            DifficultyCfg = GameDoc.ExcelLoader.GetExcelData<CrossArenaCpDifficultyConfig>();
            CpTeamLvCfgs = GameDoc.ExcelLoader.GetExcelData<CpTeamLvCfg>();
            CpTeamCfg = GameDoc.ExcelLoader.GetExcelData<CpTeamCfg>()["id"][1];
            CpTeamRewardCfgs = GameDoc.ExcelLoader.GetExcelData<CpTeamRewardCfg>();


            foreach (var item in CpTeamCfg.diffcultscore)
            {
                BattleRewardStar.Add(item[0], item[1]);
            }
            Dictionary<int, int> indexDic = new Dictionary<int, int>();
            foreach (CpTeamRewardCfg item in CpTeamRewardCfgs)
            {
                //if (index <= 4)
                if (!CpTeamRewardDataDic.ContainsKey(item.scenceid))
                {
                    CpTeamRewardDataDic.Add(item.scenceid, new List<IStagePoint>());
                    indexDic.Add(item.scenceid, 0);
                }
                CpTeamRewardDataDic[item.scenceid].Add(new CpTeamRewardData(item, indexDic[item.scenceid]++));
            }
        }

        private void ClearData()
        {
            InitData = null;
            myTeam = null;
            allFloors = null;
            copyPlayers = null;
            FloorIds.Clear();
            IsWin = false;
            LastPassPointId = -1;
            HasInviteCpPlayers.Clear();
            CopyOnlinePlayrList.Clear();
        }


        public override void Reset()
        {
            ClearData();

        }
        #region 组队相关
        bool isReq = false;
        /// <summary>
        /// 进入组队玩法前，需要请求初始化协议，然后需要编队队伍
        /// </summary>
        /// <returns></returns>
        public bool EnterCP()
        {
            //改为必定是开启的
            //long startCpTime = (long)CommonTools.CurrentTimestamp;
            //var time = CommonTools.CurrentTimestamp - startCpTime;
            //var timespan = TimeSpan.FromMilliseconds(time);
            //if (time >= 0)
            //{
            //if (InitData == null)
            //{
            //    isReq = true;
            //    ReqCS_CpTeamFunctionInit();
            //}
            //else
            //{
            //    TryShowCpView();
            //}
            isReq = true;
            ReqCS_CpTeamFunctionInit();
            return true;
            //}
            //TipsView.ShowTipsView(string.Format(GameDoc.StrLib[80000], timespan.TotalDays));
            //return false;
        }
        /// <summary>
        /// 初始化协议
        /// </summary>
        public void ReqCS_CpTeamFunctionInit()
        {
            MessageSendHelper.Send(new CS_CpTeamFunctionInit());
        }
        /// <summary>
        /// 没有编队时，需要等待编队完成后才能打开组队界面
        /// </summary>
        private void TryShowCpView()
        {
            if (InitData.NeedClientUpdateTeam)
            {
                if (!HasCpPrepare)//第一次编队
                {
                    ShowPrepare();
                }
                else
                {
                    MessageBox.Invoke(GameDoc.StrLib[333], GameDoc.StrLib[4510], MessageBox.MessageBoxStyleFlag.BTN_OK, (s) =>
                    {
                        if (s == MessageBox.MessageBoxStyleFlag.BTN_OK)
                        {
                            ShowPrepareByUpdate();
                        }
                    });
                }
            }
            else
            {
                ReqUpdateLastTeamInfo();
                GameDocument.Instance.UIManager.ShowUI<CrossArenaCPView>();
            }
        }
        public async void ShowPrepare()
        {
            var view = GameDocument.Instance.UIManager.ShowUI<PrepareWar>();
            view.SetEnterType(BattleSubTypeEnum.BsteLtcpTeam, TeamTypeEnum.TteLtCp, null);
            await Awaiters.Until(() => !GameDocument.Instance.UIManager.IsUIViewShowing<PrepareWar>());
            GameDocument.Instance.UIManager.ShowUI<CrossArenaCPView>();
        }
        /// <summary>
        /// 队伍有变更必须强制更新
        /// </summary>
        public async void ShowPrepareByUpdate()
        {
            var view = GameDocument.Instance.UIManager.ShowUI<PrepareWar>();
            view.SetEnterType(BattleSubTypeEnum.BsteLtcpTeam, TeamTypeEnum.TteLtCp, null);
            await Awaiters.Until(() => !GameDocument.Instance.UIManager.IsUIViewShowing<PrepareWar>());
            if (view.IsSaveTeamInfo)
            {
                if (!InitData.NeedClientUpdateTeam)
                {
                    GameDocument.Instance.UIManager.ShowUI<CrossArenaCPView>();
                }
                await Awaiters.Until(() => !InitData.NeedClientUpdateTeam);
                GameDocument.Instance.UIManager.ShowUI<CrossArenaCPView>();
            }
        }
        public async void ReqUpdateLastTeamInfo()
        {
            await MessageSendHelper.CsCpuselastteaminfo(new CS_CpUseLastTeamInfo() { });
        }
        private void InitReq()
        {
            ReqCS_ReceiveCpInviteList();
            ReqCS_ApplyJoinTeamList();
        }

        [MessageHandler(MessageId.SC_CpTeamFunctionInit)]
        void OnSC_CpTeamFunctionInit(SC_CpTeamFunctionInit response)
        {
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                InitData = response;
                InitReq();

                InitAction?.Invoke();
                if (isReq)//第一次请求协议
                {
                    TryShowCpView();
                    isReq = false;
                }
            }

        }
        /// <summary>
        /// 获取自己的队伍
        /// </summary>
        public async ETTask ReqClaimMyCpTeam()
        {
            SC_ClaimMyCpTeam response = await MessageSendHelper.CsClaimmycpteam(new CS_ClaimMyCpTeam() { });
            myTeam = response.Team;
            InitTeamAction?.Invoke();
        }
        /// <summary>
        /// 自己创建队伍时,不会推送这个消息。所以当有新队伍时，一定是队长拉进队伍。需要显示红点
        /// </summary>
        /// <param name="response"></param>
        [MessageHandler(MessageId.SC_CpPlayerTeamUpdate)]
        void OnSC_CpPlayerTeamUpdate(SC_CpPlayerTeamUpdate response)
        {
            if (InitData == null)
                return;
            bool hasTeam = HasTeam;
            if (response.Team == null || response.Team.TeamId <= 0)//队伍消失
            {
                myTeam = null;
                if (hasTeam)//离开队伍
                {
                    LeaveCPTeamActoin?.Invoke();
                }
            }
            else
            {
                int lastPlayerCount = (myTeam != null && myTeam.Players != null) ? myTeam.Players.count : 0;
                myTeam = response.Team;
                if (!hasTeam)
                {//自己被队长拉入队伍
                    GameDoc.UIManager.ShowUI<CrossArenaCPTeamView>();
                }
                if (IsLeader && myTeam.Players.Count >= TeamPlayerCount)
                {
                    CanInviteFriendPlayerList.Clear();
                    InvitePlayerListUpdateAction?.Invoke();
                }
                //不需要显示满员红点
                //if (lastPlayerCount < myTeam.Players.Count)//有人数增加
                //{
                //    if (myTeam.Players.Count >= TeamPlayerCount)
                //    { //满员
                //        if (!GameDoc.UIManager.IsUIViewShowing<CrossArenaCPTeamView>())//如果在这个界面则不需要显示红点
                //            RedPoint_TeamPlayerFullAction?.Invoke(true);
                //    }
                //}
            }
            UpdateTeamAction?.Invoke();
        }
        /// <summary>
        /// 获取队伍列表
        /// </summary>
        public async void ReqClaimCPTeams()
        {
            var response = await MessageSendHelper.CsClaimcpteams(new CS_ClaimCPTeams());
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                CPTeams = response.Teams.ToList();
                CPTeamsUpdateAction?.Invoke(CPTeams);
            }
        }
        /// <summary>
        /// 创建队伍
        /// </summary>
        /// <param name="teamName"></param>
        /// <param name="needAblity"></param>
        public async void ReqCreateCpTeam(string teamName, long needAblity, bool autoJoin)
        {
            var response = await MessageSendHelper.CsCreatecpteam(new CS_CreateCpTeam() { NeedAbility = needAblity, TeamName = teamName, AutoJoin = autoJoin });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                CreateTeamAction?.Invoke();
                GameDocument.Instance.UIManager.ShowUI<CrossArenaCPTeamView>();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode);
            }
        }
        /// <summary>
        /// 申请加入擂台队伍
        /// </summary>
        public async void ReqApplyJoinCPTeam(int teamId)
        {
            var response = await MessageSendHelper.CsApplyjoincpteam(new CS_ApplyJoinCPTeam() { TeamId = teamId });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(GameDoc.StrLib[80002]);
                ApplyJoinTeamActoin?.Invoke(teamId, true);
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode);
                switch (response.RetCode.RetCode_)
                {
                    case RetCodeEnum.RceCpTeamNotExists:
                    case RetCodeEnum.RceCpPlayerInTeam:
                    case RetCodeEnum.RcePlayerLvNotEnough:
                        ReqClaimCPTeams();
                        break;
                    default:
                        break;
                }
                ApplyJoinTeamActoin?.Invoke(teamId, false);
            }
        }
        /// <summary>
        /// 离开组队
        /// </summary>
        public async void ReqCS_LeaveCPTeam()
        {
            var response = await MessageSendHelper.CsLeavecpteam(new CS_LeaveCPTeam() { });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                if (MyTeam != null)
                {
                    int teamId = MyTeam.TeamId;
                    myTeam = null;
                    LeaveCPTeamActoin?.Invoke();
                }
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode);
            }
        }
        /// <summary>
        /// 查看好友可邀请列表
        /// </summary>
        public async void ReqCS_FriendClaimCanInviteCpPlayer()
        {
            var response = await MessageSendHelper.CsClaimcaninvitecpplayer(new CS_ClaimCanInviteCpPlayer() { });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                CanInviteFriendPlayerList = response.Players.ToList();
                HasInviteCpPlayers.Clear();//应策划要求，更新列表后清除邀请列表
                InviteCpFrinedPlayerAction?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode);
            }
        }
        /// <summary>
        /// 查看可邀请列表
        /// </summary>
        public async void ReqCS_InviteClaimCpPlayers()
        {
            var response = await MessageSendHelper.CsClaimcpplayers(new CS_ClaimCpPlayers() { });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                CanInviteCpPlayerList = response.Players.ToList();
                HasInviteCpPlayers.Clear();//应策划要求，更新列表后清除邀请列表
                InviteCpPlayerAction?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode);
            }
        }
        /// <summary>
        /// 收到的邀请列表
        /// </summary>
        public List<InviteCpPlayer> InviteCpPlayers { get; private set; }
        /// <summary>
        /// 收到的申请列表
        /// </summary>
        public List<InviteCpPlayer> RecveJoinCpPlayers { get; private set; }
        /// <summary>
        /// 收到的邀请
        /// </summary>
        /// <param name="onfinsh"></param>
        public async void ReqCS_ReceiveCpInviteList()
        {
            var response = await MessageSendHelper.CsReceivecpinvitelist(new CS_ReceiveCpInviteList() { });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                InviteCpPlayers = response.Players.ToList();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode);
            }
        }
        [MessageHandler(MessageId.SC_AddNewCpInvite)]
        public void OnScAddNewCpInvite(SC_AddNewCpInvite response)
        {
            if (InviteCpPlayers == null)
            {
                InviteCpPlayers = new List<InviteCpPlayer>();
            }
            InviteCpPlayers.Add(response.Player);
            RedPoint_NewReciveInviteAction?.Invoke(true);
        }
        /// <summary>
        /// 邀请玩家组队
        /// </summary>
        /// <param name="teamId"></param>
        /// <param name="accept"></param>
        public async void ReqCS_InvitePlayerJoinTeam(string playerId)
        {
            var response = await MessageSendHelper.CsInviteplayerjointeam(new CS_InvitePlayerJoinTeam() { PlayerIdx = playerId });
            //if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                if (CanInviteFriendPlayerList != null)
                {
                    var find = CanInviteFriendPlayerList.FirstOrDefault(s => s.PlayerIdx == playerId);
                    if (find != null)
                        CanInviteFriendPlayerList.Remove(find);
                }
                HasInviteCpPlayers.Add(playerId);
                //TipsView.ShowTipsView(GameDocument.Instance.StrLib[3654]);
                InvitePlayerListUpdateAction?.Invoke();
            }
            //else
            {
                //应策划要求，不要反馈
                //   TipsView.ShowTipsView(response.RetCode);
            }
        }
        [MessageHandler(MessageId.SC_AddNewApplyJoinTeam)]
        public void SCAddNewApplyJoinTeam(SC_AddNewApplyJoinTeam response)
        {
            if (RecveJoinCpPlayers == null)
            {
                RecveJoinCpPlayers = new List<InviteCpPlayer>();
            }
            RecveJoinCpPlayers.Add(response.Player);
            RedPoint_NewReciveJoinAction?.Invoke(true);
        }

        private void RemoveInviteCpPlayer(string playerId)
        {
            if (InviteCpPlayers.Count > 0)
            {
                for (int i = InviteCpPlayers.Count - 1; i >= 0; i--)
                {
                    if (InviteCpPlayers[i].PlayerIdx == playerId)
                    {
                        InviteCpPlayers.RemoveAt(i);
                    }
                }
            }
        }

        /// <summary>
        /// 回复邀请
        /// </summary>
        /// <param name="teamId"></param>
        /// <param name="accept"></param>
        public async void ReqCS_ReplyCpInvite(string playerId, bool accept)
        {
            var response = await MessageSendHelper.CsReplycpinvite(new CS_ReplyCpInvite() { Accept = accept, InvitePlayerId = playerId });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                if (!accept)
                {
                    RemoveInviteCpPlayer(playerId);
                }
                else
                {
                    InviteCpPlayers.Clear();
                }
                ReplayCpInviteAction?.Invoke(playerId, accept);
            }
            else
            {
                if (response.RetCode.RetCode_ == RetCodeEnum.RceCpTeamNotExists)//队伍已解锁，清除
                {
                    RemoveInviteCpPlayer(playerId);
                    ReplayCpInviteAction?.Invoke(playerId, accept);
                }
                TipsView.ShowTipsView(response.RetCode);
            }
        }
        /// <summary>
        /// 申请加入队伍的玩家列表
        /// </summary>
        public async void ReqCS_ApplyJoinTeamList()
        {
            var response = await MessageSendHelper.CsApplyjointeamlist(new CS_ApplyJoinTeamList() { });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                RecveJoinCpPlayers = response.Players.ToList();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode);
            }
        }
        /// <summary>
        /// 回复玩家申请加入组队消息
        /// </summary>
        public async void ReqCS_ReplyJoinTeamRequest(string playerIdx, bool isAgree)
        {
            var response = await MessageSendHelper.CsReplyjointeamrequest(new CS_ReplyJoinTeamRequest() { PlayerIdx = playerIdx, Accept = isAgree });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                if (RecveJoinCpPlayers.Count > 0)
                {
                    for (int i = RecveJoinCpPlayers.Count - 1; i >= 0; i--)
                    {
                        if (RecveJoinCpPlayers[i].PlayerIdx == playerIdx)
                        {
                            RecveJoinCpPlayers.RemoveAt(i);
                        }
                    }
                }
                ReplyJoinTeamAction?.Invoke(playerIdx, isAgree);
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode);
            }
        }
        /// <summary>
        /// 解散队伍
        /// </summary>
        public async void ReqCS_DisbandCPTeam()
        {
            var response = await MessageSendHelper.CsDisbandcpteam(new CS_DisbandCPTeam() { });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                DisbandCPTeamAction?.Invoke();
                //TipsView.ShowTipsView(GameDoc.StrLib[80039]);
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode);
            }
        }
        /// <summary>
        /// 删除所有申请列表
        /// </summary>
        public async void ReqCS_ClearApplyJoinTeamList()
        {
            var response = await MessageSendHelper.CsClearapplyjointeamlist(new CS_ClearApplyJoinTeamList() { });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                ClearApplyjointeamlistAction?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode);
            }
        }
        /// <summary>
        /// 删除所有邀请列表
        /// </summary>
        public async void ReqCS_ClearReceiveCpInviteList()
        {
            var response = await MessageSendHelper.CsClearreceivecpinvitelist(new CS_ClearReceiveCpInviteList() { });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                ClearreceivecpinvitelistAction?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode);
            }
        }
        /// <summary>
        /// 自动匹配
        /// </summary>
        /// <param name="onfinsh"></param>
        public async void ReqCpAutoMatch(System.Action onfinsh)
        {
            var response = await MessageSendHelper.CsCpautomatch(new CS_CpAutoMatch());
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                onfinsh?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode);
            }
        }
        /// <summary>
        /// 取消自动匹配
        /// </summary>
        /// <param name="onfinsh"></param>
        public async void ReqCpCancelMatch(System.Action onfinsh)
        {
            var response = await MessageSendHelper.CsCpcancelmatch(new CS_CpCancelMatch());
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                onfinsh?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode);
            }
        }
        /// <summary>
        /// 队长踢人
        /// </summary>
        /// <param name="onfinsh"></param>
        public async void ReqCpKickOutTeammate(string playerIdx)
        {
            var response = await MessageSendHelper.CsCpkickoutteammate(new CS_CpKickOutTeammate() { PlayerIdx = playerIdx });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode);
            }
        }
        /// <summary>
        /// 进入组队玩法
        /// </summary>
        /// <param name="onfinsh"></param>
        public async void ReqCS_CpEnterScene()
        {
            var response = await MessageSendHelper.CsCpenterscene(new CS_CpEnterScene());
            //if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            //{
            //}
            //else
            //{
            //    TipsView.ShowTipsView(response.RetCode);

            //}
        }
        /// <summary>
        /// 退出组队玩法
        /// </summary>
        /// <param name="onfinsh"></param>
        public async void ReqCS_CpLeaveScene()
        {
            var response = await MessageSendHelper.CsCpleavescene(new CS_CpLeaveScene());
            //if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            //{
            //}
            //else
            //{
            //    TipsView.ShowTipsView(response.RetCode);
            //}
        }
        public async void ReqCS_BuyCanPlayTimes()
        {
            var response = await MessageSendHelper.CsBuycanplaytimes(new CS_BuyCanPlayTimes());
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode);

            }
        }
        [MessageHandler(MessageId.SC_UpdateBuyCpTeamPlayTimes)]
        public void OnSC_UpdateBuyCpTeamPlayTimes(SC_UpdateBuyCpTeamPlayTimes response)
        {
            InitData.BuyGamePlayTimes = response.Times;
            BuyTimesUpdateAction?.Invoke();
        }
        [MessageHandler(MessageId.SC_UpCpCopyPlayTimes)]
        public void OnSC_UpCpCopyCanPlayTimes(SC_UpCpCopyPlayTimes msg)
        {
            InitData.PlayTimes = msg.Times;
            BuyTimesUpdateAction?.Invoke();
        }

        #endregion
        #region 配置
        public CrossArenaCpEventConfig GetEventCfg(int eventType)
        {
            return CrossArenaCfg["id"][eventType];
        }
        public CrossArenaCpDifficultyConfig GetDifficultyConfig(int diffculty)
        {
            return DifficultyCfg["lvl"][diffculty];
        }
        public CpTeamLvCfg GetSelfTeamLvlCfg()
        {
            return GetCpTeamLvCfg(GameDoc.PlayerManager.PlayerLv);
        }
        public CpTeamLvCfg GetCpTeamLvCfg(int lvl)
        {
            foreach (CpTeamLvCfg cfg in CpTeamLvCfgs)
            {
                if (lvl >= cfg.levell && lvl < cfg.levelh)
                {
                    return cfg;
                }
            }
            Debug.LogError("策划配置《CpTeamLvCfg》是否配置正确？");
            return null;
        }
        #endregion
        /// <summary>
        /// 获得能够购买的次数
        /// </summary>
        /// <returns></returns>
        public int GetCanBuyGamePlayCount()
        {
            return GameDoc.PlayerManager.VipAddition.cpweeklybuycount + GameDoc.ContestArenaManager.SelfVipCfg.cpweeklybuycount;
        }
        public void RevertManager()
        {
            ClearData();
        }
        #region 红点相关
        /// <summary>
        /// 查看了新的邀请列表
        /// </summary>
        public void RedPoint_LookNewReciveInviteList()
        {
            RedPoint_NewReciveInviteAction?.Invoke(false);
            EventManager.Dispatch(HotfixEventId.ReadServerRedPoint, RedPointId.RpCrossarenaCpteamNewInviteLeaf);
        }
        /// <summary>
        /// 查看了申请列表
        /// </summary>
        public void RedPoint_LookNewReciveJoinList()
        {
            RedPoint_NewReciveJoinAction?.Invoke(false);
            EventManager.Dispatch(HotfixEventId.ReadServerRedPoint, RedPointId.RpCrossarenaCpteamNewJoinLeaf);
        }
        /// <summary>
        /// 进入副本后，副本激活红点消失
        /// </summary>
        public void RedPoint_LookCopy()
        {
            RedPoint_CopyActiveAction?.Invoke(false);
        }
        /// <summary>
        /// 打开了自己的队伍界面
        /// </summary>
        public void RedPoint_LookSelfTeam()
        {
            RedPoint_CapterAgreeJoinTeamAction?.Invoke(false);
            RedPoint_TeamPlayerFullAction?.Invoke(false);
        }
        #endregion
    }
}