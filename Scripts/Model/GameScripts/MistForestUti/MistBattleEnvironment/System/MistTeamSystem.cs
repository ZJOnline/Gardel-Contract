using ETModel;
using ETModel.Proto;
using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GameClass
{
    public class MistTeamSystem : MistSystemBase
    {
        /// <summary> 当队伍列表信息发生变化时触发 </summary>
        public event Action OnTeamListInfoUpdated;
        /// <summary> 当收到入队请求时触发 </summary>
        public event Action OnReceiveNewJoinTeamRequest;
        /// <summary> 当收到队伍邀请时触发 </summary>
        public event Action OnReceivedJoinTeamInvation;


        /// <summary> 队长PlayerId(如果不在队伍中,返回0) </summary>
        public long LeaderPlayerId { get; private set; }
        /// <summary> 队伍成员 </summary>
        public List<long> TeamMember { get; private set; }
        /// <summary> 房间中队伍信息列表 </summary>
        public Dictionary<int, MistBriefTeamInfo> TeamListInfo { get; private set; }
        /// <summary> 收到的申请加入队伍请求 </summary>
        public Queue<SC_ApplyToMistTeamRet> ReceivedJoinTeamRequest { get; private set; }
        /// <summary> 收到的入队邀请 </summary>
        public Queue<SC_InviteJoinMistTeamRet> ReceivedJoinTeamInvition { get; private set; }


        /// <summary> 队伍ID(如果不在队伍中,返回0) </summary>

        private int mTeamId;
        public int TeamId
        {
            get { return mTeamId; }
            private set
            {
                EventManager.Dispatch(EventId.MistTeamIdChange, mTeamId, value);
                mTeamId = value;
            }
        }

        public bool IsInTeam => TeamId != 0;
        /// <summary> 指示本机玩家是否是队长 </summary>
        public bool IsSelfLeader => IsInTeam && LocalPlayer != null && LocalPlayer.PlayerId == LeaderPlayerId;


        private MistBattleEnvironment _env;
        /// <summary> 每个队友提供属性加成千分比 </summary>
        private int _attIncrease;
        private PlayerUnit LocalPlayer => _env.LocalPlayer;

        public MistTeamSystem(MistBattleEnvironment env) : base(env)
        {
            _env = env;
            _attIncrease = LogicConfigManager.Instance.GetExcelData<GameConfig>().ToList()[0].mistattincrease;

            TeamMember = new List<long>();
            TeamListInfo = new Dictionary<int, MistBriefTeamInfo>();
            ReceivedJoinTeamInvition = new Queue<SC_InviteJoinMistTeamRet>();
            ReceivedJoinTeamRequest = new Queue<SC_ApplyToMistTeamRet>();

            MessageDispatcher.AddListener(MessageId.SC_MistForestTeamInfo, OnReceiveMistForestTeamInfoHandle);
            MessageDispatcher.AddListener(MessageId.SC_UpdateMistTeamList, OnReceivedUpdateMistTeamList);
            MessageDispatcher.AddListener(MessageId.SC_ApplyToMistTeamRet, OnReceiveJoinTeamRequest);
            MessageDispatcher.AddListener(MessageId.SC_InviteJoinMistTeamRet, OnReceivedJoinTeamInvition);
        }

        protected override void OnDispose()
        {
            MessageDispatcher.RemoveListener(MessageId.SC_MistForestTeamInfo, OnReceiveMistForestTeamInfoHandle);
            MessageDispatcher.RemoveListener(MessageId.SC_UpdateMistTeamList, OnReceivedUpdateMistTeamList);
            MessageDispatcher.RemoveListener(MessageId.SC_ApplyToMistTeamRet, OnReceiveJoinTeamRequest);
            MessageDispatcher.RemoveListener(MessageId.SC_InviteJoinMistTeamRet, OnReceivedJoinTeamInvition);

            TeamMember.Clear();

            _env = null;
        }

        public bool IsTeamMate(long playerId)
        {
            return TeamMember.Contains(playerId);
        }

        /// <summary> 队伍加成百分比(0-100) </summary>
        public int TeamAttIncrease
        {
            get
            {
                if (IsInTeam && TeamMember.Count > 1)
                {
                    //从千分比转换为百分比表示
                    return _attIncrease * (TeamMember.Count - 1) / 10;
                }
                return 0;
            }
        }

        #region 发送协议
        private bool m_acceptInvite = true;
        /// <summary> 设置或获取是否接受邀请消息 </summary>
        public bool AcceptInvite
        {
            get { return m_acceptInvite; }
            set
            {
                m_acceptInvite = value;
                MessageSendHelper.Send(new CS_ChangeAcceptTeamInvite { AcceptFlag = value });
            }
        }

        /// <summary> 自动加入队伍 </summary>
        public void AutoJoinTeam()
        {
            if (IsInTeam) return;

            MessageSendHelper.SendById(MessageId.CS_MistForestJoinTeam);
        }

        /// <summary> 申请加入队伍 </summary>
        /// <param name="teamId"></param>
        public void JoinTeam(int teamId)
        {
            if (IsInTeam) return;

            CS_ApplyToMistTeam request = new CS_ApplyToMistTeam { TeamId = teamId };
            MessageSendHelper.Send(request);
        }

        /// <summary> 创建队伍 </summary>
        public void CreateTeam()
        {
            if (IsInTeam) return;

            MessageSendHelper.SendById(MessageId.CS_CreateMistTeam);
        }

        /// <summary> 离开当前队伍 </summary>
        public void LeaveTeam()
        {
            if (!IsInTeam) return;

            MessageSendHelper.SendById(MessageId.CS_MistForestExitTeam);
        }

        /// <summary> 发送入队邀请 </summary>
        public void SendInviteJoinTeam(BattlePlayerInfo m_dataContext)
        {
            if (IsSelfLeader)
            {
                MessageSendHelper.Send(new CS_InviteJoinMistTeam { TargetId = m_dataContext.PlayerId.ToString() });
            }
        }

        /// <summary>
        /// 向指定玩家Id所在队伍发送申请入队请求（如果该玩家不在队伍中,return false）
        /// </summary>
        /// <param name="idx"></param>
        public bool SendApplicationTeam(long idx)
        {
            string playerId = idx.ToString();

            foreach (var item in TeamListInfo)
            {
                foreach (var memberIdx in item.Value.MemberIds)
                {
                    if (memberIdx == playerId)
                    {
                        var teamId = item.Key;
                        JoinTeam(teamId);
                        return true;
                    }
                }
            }

            return false;
        }

        public void RefuseJoinTeamInvation(SC_InviteJoinMistTeamRet currentInvationInfo)
        {
            if (ReceivedJoinTeamInvition.Contains(currentInvationInfo))
            {
                MessageSendHelper.Send(new CS_ReplyInviteJoinTeam { InviterId = currentInvationInfo.InviterId, IsAgree = false, TeamId = currentInvationInfo.TeamId });

                ReceivedJoinTeamInvition.Dequeue();
            }
        }


        public void AcceptJoinTeamInvation(SC_InviteJoinMistTeamRet currentInvationInfo)
        {
            if (ReceivedJoinTeamInvition.Contains(currentInvationInfo))
            {
                MessageSendHelper.Send(new CS_ReplyInviteJoinTeam { InviterId = currentInvationInfo.InviterId, IsAgree = true, TeamId = currentInvationInfo.TeamId });

                ReceivedJoinTeamInvition.Dequeue();
            }
        }

        /// <summary> 拒绝入队 </summary>
        /// <param name="currentRequestInfo"></param>
        public void RefuseJoinTeam(SC_ApplyToMistTeamRet currentRequestInfo)
        {
            if (IsInTeam && LocalPlayer.PlayerId == LeaderPlayerId)
            {
                if (ReceivedJoinTeamRequest.Contains(currentRequestInfo))
                {
                    MessageSendHelper.Send(new CS_ReplyApplyToMistTeam
                    {
                        ApplicantId = currentRequestInfo.ApplicantId,
                        TeamId = TeamId,
                        IsAgree = false
                    });

                    ReceivedJoinTeamRequest.Dequeue();
                }
            }
        }
        /// <summary> 同意入队 </summary>
        public void AcceptJoinTeam(SC_ApplyToMistTeamRet currentRequestInfo)
        {
            if (IsInTeam && LocalPlayer.PlayerId == LeaderPlayerId)
            {
                if (ReceivedJoinTeamRequest.Contains(currentRequestInfo))
                {
                    MessageSendHelper.Send(new CS_ReplyApplyToMistTeam
                    {
                        ApplicantId = currentRequestInfo.ApplicantId,
                        TeamId = TeamId,
                        IsAgree = true
                    });

                    ReceivedJoinTeamRequest.Dequeue();
                }
            }
        }

        /// <summary> 踢出一个成员 </summary>
        public void KickoutTeammate(long memberId)
        {
            if (!IsInTeam) return;

            MessageSendHelper.Send(new CS_KickOutFromTeam { TargetId = memberId.ToString() });
        }
        #endregion

        #region 接收协议
        private void OnReceiveMistForestTeamInfoHandle(object obj)
        {
            if (obj is SC_MistForestTeamInfo teamInfoMsg)
            {
                UpdateMyTeamInfo(teamInfoMsg.TeamInfo);
            }
        }

        private void OnReceivedUpdateMistTeamList(object obj)
        {
            if (obj is SC_UpdateMistTeamList teamList)
            {
                if (teamList.NeedClear)
                    TeamListInfo.Clear();

                UpdateTeamListInfo(teamList.TeamList);
            }
        }

        void OnReceiveJoinTeamRequest(object obj)
        {
            if (obj is SC_ApplyToMistTeamRet request)
            {
                foreach (var existRequest in ReceivedJoinTeamRequest.ToList())
                {
                    if (existRequest.ApplicantId == request.ApplicantId)
                        return;
                }

                ReceivedJoinTeamRequest.Enqueue(request);
                OnReceiveNewJoinTeamRequest?.Invoke();
            }
        }

        void OnReceivedJoinTeamInvition(object obj)
        {
            if (obj is SC_InviteJoinMistTeamRet Invation)
            {
                foreach (var existInvition in ReceivedJoinTeamInvition.ToList())
                {
                    if (existInvition.InviterId == Invation.InviterId)
                        return;
                }
                ReceivedJoinTeamInvition.Enqueue(Invation);
                OnReceivedJoinTeamInvation?.Invoke();
            }
        }
        #endregion


        public void UpdateMyTeamInfo(MistTeamInfo mistTeamInfo)
        {
            if (mistTeamInfo != null)
            {
                TeamMember.Clear();

                long.TryParse(mistTeamInfo.LeaderIdx, out long temp);
                LeaderPlayerId = temp;
                var newTeamId = mistTeamInfo.TeamId;
                TeamId = newTeamId;
                foreach (var teamInfo in mistTeamInfo.TeamMember)
                {
                    if (long.TryParse(teamInfo.Id, out long playerId))
                    {
                        TeamMember.Add(playerId);
                    }
                }

                EventManager.Dispatch(EventId.OnMistLocalPlayerTeamInfoChanged, mistTeamInfo);
                UpdateJoinTeamRequestData();

                _env.UpdateVisionTargets();

                if (IsInTeam)
                    ReceivedJoinTeamInvition.Clear();
                if (!IsSelfLeader)
                    ReceivedJoinTeamRequest.Clear();
            }
        }

        //添加和更新队伍列表信息
        public void UpdateTeamListInfo(IEnumerable<MistBriefTeamInfo> teamList)
        {
            foreach (var teamInfo in teamList)
            {
                if (TeamListInfo.ContainsKey(teamInfo.TeamId))
                {
                    if (teamInfo.MemberIds.Count > 0)
                        TeamListInfo[teamInfo.TeamId] = teamInfo;
                    else //如果TeamMemberCount==0,移除这个队伍
                        TeamListInfo.Remove(teamInfo.TeamId);
                }
                else if (teamInfo.MemberIds.Count > 0)
                    TeamListInfo.Add(teamInfo.TeamId, teamInfo);
            }

            OnTeamListInfoUpdated?.Invoke();
        }

        //管理入队申请,队伍邀请数据
        private void UpdateJoinTeamRequestData()
        {
            if (ReceivedJoinTeamRequest.Count > 0)
            {
                //如果不在队伍中,或者不是队长,移除所有入队申请
                if (!IsInTeam || LeaderPlayerId != _env.LocalPlayer.PlayerId)
                    ReceivedJoinTeamRequest.Clear();
            }
            if (ReceivedJoinTeamInvition.Count > 0)
            {
                //如果已经在队伍中,移除所有队伍邀请
                if (IsInTeam)
                    ReceivedJoinTeamInvition.Clear();
            }
        }
    }
}

