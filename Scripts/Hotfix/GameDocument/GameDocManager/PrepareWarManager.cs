using ETHotfix.PetUtils;
using ETHotfix.Proto;
using ETModel;
using Excel;
using ExcelModelBase;
using Google.Protobuf.Collections;
using System.Collections.Generic;
using System.Linq;
using FightLogic_Hotfix.Scripts.Core.Config;
using UnityEngine;

namespace ETHotfix.GameManager
{

    public class PrepareSkillSlot
    {
        public int SlotId;
        private int m_skillId;
        public int SkillId
        {
            get { return m_skillId; }
            set
            {
                if (value == m_skillId)
                {
                    return;
                }
                m_skillId = value;
                EventManager.Dispatch(HotfixEventId.OnPrepareSkillIdChanged, this);
            }
        }
        public List<PrepareSkillSlot> allSkillSlot;

        public PrepareSkillSlot(int slotId, int skillId, List<PrepareSkillSlot> skillSlots)
        {
            SlotId = slotId;
            SkillId = skillId;
            allSkillSlot = skillSlots;
        }
    }

    public enum PrepareStateEnum
    {
        Standby = 0,
        InPrepare,
    }

    public class PrepareWarManager : GameDocManagerBase
    {
        public event System.Action ChangeTeamOrderAction;

        public delegate void OnPrepareWarUpdateHandle(TeamTypeEnum typeEnum);
        public event OnPrepareWarUpdateHandle OnPrepareWarUpdate;

        public delegate void OnPrepareWarTeamNumUpdateHandle(TeamNumEnum typeEnum);
        public event OnPrepareWarTeamNumUpdateHandle OnPrepareWarTeamNumUpdate;

        public delegate void OnPrepareWarTeamInfoUpdateHandle();
        public event OnPrepareWarTeamInfoUpdateHandle OnPrepareWarTeamInfoUpdate;

        public delegate void OnPrepareSelectUpdateHandle();
        public event OnPrepareSelectUpdateHandle OnPrepareSelectWarUpdate;


        public delegate void OnPrepareWarAddUpdateHandle();
        public event OnPrepareWarAddUpdateHandle OnPrepareWarAddUpdate;

        public event System.Action CoupTeamLvlUpdate;

        /// <summary>队伍信息</summary>
        private List<TeamInfo> teamInfos;

        /// <summary>
        /// 主线队伍
        /// </summary>
        public List<TeamInfo> TeamInfos
        {
            get
            {
                if (TempMainTeam.Count == 0)
                {
                    var teamNumEnums = GameDocument.Instance.PrepareWarManager.GetTeamNumbersByTeamType(TeamTypeEnum.TteCommon);
                    foreach (var item in teamNumEnums)
                    {
                        if (AllTeams.ContainsKey(item))
                        {
                            TempMainTeam.Add(AllTeams[item]);
                        }
                    }
                }
                return TempMainTeam;
            }
        }

        List<TeamInfo> TempMainTeam = new List<TeamInfo>();

        /// <summary> 队伍已解锁位置数量 </summary>
        private int unlockPosition;
        public int UnlockPosition { get => unlockPosition; }
        /// <summary> 玩家所有技能 </summary>
        public MultiKeyDictionary<Playerskill> AllSkillConfig { get; private set; }

        public MultiKeyDictionary<TeamPosition> AllTeamPositionConfig { get; private set; }
        public MultiKeyDictionary<AllTeamConfig> AllTeamConfigs { get; private set; }
        public MultiKeyDictionary<TeamNumberConfig> TeamNumberConfigs { get; private set; }
        public MultiKeyDictionary<BattleSubTypeConfig> BattleSubTypeConfig { get; private set; }
        public Dictionary<int, int> TeamNumTypeDic { get; private set; }

        public List<PetInfo> HelpPetInfos { set; get; }
        /// <summary> 当前选中队伍配置索引 </summary>
        public int Selection
        {
            get { return selection; }
            set
            {
                selection = value;
                SelectTeamId();
            }
        }
        private int selection;

        /// <summary>
        /// 矿区使用的队伍下标
        /// </summary>
        public int UsedMineTeamIndex
        {
            get { return usedMineTeamIndex; }
            set
            {
                usedMineTeamIndex = value;
                SelectMineTeamId();
            }
        }
        private int usedMineTeamIndex;

        public int BuyTeamCount;

        //勇气试炼队伍信息
        private TeamInfo braveChallengeTeamInfo;
        public TeamInfo BraveChallengeTeamInfo { get => braveChallengeTeamInfo; }
        //矿区队伍信息
        private List<TeamInfo> miningAreaTeamInfos;
        public List<TeamInfo> MiningAreaTeamInfos { get => miningAreaTeamInfos; }
        //队伍帮助信息
        private TeamInfo helpTeamInfo;
        /// <summary> 矿区好友助阵队伍信息 </summary>
        public TeamInfo HelpTeamInfo { get => helpTeamInfo; }
        private TeamInfo patrolTeamInfo;
        public TeamInfo PatrolTeamInfo { get => patrolTeamInfo; }

        //竞技场队伍信息
        private List<TeamInfo> arenaTeamInfos;
        public List<TeamInfo> ArenaTeamInfos
        {
            get => arenaTeamInfos;
            set
            {
                arenaTeamInfos = value;
                SetArenaTeams();
            }
        }
        /// <summary>
        /// 竞技场攻击队伍
        /// </summary>
        public List<TeamInfo> ArenaAttackTeams { get => arenaAttackTeams; set => arenaAttackTeams = value; }
        private List<TeamInfo> arenaAttackTeams = new List<TeamInfo>();
        /// <summary>
        /// 竞技场防守队伍
        /// </summary>
        public List<TeamInfo> ArenaDefendTeams { get => arenaDefendTeams; set => arenaDefendTeams = value; }
        private List<TeamInfo> arenaDefendTeams = new List<TeamInfo>();

        //boss战队队伍信息
        private TeamInfo bossBattleTeamInfo;
        public TeamInfo BossBattleTeamInfo { get => bossBattleTeamInfo; }

        private TeamInfo foreignInvasionTeamInfo;
        public TeamInfo ForeignInvasionTeamInfo { get => foreignInvasionTeamInfo; }
        //迷雾森林队伍信息
        private TeamInfo mistBattleTeamInfo;
        public TeamInfo MistBattleTeamInfo => mistBattleTeamInfo;

        public TeamInfo GloryRoadTeamInfo { private set; get; }
        private TeamInfo matchArenaTeamInfo;
        public TeamInfo TrainingTeamInfo { private set; get; }
        private TeamInfo matchArenaLTTeam;
        private TeamInfo matchArenaNormal;
        private TeamInfo matchArenaRank;
        //魔法王座编队
        public TeamInfo MagicTeamInfo { get; private set; }
        //悬赏编队
        public TeamInfo OfferRewardTeamInfo { get; private set; }
        //切磋编队(初始使用擂台赛队伍)
        public TeamInfo CompareFightTeamInfo { get; private set; }
        public Dictionary<TeamNumEnum, TeamInfo> AllTeams { get => allTeams; }
        private Dictionary<TeamNumEnum, TeamInfo> allTeams = new Dictionary<TeamNumEnum, TeamInfo>();
        public List<int> UnLockPos;
        #region 小队编号，小队类型，小队战斗类型 3者的对应关系（根据配置显示）
        private Dictionary<TeamNumEnum, TeamTypeEnum> teamNum_TeamTypeDic = new Dictionary<TeamNumEnum, TeamTypeEnum>();
        private Dictionary<TeamTypeEnum, List<TeamNumEnum>> teamType_TeamNumberListDic = new Dictionary<TeamTypeEnum, List<TeamNumEnum>>();
        private Dictionary<BattleSubTypeEnum, TeamTypeEnum> battleSubTypeEnum_TeamTypeDic = new Dictionary<BattleSubTypeEnum, TeamTypeEnum>();

        #endregion

        /// <summary>
        /// 魔晶编队历史最高等级
        /// </summary>
        public int CoupRecordMaxLvl { get; private set; }

        protected override void OnInit()
        {
            teamInfos = new List<TeamInfo>();
            AllSkillConfig = GameDoc.ExcelLoader.GetExcelData<Playerskill>();
            AllTeamPositionConfig = GameDoc.ExcelLoader.GetExcelData<TeamPosition>();
            AllTeamConfigs = GameDoc.ExcelLoader.GetExcelData<AllTeamConfig>();
            TeamNumberConfigs = GameDoc.ExcelLoader.GetExcelData<TeamNumberConfig>();
            BattleSubTypeConfig = GameDocument.Instance.ExcelLoader.GetExcelData<BattleSubTypeConfig>();
            UnLockPos = new List<int>();
            arenaAttackTeams = new List<TeamInfo>();
            arenaDefendTeams = new List<TeamInfo>();
            InitTeamNumberConfig();
        }
        void InitTeamNumberConfig()
        {
            teamNum_TeamTypeDic.Clear();
            foreach (TeamNumberConfig it in TeamNumberConfigs)
            {
                TeamTypeEnum teamType = (TeamTypeEnum)it.teamtypenum;
                TeamNumEnum teamNumber = (TeamNumEnum)it.teamnum;
                teamNum_TeamTypeDic.Add(teamNumber, teamType);
                if (!teamType_TeamNumberListDic.ContainsKey(teamType))
                {
                    teamType_TeamNumberListDic.Add(teamType, new List<TeamNumEnum>());
                }
                teamType_TeamNumberListDic[teamType].Add(teamNumber);
                foreach (int battleSub in it.battlesubtypeenum)
                {
                    BattleSubTypeEnum subType = (BattleSubTypeEnum)(battleSub);
                    if (!battleSubTypeEnum_TeamTypeDic.ContainsKey(subType))
                    {
                        battleSubTypeEnum_TeamTypeDic[subType] = (TeamTypeEnum)it.teamtypenum;
                    }
                }
            }
        }
        public Playerskill FindSkillConfigById(int skill)
        {
            return AllSkillConfig["Id"][skill];
        }
        public TeamPosition FindTeamPositionConfigById(int pos)
        {
            return AllTeamPositionConfig["positionId"][pos];
        }
        public AllTeamConfig FindTeamConfigByType(int type)
        {
            return AllTeamConfigs["TeamType"][type];
        }
        public string FindTeamNumberNameByTeamNumber(int teamNumber)
        {
            TeamNumberConfig config = TeamNumberConfigs["teamnum"][teamNumber];
            if (config == null)
            {
                //UnityEngine.Debug.LogError($"not find teamNumber {teamNumber} in TeamNumberConfig");
                return string.Empty;
            }
            int name = config.teamname;
            return GameDoc.StrLib[name];
        }
        public BattleSubTypeConfig FindBattleSubTypeConfig(int type)
        {
            return BattleSubTypeConfig["Id"][type];
        }
        public override void Reset()
        {
            teamInfos.Clear();
            UnLockPos.Clear();
            arenaAttackTeams.Clear();
            arenaDefendTeams.Clear();
            allTeams.Clear();
            usedMineTeamIndex = 0;
            BuyTeamCount = 0;
            selection = 0;
            unlockPosition = 0;
            braveChallengeTeamInfo = null;
            miningAreaTeamInfos?.Clear();
            helpTeamInfo = null;
            patrolTeamInfo = null;
            arenaTeamInfos = null;
            bossBattleTeamInfo = null;
            foreignInvasionTeamInfo = null;
            mistBattleTeamInfo = null;
            jumpBattleDic = null;
            battleWinDic = null;
            matchArenaTeamInfo = null;
            TrainingTeamInfo = null;
            matchArenaLTTeam = null;
            matchArenaNormal = null;
            matchArenaRank = null;
            MagicTeamInfo = null;
            OfferRewardTeamInfo = null;
            CompareFightTeamInfo = null;
        }


        public async ETTask GetTeamInfo()
        {
            var response = await MessageSendHelper.CsClaimteamsinfo(new CS_ClaimTeamsInfo());

        }

        ///// <summary>
        ///// 设置
        ///// </summary>
        ///// <param name="sPetIdx"></param>
        ///// <param name="petPosition"></param>
        ///// <param name="teamNum"></param>
        //public async void SetPet(string sPetIdx, TeamPetPositionEnum petPosition, TeamNumEnum teamNum)
        //{
        //    //var target = new PetPosition() { PetPosition_ = petPosition, TeamNum = teamNum };
        //    //var response = await MessageSendHelper.CsSetteampet(new CS_SetTeamPet() { PetIdx = sPetIdx, Target = target });
        //    //if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
        //    //{
        //    //    TipsView.ShowTipsView(response.RetCode.RetCode_);
        //    //}
        //}

        ///// <summary>
        ///// 移除
        ///// </summary>
        ///// <param name="petPosition"></param>
        ///// <param name="teamNum"></param>
        //public void RemovePet(TeamPetPositionEnum petPosition, TeamNumEnum teamNum)
        //{
        //    var target = new PetPosition() { PetPosition_ = petPosition, TeamNum = teamNum };
        //    MessageSendHelper.Send(new CS_RemoveTeamPet() { Target = target });

        //}

        ///// <summary>
        ///// 更换位置
        ///// </summary>
        ///// <param name="teamNum"></param>
        ///// <param name="pos1"></param>
        ///// <param name="pos2"></param>
        //public void ExchangePet(TeamNumEnum teamNum, TeamPetPositionEnum pos1, TeamPetPositionEnum pos2)
        //{

        //    MessageSendHelper.Send(new CS_ExchangeTeamPet() { TeamNum = teamNum, Position1 = pos1, Position2 = pos2 });

        //}

        public async void ChangeTeamName(string name, TeamNumEnum teamNum)
        {
            //MessageSendHelper.Send(new CS_ChangeTeamName() { ChangeName = name, TeamNum = teamNum });
            var response = await MessageSendHelper.CsChangeteamname(new CS_ChangeTeamName() { ChangeName = name, TeamNum = teamNum });
            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }
        /// <summary>
        /// 解锁位置
        /// </summary>
        public async void BuyTeam()
        {
            //MessageSendHelper.SendById(MessageId.CS_BuyTeam);
            var response = await MessageSendHelper.CsBuyteam(new CS_BuyTeam());
            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
            else
            {
                OnPrepareWarAddUpdate?.Invoke();
            }
        }

        /// <summary>
        /// 设置玩家技能
        /// </summary>
        /// <param name="skillid"></param>
        /// <param name="teamSkill"></param>
        /// <param name="team"></param>
        //public void SetPlayerSkill(int skillid, TeamSkillPositionEnum teamSkill, TeamNumEnum team)
        //{
        //    var skillPos = new SkillPosition() { SkillPosition_ = teamSkill, TeamNum = team };
        //    MessageSendHelper.Send(new CS_SetTeamSkill() { SkillCfgId = skillid, SkillPosition = skillPos });
        //}

        public async void SelectTeamId()
        {
            var mainTeamInfo = TeamInfos;
            if (selection < mainTeamInfo.Count)
            {
                var response = await MessageSendHelper.CsChangeusedteam(new CS_ChangeUsedTeam() { UsedTeam = mainTeamInfo[selection].TeamNum });
                if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
                {
                    TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                }
                else
                {
                    OnPrepareSelectWarUpdate?.Invoke();
                }
            }
        }

        public async void SelectMineTeamId()
        {
            if (usedMineTeamIndex < miningAreaTeamInfos.Count)
            {
                var response = await MessageSendHelper.CsChangeusedteam(new CS_ChangeUsedTeam() { UsedTeam = miningAreaTeamInfos[usedMineTeamIndex].TeamNum });
                if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
                {
                    TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                }
                else
                {
                    OnPrepareSelectWarUpdate?.Invoke();
                }
            }
        }
        public async ETTask SetTeamInfoPet(TeamNumEnum teamNum, RepeatedField<PositionPetMap> petMap, RepeatedField<SkillMap> SkillMap, bool resend = false)
        {
            if (teamNum == TeamNumEnum.TneFestivalBoss1) {
                SkillMap.Clear();
            }
            var response = await MessageSendHelper.CsUpdateteam(new CS_UpdateTeam() { TeamNum = teamNum, Maps = petMap, SkillMap = SkillMap }, 1, resend);
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[174]);
                EventManager.Dispatch(HotfixEventId.TeamConfigSaved);
                AudioManager.PlaySound(92);
                var typeEnum = GetTeamTypeByTeamNumer(teamNum);
                OnPrepareWarUpdate?.Invoke(typeEnum);
                OnPrepareWarTeamNumUpdate?.Invoke(teamNum);
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }
        public async void ChangeTeamOrder(TeamNumEnum teamNum1, TeamNumEnum teamNum2)
        {
            var response = await MessageSendHelper.CsChangeteamorder(new CS_ChangeTeamOrder() { First = teamNum1, Seconed = teamNum2 });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                if ((teamNum1 >= TeamNumEnum.TneArenaAttack1 && teamNum1 <= TeamNumEnum.TneArenaAttack3) && (teamNum1 >= TeamNumEnum.TneArenaAttack1 && teamNum1 <= TeamNumEnum.TneArenaAttack3))
                {
                    //TeamInfo teamInfo1 = null;
                    //TeamInfo teamInfo2 = null;
                    //foreach (var it in arenaAttackTeams)
                    //{
                    //    if (it.TeamNum == teamNum1)
                    //    {
                    //        teamInfo1 = it;
                    //    }
                    //    else if (it.TeamNum == teamNum2)
                    //    {
                    //        teamInfo2 = it;
                    //    }
                    //}
                    //if (teamInfo1 != null && teamInfo2 != null)
                    //{
                    //    teamInfo1.TeamNum = teamNum2;
                    //    teamInfo2.TeamNum = teamNum1;
                    //}
                    //ChangeTeamOrderAction?.Invoke();
                }

            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);

            }
        }


        /// <summary>
        /// 队伍信息
        /// </summary>
        /// <param name="response"></param>
        [MessageHandler(MessageId.SC_TeamsInfo)]
        private void scTeamsInfo(SC_TeamsInfo response)
        {
            if (response != null)
            {
                TempMainTeam.Clear();
                selection = 0;
                teamInfos = response.TeamsInfo.ToList();

                if (unlockPosition > 0 && unlockPosition < response.UnlockPosition)
                {
                    UnLockPos.Clear();
                    for (int i = unlockPosition + 1; i <= response.UnlockPosition; i++)
                    {
                        UnLockPos.Add(i);
                    }
                }
                unlockPosition = response.UnlockPosition;
                BuyTeamCount = response.BuyTeamsCount;
                foreach (var teaminfo in teamInfos)
                {
                    foreach (var item in teaminfo.PetMap)
                    {
                        var petInfo = GameDoc.PetViewManager.FindPetInfoByIdx(item.PetIdx);
                        if (petInfo != null)
                        {
                            petInfo.SetPrepareState((int)teaminfo.TeamNum, PrepareStateEnum.InPrepare);
                        }
                    }
                }
                braveChallengeTeamInfo = response.CourgeTeam;
                foreach (var item in braveChallengeTeamInfo.PetMap)
                {
                    var petInfo = GameDoc.PetViewManager.FindPetInfoByIdx(item.PetIdx);
                    if (petInfo != null)
                    {
                        petInfo.SetPrepareState((int)braveChallengeTeamInfo.TeamNum, PrepareStateEnum.InPrepare);
                    }
                }
                miningAreaTeamInfos = response.MineTeams.ToList();
                var TeamIndex = 0;
                foreach (var teaminfo in miningAreaTeamInfos)
                {
                    foreach (var item in teaminfo.PetMap)
                    {
                        var petInfo = GameDoc.PetViewManager.FindPetInfoByIdx(item.PetIdx);
                        if (petInfo != null)
                        {
                            petInfo.SetPrepareState((int)teaminfo.TeamNum, PrepareStateEnum.InPrepare);
                        }
                    }
                    if (teaminfo.TeamNum == response.NowUsedMineTeam)
                    {
                        usedMineTeamIndex = TeamIndex;
                    }
                    TeamIndex++;
                }

                helpTeamInfo = response.FriendHelp;
                foreach (var item in helpTeamInfo.PetMap)
                {
                    var petInfo = GameDoc.PetViewManager.FindPetInfoByIdx(item.PetIdx);
                    if (petInfo != null)
                    {
                        petInfo.SetPrepareState((int)helpTeamInfo.TeamNum, PrepareStateEnum.InPrepare);
                    }
                }

                patrolTeamInfo = response.PatrolTeam;
                ArenaTeamInfos = response.ArenaTeam.ToList();
                bossBattleTeamInfo = response.BossTeam;
                foreignInvasionTeamInfo = response.ForeignInvasionTeam;
                mistBattleTeamInfo = response.MistTeam;
                GloryRoadTeamInfo = response.GloryRoadTeam;
                matchArenaTeamInfo = response.MatchArenaTeam;
                TrainingTeamInfo = response.TrainingTeam;
                matchArenaLTTeam = response.MatchArenaLTTeam;
                matchArenaNormal = response.MatchArenaNormal;
                matchArenaRank = response.MatchArenaRank;
                MagicTeamInfo = response.MagicThronTeam;
                OfferRewardTeamInfo = response.OfferRewardTeam;
                //切磋队伍初始使用擂台赛队伍
                CompareFightTeamInfo = new TeamInfo()
                {
                    TeamNum = TeamNumEnum.TneQiecuo,
                    TeamName = "",
                    PetMap = new RepeatedField<PetMap>() { response.MatchArenaLTTeam.PetMap },
                    LinkSkillId1 = response.MatchArenaLTTeam.LinkSkillId1,
                    LinkSkillId2 = response.MatchArenaLTTeam.LinkSkillId2,
                    IsLock = response.MatchArenaLTTeam.IsLock
                };
                InitAllTeams(response);

                for (int i = 0; i < TeamInfos.Count; i++)
                {
                    if (TeamInfos[i] != null && response.NowUsedTeam == TeamInfos[i].TeamNum)
                    {
                        selection = i;
                        break;
                    }
                }

            }
            OnPrepareWarTeamInfoUpdate?.Invoke();

        }
        /// <summary>
        /// 初始化所有队伍
        /// </summary>
        void InitAllTeams(SC_TeamsInfo response)
        {
            allTeams.Clear();
            AddTeamInfo(teamInfos);
            AddTeamInfo(braveChallengeTeamInfo);
            AddTeamInfo(miningAreaTeamInfos);
            AddTeamInfo(patrolTeamInfo);
            AddTeamInfo(ArenaTeamInfos);
            AddTeamInfo(bossBattleTeamInfo);
            AddTeamInfo(mistBattleTeamInfo);
            AddTeamInfo(foreignInvasionTeamInfo);
            AddTeamInfo(GloryRoadTeamInfo);
            AddTeamInfo(helpTeamInfo);
            AddTeamInfo(matchArenaTeamInfo);
            AddTeamInfo(TrainingTeamInfo);
            AddTeamInfo(matchArenaLTTeam);
            AddTeamInfo(matchArenaNormal);
            AddTeamInfo(matchArenaRank);
            AddTeamInfo(MagicTeamInfo);
            AddTeamInfo(OfferRewardTeamInfo);
            AddTeamInfo(CompareFightTeamInfo);
            AddTeamInfo(response.CrazyDuelTeam);
            AddTeamInfo(response.CpTeam);
            AddTeamInfo(response.TopPlayTeam);
            //var aaa = new TeamInfo() { TeamNum = TeamNumEnum.TneEpisode1, PetMap = new RepeatedField<PetMap>() };
            //AddTeamInfo(aaa);
        }

        private void AddTeamInfo(List<TeamInfo> infos)
        {
            if (infos == null)
            {
                return;
            }
            foreach (var it in infos)
            {
                AddTeamInfo(it);
            }
        }

        private void AddTeamInfo(TeamInfo info)
        {
            if (info == null)
            {
                return;
            }

            allTeams.Add(info.TeamNum, info);
        }

        void SetArenaTeams()
        {
            arenaAttackTeams.Clear();
            arenaDefendTeams.Clear();
            foreach (TeamInfo it in arenaTeamInfos)
            {
                if (it.TeamNum == TeamNumEnum.TneArenaAttack1 || it.TeamNum == TeamNumEnum.TneArenaAttack2 || it.TeamNum == TeamNumEnum.TneArenaAttack3)
                {
                    arenaAttackTeams.Add(it);

                }
                if (it.TeamNum == TeamNumEnum.TneArenaDefense1 || it.TeamNum == TeamNumEnum.TneArenaDefense2 || it.TeamNum == TeamNumEnum.TneArenaDefense3)
                {
                    arenaDefendTeams.Add(it);
                }
                foreach (var item in it.PetMap)
                {
                    var petInfo = GameDoc.PetViewManager.FindPetInfoByIdx(item.PetIdx);
                    if (petInfo != null)
                    {
                        petInfo.SetPrepareState((int)it.TeamNum, PrepareStateEnum.InPrepare);
                    }
                }
            }
        }
        /// <summary>
        /// 根据类型获取竞技场已经解锁的队伍
        /// </summary>
        /// <param name="isAttackTeam">是否是攻击队伍</param>
        /// <returns></returns>
        public List<TeamInfo> GetUnlockArenaTeams(ArenaTeamEnum arenaTeam)
        {
            List<TeamInfo> teamInfos = new List<TeamInfo>();
            List<TeamInfo> currentTeams = null;
            switch (arenaTeam)
            {
                case ArenaTeamEnum.Attack:
                    currentTeams = arenaAttackTeams;
                    break;
                case ArenaTeamEnum.Defend:
                    currentTeams = arenaDefendTeams;
                    break;
            }
            foreach (var it in currentTeams)
            {
                if (GameDoc.ArenaManager.IsTeamNumberUnLock(it.TeamNum))
                {
                    teamInfos.Add(it);
                }
            }
            return teamInfos;
        }
        /// <summary>
        /// 刷新队伍
        /// </summary>
        /// <param name="response"></param>
        [MessageHandler(MessageId.SC_RefreashTeam)]
        private void scRefreashTeam(SC_RefreashTeam response)
        {
            if (response != null)
            {
                if (response.TeamInfo != null)
                {
                    switch (response.TeamType)
                    {
                        case TeamTypeEnum.TteCommon:
                            {
                                foreach (var item in teamInfos)
                                {
                                    if (item.TeamNum == response.TeamInfo.TeamNum)
                                    {
                                        SetPrepareState(item, response.TeamInfo);
                                        break;
                                    }
                                }
                            }
                            break;
                        case TeamTypeEnum.TteMine:
                            {
                                foreach (var item in miningAreaTeamInfos)
                                {
                                    if (item.TeamNum == response.TeamInfo.TeamNum)
                                    {
                                        SetPrepareState(item, response.TeamInfo);
                                        break;
                                    }
                                }
                            }
                            break;
                        case TeamTypeEnum.TteArena:
                            {
                                foreach (var item in ArenaTeamInfos)
                                {
                                    if (item.TeamNum == response.TeamInfo.TeamNum)
                                    {
                                        SetPrepareState(item, response.TeamInfo);
                                        break;
                                    }
                                }
                            }
                            break;
                        default:
                            {
                                var teamInfo = GetInfoByTeamNum(response.TeamInfo.TeamNum);
                                if (teamInfo == null)
                                    return;
                                SetPrepareState(teamInfo, response.TeamInfo);
                            }
                            break;
                    }
                }

                if (unlockPosition > 0 && unlockPosition < response.UnlockPosition)
                {
                    UnLockPos.Clear();
                    for (int i = unlockPosition + 1; i <= response.UnlockPosition; i++)
                    {
                        UnLockPos.Add(i);
                    }
                }
                unlockPosition = response.UnlockPosition;
            }
            OnPrepareWarUpdate?.Invoke(response.TeamType);
            OnPrepareWarTeamNumUpdate?.Invoke(response.TeamInfo.TeamNum);
        }

        private void SetPrepareState(TeamInfo oldInfo, TeamInfo newInfo)
        {
            if (oldInfo != null && newInfo != null)
            {
                foreach (var pet in oldInfo.PetMap)
                {
                    var petInfo = GameDoc.PetViewManager.FindPetInfoByIdx(pet.PetIdx);
                    if (petInfo != null)
                    {
                        petInfo.SetPrepareState((int)oldInfo.TeamNum, PrepareStateEnum.Standby);
                    }
                }
                oldInfo.TeamName = newInfo.TeamName;
                oldInfo.PetMap = newInfo.PetMap;
                oldInfo.LinkSkillId1 = newInfo.LinkSkillId1;
                oldInfo.LinkSkillId2 = newInfo.LinkSkillId2;
                oldInfo.IsLock = newInfo.IsLock;
                //以上阵
                foreach (var pet in oldInfo.PetMap)
                {
                    var petInfo = GameDoc.PetViewManager.FindPetInfoByIdx(pet.PetIdx);
                    if (petInfo != null)
                    {
                        petInfo.SetPrepareState((int)oldInfo.TeamNum, PrepareStateEnum.InPrepare);
                    }
                }
            }
        }
        /// <summary>
        /// 获得最强战力的队伍
        /// </summary>
        /// <returns></returns>
        public TeamInfo GetBestFightTeam()
        {
            var or = TeamInfos.OrderByDescending<TeamInfo, long>((it) =>
                {
                    long fightNumber = 0;
                    foreach (PetMap petmap in it.PetMap)
                    {
                        if (petmap != null)
                        {
                            PetInfo petInfo = GameDoc.PetViewManager.FindPetInfoByIdx(petmap.PetIdx);
                            fightNumber += petInfo != null ? petInfo.Ability : 0;
                        }
                    }
                    return fightNumber;
                });
            return or.First();
        }
        public async ETTask SaveBestFightTeamInfoByMainLine(TeamNumEnum teamNum)
        {
            TeamInfo teamInfo = GetBestFightTeam();
            RepeatedField<PositionPetMap> petMap = new RepeatedField<PositionPetMap>();
            for (int i = 0; i < teamInfo.PetMap.Count; i++)
            {
                petMap.Add(new PositionPetMap() { Position = (TeamPetPositionEnum)teamInfo.PetMap[i].Position, PetIdx = teamInfo.PetMap[i].PetIdx });
            }
            RepeatedField<SkillMap> SkillMap = new RepeatedField<SkillMap>();
            if (teamNum != TeamNumEnum.TneFestivalBoss1)//节日boss不需要技能
            {
                if (teamInfo.LinkSkillId1 > 0)
                {
                    SkillMap.Add(new Proto.SkillMap() { SkillCfgId = teamInfo.LinkSkillId1, SkillPosition = TeamSkillPositionEnum.TspePosition1 });
                }
                if (teamInfo.LinkSkillId2 > 0)
                {
                    SkillMap.Add(new Proto.SkillMap() { SkillCfgId = teamInfo.LinkSkillId2, SkillPosition = TeamSkillPositionEnum.TspePosition2 });
                }
            }
            await GameDocument.Instance.PrepareWarManager.SetTeamInfoPet(teamNum, petMap, SkillMap);
        }
        /// <summary>
        /// 通过战力编队
        /// </summary>
        /// <param name="teamNum"></param>
        /// <returns></returns>
        public async ETTask SaveBestFightTeamInfoByFight(TeamTypeEnum prepareViewEnum, List<TeamInfo> teamInfos)
        {
            var list = GameDocument.Instance.PetViewManager.GetBestFightPets();

            bool isNeedSaveSkill = true;
            Dictionary<int, int> arenaTeamCfg = GameDocument.Instance.ArenaManager.GetSelfTeamCfg();
            List<TeamInfo> mineTeamInfos = new List<TeamInfo>();
            if (prepareViewEnum == TeamTypeEnum.TteMine)
            {
                foreach (var team in MiningAreaTeamInfos)
                {
                    foreach (var s in teamInfos)
                    {
                        if (s.TeamNum != team.TeamNum)
                        {
                            mineTeamInfos.Add(team);
                        }
                    }
                }
            }
            int index = 0;
            List<string> pets = new List<string>();
            foreach (var it in teamInfos)//先卸下所有队伍
            {
                switch (prepareViewEnum)
                {
                    case TeamTypeEnum.TteArena://竞技场
                        isNeedSaveSkill = false;
                        if (!arenaTeamCfg.ContainsKey((int)it.TeamNum))//该段位没有该编队时，不需要请求协议
                        {
                            continue;
                        }
                        break;
                    case TeamTypeEnum.TteFestivalBoss:
                        isNeedSaveSkill = false;
                        break;
                }
                SaveTeamPets(it, pets, isNeedSaveSkill);
            }
            foreach (var it in teamInfos)
            {
                switch (prepareViewEnum)
                {
                    case TeamTypeEnum.TteArena://竞技场
                        isNeedSaveSkill = false;
                        break;
                    case TeamTypeEnum.TteFestivalBoss:
                        isNeedSaveSkill = false;
                        break;
                }
                pets.Clear();
                if (index >= list.Count)
                {
                    //await SaveTeamPets(it, pets, isNeedSaveSkill);
                    break;
                }


                int count = GameDocument.Instance.PrepareWarManager.UnlockPosition;
                switch (prepareViewEnum)
                {
                    case TeamTypeEnum.TteArena://竞技场

                        if (arenaTeamCfg.ContainsKey((int)it.TeamNum))
                        {
                            count = UnityEngine.Mathf.Min(UnlockPosition, GameDocument.Instance.ArenaManager.GetSelfTeamCfg()[(int)it.TeamNum]);
                        }
                        else//该段位没有该编队时
                        {
                            count = 0;
                        }
                        break;
                    case TeamTypeEnum.TteMine:
                        break;
                }
                int offset = 0;
                for (int i = 0; i < count + offset; i++)
                {
                    if (i + index >= list.Count)
                        break;
                    string petIdx = list[i + index].insId;
                    if (prepareViewEnum == TeamTypeEnum.TteMine)
                    {
                        bool isFindSame = false;
                        foreach (var mineTeam in mineTeamInfos)
                        {
                            if (mineTeam.PetMap.FirstOrDefault((s) => s.PetIdx == petIdx) != null)
                            {
                                isFindSame = true;
                                break;
                            }
                        }
                        if (isFindSame)//不能使用重复的宠物
                        {
                            offset++;
                        }
                        else
                        {
                            pets.Add(petIdx);
                        }

                    }
                    else
                    {
                        pets.Add(petIdx);
                    }
                }
                index += (count + offset);

                if (pets.Count > 0)
                    SaveTeamPets(it, pets, isNeedSaveSkill);
            }


        }
        public async ETTask SaveTeamPets(TeamInfo teamInfo, List<string> pets, bool needSaveSkill)
        {
            RepeatedField<PositionPetMap> petMap = new RepeatedField<PositionPetMap>();
            for (int i = 0; i < pets.Count; i++)
            {
                petMap.Add(new PositionPetMap() { Position = (TeamPetPositionEnum)(i + 1), PetIdx = pets[i] });
            }
            RepeatedField<SkillMap> SkillMap = new RepeatedField<SkillMap>();
            if (teamInfo.LinkSkillId1 > 0)
            {
                SkillMap.Add(new Proto.SkillMap() { SkillCfgId = teamInfo.LinkSkillId1, SkillPosition = TeamSkillPositionEnum.TspePosition1 });
            }
            else
            {
                if (needSaveSkill)
                {
                    foreach (var it in GameDoc.PlayerManager.Playerskills)
                    {
                        if (GameDoc.ArtifactManager.IsSkillActivited(it.SkillCfgId))
                        {
                            if (teamInfo.LinkSkillId2 != it.SkillCfgId)
                            {
                                SkillMap.Add(new Proto.SkillMap() { SkillCfgId = it.SkillCfgId, SkillPosition = TeamSkillPositionEnum.TspePosition1 });
                                break;
                            }
                        }
                    }
                }
            }
            if (teamInfo.LinkSkillId2 > 0)
            {
                SkillMap.Add(new Proto.SkillMap() { SkillCfgId = teamInfo.LinkSkillId2, SkillPosition = TeamSkillPositionEnum.TspePosition2 });
            }
            else
            {
                if (needSaveSkill)
                {
                    foreach (var it in GameDoc.PlayerManager.Playerskills)
                    {
                        if (GameDoc.ArtifactManager.IsSkillActivited(it.SkillCfgId))
                        {
                            if ((teamInfo.LinkSkillId1 != it.SkillCfgId) && (!(SkillMap.count > 0 && SkillMap[0].SkillCfgId == it.SkillCfgId)))
                            {
                                SkillMap.Add(new Proto.SkillMap() { SkillCfgId = it.SkillCfgId, SkillPosition = TeamSkillPositionEnum.TspePosition2 });
                                break;
                            }
                        }
                    }
                }

            }
            await GameDocument.Instance.PrepareWarManager.SetTeamInfoPet(teamInfo.TeamNum, petMap, SkillMap);
        }

        public event System.Action<TeamNumEnum, int, int> TeamSkillUpdate;
        public async ETTask<bool> CSUpdateTeamSkill(TeamNumEnum teamNum, int skillId, TeamSkillState skillState, TeamSkillPositionEnum pos)
        {
            var response = await MessageSendHelper.CsUpdateteamskill(new CS_UpdateTeamSkill() { TeamNum = teamNum, SkillId = skillId, State = skillState, SkillPosition = pos });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                int currentSkillId = response.State == TeamSkillState.TssEquip ? response.SkillId : 0;
                switch (pos)
                {
                    case TeamSkillPositionEnum.TspePosition1:
                        if (response.State == TeamSkillState.TssEquip)
                        {
                            AllTeams[response.TeamNum].LinkSkillId1 = response.SkillId;
                        }
                        else
                        {
                            AllTeams[response.TeamNum].LinkSkillId1 = 0;
                        }
                        break;
                    case TeamSkillPositionEnum.TspePosition2:
                        if (response.State == TeamSkillState.TssEquip)
                        {
                            AllTeams[response.TeamNum].LinkSkillId2 = response.SkillId;
                            currentSkillId = response.SkillId;
                        }
                        else
                        {
                            AllTeams[response.TeamNum].LinkSkillId2 = 0;
                        }
                        break;
                    case TeamSkillPositionEnum.TspePositionNull:
                        break;

                }
                TeamSkillUpdate?.Invoke(response.TeamNum, (int)pos, currentSkillId);
                return true;
            }
            else
            {
                TeamSkillUpdate?.Invoke(response.TeamNum, (int)pos, pos == TeamSkillPositionEnum.TspePosition1 ? AllTeams[response.TeamNum].LinkSkillId1 : AllTeams[response.TeamNum].LinkSkillId2);
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                return false;
            }

        }

        public bool SetTeamSkill(TeamNumEnum teamNum, int skillId, TeamSkillState skillState, TeamSkillPositionEnum pos)
        {
            switch (pos)
            {
                case TeamSkillPositionEnum.TspePosition1:
                    if (skillState == TeamSkillState.TssEquip)
                    {
                        AllTeams[teamNum].LinkSkillId1 = skillId;
                    }
                    else
                    {
                        AllTeams[teamNum].LinkSkillId1 = 0;
                    }

                    break;
                case TeamSkillPositionEnum.TspePosition2:
                    if (skillState == TeamSkillState.TssEquip)
                    {
                        AllTeams[teamNum].LinkSkillId2 = skillId;
                    }
                    else
                    {
                        AllTeams[teamNum].LinkSkillId2 = 0;
                    }
                    break;
                case TeamSkillPositionEnum.TspePositionNull:
                    break;

            }
            TeamSkillUpdate?.Invoke(teamNum, (int)pos, skillId);
            return true;

        }

        public async void CSRemovePetFromAllTeam(List<string> petIdx, System.Action<bool> action)
        {
            RepeatedField<string> petIdxs = new RepeatedField<string>();
            foreach (var it in petIdx)
            {
                petIdxs.Add(it);
            }
            var response = await MessageSendHelper.CsRemovepetfromallteam(new CS_RemovePetFromAllTeam() { PetIdx = petIdxs });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                action?.Invoke(true);
            }
            else
            {
                action?.Invoke(false);
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }
        /// <summary>
        /// 请求敌方信息（镜像则为战力，配置关卡即为buff列表）
        /// </summary>
        /// <param name="typeEnum"></param>
        /// <param name="paramList"></param>
        public async ETTask<SC_PreWarInfo> CSPreWarInfo(BattleSubTypeEnum typeEnum, params string[] paramList)
        {
            return await MessageSendHelper.CsPrewarinfo(new CS_PreWarInfo() { Type = typeEnum, ParamList = new RepeatedField<string>() { paramList } });
        }
        [MessageHandler(MessageId.SC_CoupTeamInfo)]
        public void OnSc_CoupTeamInfo(SC_CoupTeamInfo sC_CoupTeam)
        {
            CoupRecordMaxLvl = sC_CoupTeam.TeamLv;
            CoupTeamLvlUpdate?.Invoke();
        }

        /// <summary>
        /// 通过宠物id获得该宠物所在的队伍编队
        /// </summary>
        /// <param name="petid"></param>
        /// <returns></returns>
        public List<int> GetTeamNumberByPetId(string petid)
        {
            List<int> teams = new List<int>();
            foreach (var it in AllTeams)
            {
                if (it.Value.PetMap.FirstOrDefault((s) => s.PetIdx == petid) != null)
                {
                    teams.Add((int)it.Key);
                }
            }
            return teams;
        }

        public TeamInfo GetInfoByTeamNum(TeamNumEnum teamNum)
        {
            if (allTeams.TryGetValue(teamNum, out TeamInfo info))
            {
                return info;
            }
            return null;
        }
        public List<Vector2Int> GetSelfTeamBuffs(BattleSubTypeEnum type)
        {
            ISelfFightPowerManger fightPower = GameDoc.GetSelfPowerManager(type);
            if (fightPower == null)
            {
                return null;
            }
            return fightPower.GetSelfBuffs();
        }

        /// <summary>
        /// 原始战斗力未算buff加成
        /// </summary>
        /// <param name="typeEnum"></param>
        /// <param name="paramsArray"></param>
        /// <returns></returns>
        public long GetOriginSelfAbility(BattleSubTypeEnum typeEnum, params object[] paramsArray)
        {
            Proto.TeamTypeEnum teamType = GetTeamTypeByBattleSubType(typeEnum);
            return GetSelfAbility(typeEnum, teamType, false, paramsArray);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="typeEnum"></param>
        /// <param name="isArenaAttack">是否是竞技场攻击队伍</param>
        /// <returns></returns>
        public long GetSelfAbility(BattleSubTypeEnum typeEnum, params object[] paramsArray)
        {
            Proto.TeamTypeEnum teamType = GetTeamTypeByBattleSubType(typeEnum);
            return GetSelfAbility(typeEnum, teamType, paramsArray);
        }
        List<IPetDisplay> petDisplays = new List<IPetDisplay>();

        /// <summary>
        ///  获取己方编队的战力（！！！ 注意编队界面不能用该函数（这是保存好的宠物的战力））
        /// </summary>
        /// <param name="battleType"></param>
        /// <param name="teamType"></param>
        /// <param name="paramsArray"></param>
        /// <returns></returns>        
        public long GetSelfAbility(BattleSubTypeEnum battleType, TeamTypeEnum teamType, params object[] paramsArray)
        {
            return GetSelfAbility(battleType, teamType, true, paramsArray);
        }
        /// <summary>
        /// 获取己方编队的战力（！！！ 注意编队界面不能用该函数（这是保存好的宠物的战力））
        /// </summary>
        /// <param name="battleType"></param>
        /// <param name="teamType"></param>
        /// <param name="isExtraBuff">包含扩展buff(用来算战斗加减百分比)</param>
        /// <param name="paramsArray"></param>
        /// <returns></returns>
        public long GetSelfAbility(BattleSubTypeEnum battleType, TeamTypeEnum teamType, bool isExtraBuff, params object[] paramsArray)
        {
            bool hasParam = (paramsArray != null && paramsArray.Length > 0);
            petDisplays.Clear();
            List<Vector2Int> buffs = isExtraBuff ? GetSelfTeamBuffs(battleType) : null;
            long sum = 0;
            if (TeamInfos != null)
            {
                List<TeamNumEnum> teamNums = GameDocument.Instance.PrepareWarManager.GetTeamNumbersByTeamType(teamType);
                switch (teamType)
                {
                    case TeamTypeEnum.TteCommon:
                        {
                            TeamInfo curTeamInfo = null;
                            if (hasParam)
                            {
                                if (paramsArray[0] is Proto.TeamNumEnum teamNum)
                                {
                                    curTeamInfo = AllTeams[teamNum];
                                }
                            }
                            else
                            {
                                //新手引导断线重连先发的刷新队伍但是还没宠物数据等宠物数据
                                curTeamInfo = TeamInfos[Selection];
                            }
                            if (curTeamInfo != null)
                            {
                                foreach (var item in curTeamInfo.PetMap)
                                {
                                    var petInfo = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(item.PetIdx);
                                    if (petInfo != null)
                                    {
                                        petDisplays.Add(petInfo);
                                    }
                                }
                            }
                        }
                        break;
                    case TeamTypeEnum.TtePatrol:
                        {
                            var curTeamInfo = PatrolTeamInfo;
                            foreach (var item in curTeamInfo.PetMap)
                            {
                                var petInfo = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(item.PetIdx);
                                if (petInfo != null)
                                {
                                    petDisplays.Add(petInfo);
                                }
                                else
                                {
                                    petInfo = GameDocument.Instance.PatrolManager.ChamberPets.FirstOrDefault((it) => it.petProto.Id == item.PetIdx);
                                    if (petInfo != null)
                                    {
                                        petDisplays.Add(petInfo);
                                    }
                                }
                            }
                        }
                        break;
                    case TeamTypeEnum.TteTraining:
                        {
                            var curTeamInfo = TrainingTeamInfo;
                            var helpPets = GameDocument.Instance.TrainingManager.HelpPets;
                            foreach (var item in curTeamInfo.PetMap)
                            {
                                var petInfo = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(item.PetIdx);
                                if (petInfo != null)
                                {
                                    petDisplays.Add(petInfo);
                                }
                                else
                                {
                                    petInfo = helpPets.FirstOrDefault((it) => it.petProto.Id == item.PetIdx);
                                    if (petInfo != null)
                                    {
                                        petDisplays.Add(petInfo);
                                    }
                                }
                            }
                        }
                        break;
                    case TeamTypeEnum.TteMine:
                        {
                            var curTeamInfo = MiningAreaTeamInfos[UsedMineTeamIndex];
                            foreach (var item in curTeamInfo.PetMap)
                            {
                                var petInfo = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(item.PetIdx);
                                if (petInfo != null)
                                {
                                    petDisplays.Add(petInfo);
                                }
                            }
                        }
                        break;
                    case TeamTypeEnum.TteArena:
                        var isArenaAttack = true;
                        if (hasParam)
                        {
                            isArenaAttack = (bool)paramsArray[0];
                        }
                        if (isArenaAttack)
                        {
                            foreach (var team in ArenaAttackTeams)
                            {
                                petDisplays.Clear();
                                foreach (var item in team.PetMap)
                                {
                                    var petInfo = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(item.PetIdx);
                                    if (petInfo != null)
                                    {
                                        petDisplays.Add(petInfo);
                                    }
                                }
                                sum += petDisplays.GetPetSumFighting(true, true, buffs);
                            }
                        }
                        else
                        {
                            foreach (var team in ArenaDefendTeams)
                            {

                                petDisplays.Clear();
                                foreach (var item in team.PetMap)
                                {
                                    var petInfo = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(item.PetIdx);
                                    if (petInfo != null)
                                    {
                                        petDisplays.Add(petInfo);
                                    }
                                }
                                sum += petDisplays.GetPetSumFighting(true, true, buffs);
                            }
                        }
                        return sum;
                        break;
                    case TeamTypeEnum.TteTheWar:
                        {
                            var thewar = GameDocument.Instance.TheWarManager.Environment.TeamManager.CurrentUse;
                            foreach (var item in thewar.GetTeamSlotList())
                            {
                                var petInfo = item.GetPetInfo();
                                if (petInfo != null)
                                {
                                    petDisplays.Add(petInfo.ToDisplayData());
                                }
                            }
                        }
                        break;
                    case TeamTypeEnum.TteMistForest:
                        {
                            var tempInfo = MistBattleTeamInfo;
                            foreach (var item in tempInfo.PetMap)
                            {
                                var petInfo = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(item.PetIdx);
                                if (petInfo != null)
                                {
                                    PetInfo newPetInfo = new PetInfo();
                                    petInfo.CopyTo(newPetInfo);
                                    //newPetInfo.SimulationLvl(GameDocument.Instance.MistBattleManager.GetMistFixLevel());
                                    petDisplays.Add(newPetInfo);
                                }
                            }
                        }
                        break;
                    case TeamTypeEnum.TteEpisode:
                        {
                            var curTeamInfo = AllTeams[TeamNumEnum.TneEpisode1];
                            foreach (var item in curTeamInfo.PetMap)
                            {
                                var petInfo = GameDocument.Instance.MainLineEpisodeManager.FindPetInfoByIdx(item.PetIdx);
                                if (petInfo != null)
                                {
                                    petDisplays.Add(petInfo);
                                }
                            }
                        }
                        break;
                    //case TeamTypeEnum.TteMagicThron:
                    //    {
                    //        var tempInfo = MagicTeamInfo;
                    //        foreach (var item in tempInfo.PetMap)
                    //        {
                    //            var petInfo = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(item.PetIdx);
                    //            if (petInfo != null)
                    //            {
                    //                PetInfo newPetInfo = new PetInfo();
                    //                petInfo.CopyTo(newPetInfo);
                    //                newPetInfo.SimulationLvl(GameDocument.Instance.MistBattleManager.GetMistFixLevel());
                    //                petDisplays.Add(newPetInfo);
                    //            }
                    //        }
                    //    }
                    //    break;
                    //case TeamTypeEnum.TteOfferReward:
                    //    {
                    //        var tempInfo = OfferRewardTeamInfo;
                    //        foreach (var item in tempInfo.PetMap)
                    //        {
                    //            var petInfo = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(item.PetIdx);
                    //            if (petInfo != null)
                    //            {
                    //                PetInfo newPetInfo = new PetInfo();
                    //                petInfo.CopyTo(newPetInfo);
                    //                newPetInfo.SimulationLvl(GameDocument.Instance.MistBattleManager.GetMistFixLevel());
                    //                petDisplays.Add(newPetInfo);
                    //            }
                    //        }
                    //    }
                    //    break;
                    default:
                        if (teamNums.Count == 1)
                        {
                            var tempInfo = GameDocument.Instance.PrepareWarManager.GetTeamInfoByTeamNumber(teamNums[0]);
                            if (tempInfo == null)
                                return 0;
                            foreach (var item in tempInfo.PetMap)
                            {
                                var petInfo = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(item.PetIdx);
                                if (petInfo != null)
                                {
                                    petDisplays.Add(petInfo);
                                }
                            }
                        }
                        else
                        {
                            Debug.LogError($"未实现{teamType}的逻辑");
                        }
                        break;

                }
                sum = petDisplays.GetPetSumFighting(true, true, buffs);
                return sum;
            }
            return 0;
        }
        public int GetDynamicLvl(BattleSubTypeEnum type)
        {
            int dynamicLvl = 1;
            switch (type)
            {
                case BattleSubTypeEnum.BstePatrol:
                    dynamicLvl = GameDocument.Instance.FightManager.MonsterDifficultyDic[EnumFunction.Patrol].Level;
                    break;
                case BattleSubTypeEnum.BsteForeignInvasion:
                    dynamicLvl = GameDocument.Instance.FightManager.MonsterDifficultyDic[EnumFunction.ForeignInvasion].Level;
                    break;
            }
            return dynamicLvl;
        }
        #region 跳过战斗

        private Dictionary<BattleSubTypeEnum, bool> jumpBattleDic;
        private Dictionary<BattleSubTypeEnum, bool> battleWinDic;
        /// <summary>
        /// 是否有跳过功能
        /// </summary>
        private Dictionary<BattleSubTypeEnum, bool> battleJumpFunction = new Dictionary<BattleSubTypeEnum, bool>();
        /// <summary>
        /// 默认选中跳过
        /// </summary>
        public Dictionary<BattleSubTypeEnum, bool> JumpBattleDic
        {
            get
            {
                if (jumpBattleDic == null)
                {
                    battleWinDic = new Dictionary<BattleSubTypeEnum, bool>();
                    jumpBattleDic = new Dictionary<BattleSubTypeEnum, bool>();
                    InitJumpBattleSetting();
                }
                return jumpBattleDic;
            }
        }
        public Dictionary<BattleSubTypeEnum, bool> BattleWinDic
        {
            get
            {
                if (battleWinDic == null)
                {
                    battleWinDic = new Dictionary<BattleSubTypeEnum, bool>();
                    jumpBattleDic = new Dictionary<BattleSubTypeEnum, bool>();
                    InitJumpBattleSetting();
                }
                return battleWinDic;
            }
        }

        private void InitJumpBattleSetting()
        {
            Debug.Log("InitJumpBattleSetting");
            JumpBattleDic.Clear();
            BattleWinDic.Clear();
            battleJumpFunction.Clear();
            var jumpFightList = PlayerPrefsUtils.GetStringList(PlayerPrefsUtils.JumpFightFlag);
            var loseList = PlayerPrefsUtils.GetStringList(PlayerPrefsUtils.BattleLoseFlag);
            foreach (BattleSubTypeConfig item in BattleSubTypeConfig)
            {
                BattleSubTypeEnum type = (BattleSubTypeEnum)item.id;
                battleJumpFunction.Add(type, item.isjumpbattle);
                if (!item.isjumpbattle)
                {
                    continue;
                }

                string idStr = item.id.ToString();

                string jumpBattleStr = idStr + PlayerPrefsUtils.VerticalSplitChar + PlayerPrefsUtils.OneStr;
                string notJumpBattleStr = idStr + PlayerPrefsUtils.VerticalSplitChar + PlayerPrefsUtils.ZeroStr;
                if (jumpFightList.Contains(jumpBattleStr))
                {
                    JumpBattleDic.Add(type, true);
                }
                else if (jumpFightList.Contains(notJumpBattleStr))
                {
                    JumpBattleDic.Add(type, false);
                }
                else
                {
                    JumpBattleDic.Add(type, item.isinitjumpbattle);
                }
                if (loseList.Contains(idStr))
                {
                    BattleWinDic.Add(type, false);
                }
            }
        }

        public JumpBattleSetting GetJumpBattleSetting(BattleSubTypeEnum battleType)
        {
            JumpBattleSetting battleSetting = new JumpBattleSetting();
            if (battleJumpFunction.ContainsKey(battleType) && !battleJumpFunction[battleType])
            {
                battleSetting.WhetherFunction = battleJumpFunction[battleType];
                return battleSetting;
            }

            BattleSubTypeConfig battleSubCfg = FindBattleSubTypeConfig((int)battleType);

            battleSetting.WhetherFunction = battleSubCfg == null ? false : battleSubCfg.isjumpbattle;
            bool isSelected = false;
            bool isLastWin = false;
            if (battleSetting.WhetherFunction)
            {
                isSelected = IsSelectedJumpBattle(battleType);
                isLastWin = IsBattleWin(battleType);
            }
            if (isSelected)
            {
                battleSetting.Tip = !isLastWin ? GameDocument.Instance.StrLib[battleSubCfg.jumpbattletip] : null;
            }
            battleSetting.EnableJump = isSelected ? isLastWin : true;
            switch (battleType)
            {
                case BattleSubTypeEnum.BsteEndlessSpire:
                    var info = GameDocument.Instance.EndlessSpireManager.GetUnLockJumpBattleInfo();

                    if (info.IsLock)//需要单独提示锁住的提示
                    {
                        battleSetting.Tip = string.Format(GameDocument.Instance.StrLib[1904], info.NeedPassLvl);
                    }
                    battleSetting.EnableJump = battleSetting.EnableJump && !info.IsLock;
                    break;
                default:
                    break;
            }
            battleSetting.IsSelected = battleSetting.EnableJump ? (isSelected ? (!isLastWin ? false : isSelected) : isSelected) : false;//禁用跳过时，不能选择
            return battleSetting;
        }

        /// <summary>
        /// 是否选择了跳过战斗
        /// </summary>
        /// <param name="battleSub"></param>
        /// <returns></returns>
        public bool IsSelectedJumpBattle(BattleSubTypeEnum battleSub)
        {
            return !JumpBattleDic.ContainsKey(battleSub) ? false : JumpBattleDic[battleSub];
        }
        /// <summary>
        /// 上次战斗是否成功
        /// </summary>
        /// <param name="battleSub"></param>
        /// <returns></returns>
        public bool IsBattleWin(BattleSubTypeEnum battleSub)
        {
            return !BattleWinDic.ContainsKey(battleSub) ? true : BattleWinDic[battleSub];
        }


        public void SetJumpBattle(BattleSubTypeEnum battleType, bool isJumpBattle)
        {
            if (battleJumpFunction.ContainsKey(battleType) && !battleJumpFunction[battleType])//没有跳过功能的不处理下面逻辑
                return;
            if (JumpBattleDic.ContainsKey(battleType) && JumpBattleDic[battleType] == isJumpBattle)
            {
                return;
            }
            if (IsSelectedJumpBattle(battleType) && !IsBattleWin(battleType))//(战斗失败状态锁死)当已选中跳过战斗但是上次是战斗失败的情况，则不能改变选择跳过战斗状态
            {
                return;
            }
            JumpBattleDic[battleType] = isJumpBattle;
            var list = PlayerPrefsUtils.GetStringList(PlayerPrefsUtils.JumpFightFlag);
            string strType = ((int)battleType).ToString();
            string jumpBattleStr = strType + PlayerPrefsUtils.VerticalSplitChar + PlayerPrefsUtils.OneStr;
            string notJumpBattleStr = strType + PlayerPrefsUtils.VerticalSplitChar + PlayerPrefsUtils.ZeroStr;

            if (list.Contains(jumpBattleStr))
            {
                list.Remove(jumpBattleStr);
            }
            else if (list.Contains(notJumpBattleStr))
            {
                list.Remove(notJumpBattleStr);
            }

            if (isJumpBattle)
            {
                list.Add(jumpBattleStr);
            }
            else
            {
                list.Add(notJumpBattleStr);
            }
            PlayerPrefsUtils.SetStringList(PlayerPrefsUtils.JumpFightFlag, list);
        }
        public void SaveBattleWin(BattleSubTypeEnum battleType, bool isWin)
        {
            if (battleJumpFunction.ContainsKey(battleType) && !battleJumpFunction[battleType])//没有跳过功能的不处理下面逻辑
                return;
            if (!IsSelectedJumpBattle(battleType))
            {
                return;
            }
            if (BattleWinDic.ContainsKey(battleType) && BattleWinDic[battleType] == isWin)
            {
                return;
            }
            BattleWinDic[battleType] = isWin;
            var list = PlayerPrefsUtils.GetStringList(PlayerPrefsUtils.BattleLoseFlag);
            string strType = ((int)battleType).ToString();
            if (!isWin)
            {
                if (!list.Contains(strType))
                {
                    list.Add(strType);
                }
            }
            else
            {
                if (list.Contains(strType))
                {
                    list.Remove(strType);
                }
            }
            PlayerPrefsUtils.SetStringList(PlayerPrefsUtils.BattleLoseFlag, list);
        }
        #endregion

        #region 小队编号，小队类型，小队战斗类型 3者的对应关系（根据配置显示）
        /// <summary>
        /// !!!注意维护TeamNumberConfig配置
        /// 根据战斗枚举获取小队枚举（!!!注意战斗类型有变化时，需要及时修改）
        /// </summary>
        /// <returns></returns>
        public TeamTypeEnum GetTeamTypeByBattleSubType(BattleSubTypeEnum battleSub)
        {
            if (!battleSubTypeEnum_TeamTypeDic.ContainsKey(battleSub))
            {
                if (battleSub != BattleSubTypeEnum.BsteTheWar)
                {
                    Debug.LogError("battleSubTypeEnum_TeamTypeDic has not find battleSub " + battleSub);
                }
                else
                {
                    return TeamTypeEnum.TteTheWar;
                }
                return TeamTypeEnum.TteNull;
            }
            return battleSubTypeEnum_TeamTypeDic[battleSub];
        }
        /// <summary>
        /// !!!注意维护TeamNumberConfig配置
        /// 根据小队编号获取小队类型
        /// </summary>
        /// <returns></returns>
        public TeamTypeEnum GetTeamTypeByTeamNumer(TeamNumEnum teamNum)
        {
            if (!teamNum_TeamTypeDic.ContainsKey(teamNum))
            {
                Debug.LogError("teamNum_TeamTypeDic has not find teamNum " + teamNum);
                return TeamTypeEnum.TteNull;
            }
            return teamNum_TeamTypeDic[teamNum];
        }
        /// <summary>
        /// !!!注意维护TeamNumberConfig配置
        /// 根据小队类型枚举获取小队编号列表
        /// </summary>
        /// <returns></returns>
        public List<TeamNumEnum> GetTeamNumbersByTeamType(TeamTypeEnum teamType)
        {
            if (!teamType_TeamNumberListDic.ContainsKey(teamType))
            {
                if (teamType != TeamTypeEnum.TteTheWar)
                    Debug.LogError("teamType_TeamNumberListDic has not find teamType " + teamType);
                return null;
            }
            return teamType_TeamNumberListDic[teamType];
        }
        /// <summary>
        /// !!!注意维护TeamNumberConfig配置
        /// 根据战斗枚举获取小队列表
        /// </summary>
        /// <returns></returns>
        public List<TeamNumEnum> GetTeamNumbersByBattleSub(BattleSubTypeEnum battleSub)
        {
            return GetTeamNumbersByTeamType(GetTeamTypeByBattleSubType(battleSub));
        }
        #endregion
        public TeamInfo GetTeamInfoByTeamNumber(TeamNumEnum teamNumEnum)
        {
            if (!allTeams.TryGetValue(teamNumEnum, out TeamInfo info))
            {
                Debug.LogError($"未找到{teamNumEnum}相关的teamInfo,SC_TeamsInfo是否添加?");
                return null;
            }
            return info;
        }

        /// <summary>
        /// 队伍是否有魔灵
        /// </summary>
        /// <param name="teamNumEnum"></param>
        /// <returns></returns>
        public bool HasPetInTeam(TeamNumEnum teamNumEnum)
        {
            if (!allTeams.TryGetValue(teamNumEnum, out TeamInfo info))
            {
                Debug.LogError($"未找到{teamNumEnum}相关的teamInfo,SC_TeamsInfo是否添加?");
                return false;
            }

            return info.PetMap.FirstOrDefault(s => s != null && !string.IsNullOrEmpty(s.PetIdx)) != null;
        }
        public PetInfo FindPetInfoInTeam(string curpetIdx)
        {
            PetInfo pet = null;
            if (HelpPetInfos != null)
            {
                pet = HelpPetInfos.Find((it) => it.petProto.Id == curpetIdx);
            }
            if (pet == null)
                pet = GameDoc.PetViewManager.FindPetInfoByIdx(curpetIdx);
            return pet;
        }
    }


    public struct JumpBattleSetting
    {
        /// <summary>
        /// 是否有跳过战斗功能
        /// </summary>
        public bool WhetherFunction;
        /// <summary>
        /// 是否选择了跳过战斗
        /// </summary>
        public bool IsSelected;
        /// <summary>
        /// 是否启用跳过
        /// </summary>
        public bool EnableJump;
        /// <summary>
        /// 提示
        /// </summary>
        public string Tip;
    }

}
