using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.Proto;
using Excel;
using ExcelModelBase;
using System.Linq;
using ETModel;
using Google.Protobuf.Collections;
using GameClass;
using System;

namespace ETHotfix.GameManager
{

    public interface ITeamSetDisplay
    {
        List<PositionPetMap> PetMap { get; }
        List<int> BuffId { get; }
        int Floor { get; }
        List<SkillMap> SkillMap { get; }
    }

    public interface ICrazyDueTeamDisplay
    {
        long PowerCount { get; }
        int BattleCount { get; }
        float Winrate { get; }
        List<IPetDisplay> petDisplays { get; }
        object parameter { get; }
    }

    public class CrazyDuelTeamSet : ITeamSetDisplay
    {
        public int Floor { get; set; }

        public List<SkillMap> SkillMap { get; set; }

        public List<PositionPetMap> PetMap { get; set; }

        public List<int> BuffId { get; set; }

        //public CrazyDuelTeamSet(CrazyDuelTeamSetting crazyDuelTeamSetting)
        //{
        //    PetMap = crazyDuelTeamSetting.Maps.ToList();
        //    BuffId = crazyDuelTeamSetting.BuffId.ToList();
        //    SkillMap = crazyDuelTeamSetting.SkillMap.ToList();
        //    Floor = crazyDuelTeamSetting.Floor;
        //}

        public CrazyDuelTeamSet()
        {
            PetMap = new List<PositionPetMap>();
            BuffId = new List<int>();
            SkillMap = new List<SkillMap>();
            Floor = 0;
        }

        public CrazyDuelTeamSet(List<PositionPetMap> maps)
        {
            PetMap = maps;
            BuffId = new List<int>();
            SkillMap = new List<SkillMap>();
            Floor = 0;
        }
    }
    public class CrazyDuelManager : GameDocManagerBase
    {

        public bool isPublic;
        public bool isInit;

        List<CrazyDuelTeamSet> TeamSetList = new List<CrazyDuelTeamSet>();

        public int NotChallengTotalPage;
        public int ChallengingTotalPage;
        Dictionary<int, List<CrazyDuelPagePlayer>> NotChallengDic = new Dictionary<int, List<CrazyDuelPagePlayer>>();
        Dictionary<int, List<CrazyDuelPagePlayer>> ChallengingDic = new Dictionary<int, List<CrazyDuelPagePlayer>>();

        List<CrazyLobbyTeam> CrazyLobbyTeams = new List<CrazyLobbyTeam>();
        List<string> ChoosePlayerIds = new List<string>();
        public bool IsChoosePlayer(string id)
        {
            if(ChoosePlayerIds == null)
            {
                return false;
            }
            return ChoosePlayerIds.Contains(id);
        }

        public int ChoosePlayerCount { get
            {
                if(ChoosePlayerIds == null)
                {
                    return 0;
                }
                return ChoosePlayerIds.Count;
            } }

        private CrazyDuelCfg crazyDuelCfg;
        public CrazyDuelCfg CrazyDuelCfg { get => crazyDuelCfg; }
        public long Weekscore { get => weekscore; }
        //public int CanDuelCount { get => canDuelCount; }
        //public long NextRefreshTime { get => nextRefreshTime; }

        private long weekscore;
        public int RefreshTimes { get; private set; }
        //private int canDuelCount;
        //private long nextRefreshTime;

        public Action CrazyDuelInfoUpdateAciton;
        public Action CrazyDuelChallengeUpdateAciton;

        public Action<string, CrazyLobbyTeam> CrazyDuelInfoOneUpdateAciton;
        public MultiKeyDictionary<CrazyDuelDan>  CrazyDuelDans => GameDocument.Instance.ExcelLoader.GetExcelData<CrazyDuelDan>();
        protected override void OnInit()
        {
            crazyDuelCfg = GameDocument.Instance.ExcelLoader.GetExcelData<CrazyDuelCfg>()["id"][1];

        }

        public int GetBuffNumbyFloor(int floor)
        {
            foreach (var item in crazyDuelCfg.floorbuffsize)
            {
                if (item.Count == 2 && item[0] == floor)
                {
                    return item[1];
                }
            }
            return 0;
        }

        public CrazyDuelDan GetCrazyDuelDanConfig()
        {
            return CrazyDuelDans["dan"][GameDoc.ContestArenaManager.CrossArenaInfo.SceneId];
        }

        public override void Reset()
        {
            isInit = false;
            sC_QueryCrazyDuelPlayer = null;
            SelfTeamSetting = null;
            NotChallengTotalPage = 0;
            ChallengingTotalPage = 0;
            NotChallengDic.Clear();
            ChallengingDic.Clear();
            TeamSetList.Clear();
        }

        /// <summary>
        /// 请求分页数据
        /// </summary>
        /// <param name="page">页码(从0开始)</param>
        /// <param name="type">0未挑战 //1挑战中 //2成功</param>
        public async ETTask<List<CrazyDuelPagePlayer>> ClaimPageData(int page, int type)
        {
            if (type == 0)
            {
                //if (NotChallengDic.ContainsKey(page)&& NotChallengDic[page].Count>0)
                //{
                //    return NotChallengDic[page];
                //}
            }
            if (type == 1)
            {
                //if (ChallengingDic.ContainsKey(page)&& ChallengingDic[page].Count > 0)
                //{
                //    return ChallengingDic[page];
                //}
            }
            var response = await MessageSendHelper.CsClaimcrazyduelplayerpage(new CS_ClaimCrazyDuelPlayerPage() { Page = page, Type = type });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                if (type == 1)
                {
                    ChallengingTotalPage = response.TotalPage;
                    if (!ChallengingDic.ContainsKey(response.CurPage))
                    {
                        ChallengingDic.Add(response.CurPage, response.PlayerList.ToList());
                    }
                    ChallengingDic[response.CurPage] = response.PlayerList.ToList();
                    return ChallengingDic[response.CurPage];
                }
                if (type == 0)
                {
                    NotChallengTotalPage = response.TotalPage;
                    if (!NotChallengDic.ContainsKey(response.CurPage))
                    {
                        //NotChallengDic[response.CurPage] = new List<CrazyDuelPagePlayer>();
                        NotChallengDic.Add(response.CurPage, response.PlayerList.ToList());
                    }
                    NotChallengDic[response.CurPage] = response.PlayerList.ToList();

                    return NotChallengDic[response.CurPage];
                }
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
            return null;
        }



        public async ETTask<List<CrazyLobbyTeam>> ClaimLobbyTeams(bool isRefresh = true)
        {
            if (isRefresh ||
                CrazyLobbyTeams == null ||
                CrazyLobbyTeams != null && CrazyLobbyTeams.Count == 0)
            {
                var response = await MessageSendHelper.CsClaimlobbyteams(new CS_ClaimLobbyTeams() { Refresh = isRefresh });
                if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
                {
                    CrazyLobbyTeams = response.Teams.ToList();
                    ChoosePlayerIds = response.ChooseOpponent.ToList();
                }
                else
                {
                    TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                }
            }
            else
            {
                return CrazyLobbyTeams;

            }
            return CrazyLobbyTeams;
        }
        public async ETTask<List<CrazyBattleRecord>> ClaimCrazyBattleRecord()
        {
            var response = await MessageSendHelper.CsClaimcrazybattlerecord(new CS_ClaimCrazyBattleRecord());
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                return response.Records.ToList();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
            return new List<CrazyBattleRecord>();
        }

        public async void Crazyduelinit()
        {
            if (isInit == false)
            {
                var response = await MessageSendHelper.CsCrazyduelinit(new CS_CrazyDuelInit());
                if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
                {
                    isPublic = response.Publish;
                    isInit = true;
                    weekscore = response.Score;
                    RefreshTimes = response.RefreshTimes;
                    //nextRefreshTime = response.NextRefreshTime;
                    //canDuelCount = response.CanDuelCount;
                    CrazyDuelInfoUpdateAciton?.Invoke();
                }
                else
                {
                    TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                }
            }
        }

        /// <summary>
        /// 每周刷数据
        /// </summary>
        private async void WeekRefreshData()
        {
            //只有请求过才刷，如果没有的话打开界面自己会请求
            if (isInit)
            {
                var response = await MessageSendHelper.CsCrazyduelinit(new CS_CrazyDuelInit());
                if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
                {
                    isPublic = response.Publish;
                    weekscore = response.Score;
                    RefreshTimes = response.RefreshTimes;
                    EventManager.Dispatch(HotfixEventId.CrazyDuelTeamDataChanged);
                }
                else
                {
                    TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                }
            }
            SelfTeamSetting = null;
        }

        [MessageHandler(MessageId.SC_CrazyDuelReset)]
        void scUpdatePlayerCanDuelCount(SC_CrazyDuelReset response)
        {
            //每周刷新点服务器推消息
            //if (response != null)
            //{
            //    canDuelCount = response.CanDuelCount;
            //    nextRefreshTime = response.NextRefreshTime;
            //    CrazyDuelInfoUpdateAciton?.Invoke();
            //}
            WeekRefreshData();
            CrazyDuelChallengeUpdateAciton?.Invoke();
            CrazyDuelInfoUpdateAciton?.Invoke();
        }

        [MessageHandler(MessageId.SC_UpdatePlayerCrazyScore)]
        void scUpdatePlayerCrazyScore(SC_UpdatePlayerCrazyScore response)
        {
            if (response != null)
            {
                weekscore = response.Score;
                CrazyDuelInfoUpdateAciton?.Invoke();
            }
        }

        [MessageHandler(MessageId.SC_UpdateBattlePlayer)]
        void scUpdateBattlePlayer(SC_UpdateBattlePlayer response)
        {
            if (response != null)
            {
                var Player = CrazyLobbyTeams.FirstOrDefault(s => s.PlayerIdx == response.PlayerIdx);
                if (Player != null)
                {
                    Player.FinishChallenge = response.FinishChallenge;
                }
                CrazyDuelChallengeUpdateAciton?.Invoke();
            }
        }

        [MessageHandler(MessageId.SC_UpdateChooseOpponent)]
        void On_SC_UpdateChooseOpponent(SC_UpdateChooseOpponent response)
        {
            if (response != null)
            {
                ChoosePlayerIds = response.PlayerIdx.ToList();
            }
        }

        public SC_QueryCrazyDuelPlayerDetail sC_QueryCrazyDuelPlayer;
        public async ETTask<SC_QueryCrazyDuelPlayerDetail> QueryOtherDetail(string idx)
        {
            List<CrazyDuelTeam> list = new List<CrazyDuelTeam>();
            var response = await MessageSendHelper.CsQuerycrazyduelplayerdetail(new CS_QueryCrazyDuelPlayerDetail() { PlayerIdx = idx });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                return response;
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
            return null;
        }

        public async ETTask<bool> SettingCrazyDuelTeam(CrazyDuelTeamSet teamSet, RepeatedField<PositionPetMap> petMap, List<SkillMap> skills, List<int> bufflist)
        {
            RepeatedField<int> buffs = new RepeatedField<int>();
            buffs.AddRange(bufflist);
            RepeatedField<SkillMap> skillMap = new RepeatedField<SkillMap>();
            skillMap.AddRange(skills);
            //var response = await MessageSendHelper.CsSettingcrazyduelteam(new CS_SettingCrazyDuelTeam() { Setting = new CrazyDuelTeamSetting() { Floor = teamSet.Floor, BuffId = buffs, Maps = petMap, SkillMap = skillMap } });
            //if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            //{
            //    teamSet.PetMap = petMap.ToList();
            //    teamSet.BuffId = bufflist;
            //    teamSet.SkillMap = skills;
            //    EventManager.Dispatch(HotfixEventId.CrazyDuelTeamDataChanged);
            //    return true;
            //}
            //else
            //{
            //    TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            //}
            return false;
        }



        public async ETTask<List<CrazyDuelTeamSet>> QueryCrazyDuelTeam()
        {
            if (TeamSetList.Count == 0)
            {
                var response = await MessageSendHelper.CsQuerycrazyduelteamsetting(new CS_QueryCrazyDuelTeamSetting() { });
                if (response.Settings.Count > 0)
                {
                    foreach (var item in response.Settings)
                    {
                        if (item != null)
                        {
                            //TeamSetList.Add(new CrazyDuelTeamSet(item));
                        }
                    }
                }
            }
            return TeamSetList;
        }

        public async ETTask<bool> RefreshOneTeam(string playerIdx)
        {
            //var response = await MessageSendHelper.CsRefreshoneteam(new CS_RefreshOneTeam() { OpponentId = playerIdx });
            //if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            //{
            //    var findit = CrazyLobbyTeams.FirstOrDefault(s => s.PlayerIdx.Equals(playerIdx));
            //    if (findit != null)
            //    {
            //        var index = CrazyLobbyTeams.IndexOf(findit);
            //        CrazyLobbyTeams.Remove(findit);
            //        var newIdx = response.Teams.PlayerIdx;
            //        CrazyLobbyTeams.Insert(index,response.Teams);
            //    }
            //    CrazyDuelInfoOneUpdateAciton?.Invoke(playerIdx, response.Teams);
            //    return true;
            //}
            return false;
        }

        //public async ETTask<bool> UpDateCrazyDuelTeamBuff(int iFloor, List<int> bufflist)
        //{
        //    RepeatedField<int> buffs = new RepeatedField<int>();
        //    buffs.AddRange(bufflist);
        //    var response = await MessageSendHelper.CsUpdatecrazyduelteambuff(new CS_UpdateCrazyDuelTeamBuff() { Floor = iFloor, BuffId = buffs });
        //    if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
        //    {
        //        var info = TeamSetList.FirstOrDefault(s => s.Floor == iFloor);
        //        if (info != null)
        //        {
        //            info.BuffId = bufflist;
        //        }
        //        EventManager.Dispatch(HotfixEventId.CrazyDuelTeamDataChanged);
        //        return true;
        //    }
        //    else
        //    {
        //        TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
        //    }
        //    return false;
        //}

        #region 疯狂对决最新修改
        public SC_QueryCrazyDuelTeamSetting SelfTeamSetting { get; private set; }
        public async ETTask<SC_QueryCrazyDuelTeamSetting> Send_CS_QueryCrazyDuelTeamSetting()
        {
            if(SelfTeamSetting == null)
            {
                CS_QueryCrazyDuelTeamSetting send = new CS_QueryCrazyDuelTeamSetting();
                var request = await MessageSendHelper.CsQuerycrazyduelteamsetting(send);
                SelfTeamSetting = request;
            }
            return SelfTeamSetting;
        }

        public async ETTask<bool> Send_CS_SettingCrazyDuelTeam(RepeatedField<PositionPetMap> maps)
        {
            CS_SettingCrazyDuelTeam send = new CS_SettingCrazyDuelTeam();
            send.Maps = maps;
            var request = await MessageSendHelper.CsSettingcrazyduelteam(send);
            if (request.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                SelfTeamSetting.Maps = maps;
                EventManager.Dispatch(HotfixEventId.CrazyDuelTeamDataChanged);
                return true;
            }
            else
            {
                TipsView.ShowTipsView(request.RetCode.RetCode_, request.RetCode.Params);
            }
            return false;
        }

        public async ETTask<bool> Send_CS_UpdateCrazyDuelTeamBuff(int iFloor, List<int> bufflist)
        {
            RepeatedField<int> buffs = new RepeatedField<int>();
            buffs.AddRange(bufflist);
            var request = await MessageSendHelper.CsUpdatecrazyduelteambuff(new CS_UpdateCrazyDuelTeamBuff() { Floor = iFloor, Buff = buffs });
            if (request.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                for (int i = 0; i < SelfTeamSetting.Settings.Count; i++)
                {
                    if (SelfTeamSetting.Settings[i].Floor == iFloor)
                    {
                        SelfTeamSetting.Settings[i].Buff = buffs;
                        EventManager.Dispatch(HotfixEventId.CrazyDuelTeamDataChanged);
                        return true;
                    }
                }
            }
            else
            {
                TipsView.ShowTipsView(request.RetCode.RetCode_, request.RetCode.Params);
            }
            return false;
        }

        public async ETTask<bool> Send_CS_RefreshCrazyDuelTeamSetting()
        {
            CS_RefreshCrazyDuelTeamSetting send = new CS_RefreshCrazyDuelTeamSetting();
            var request = await MessageSendHelper.CsRefreshcrazyduelteamsetting(send);
            if(request.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                ++RefreshTimes;
                SelfTeamSetting.Settings = request.Settings;
                EventManager.Dispatch(HotfixEventId.CrazyDuelTeamDataChanged);
                return true;
            }
            else
            {
                TipsView.ShowTipsView(request.RetCode.RetCode_, request.RetCode.Params);
            }
            return false;
        }
        #endregion

    }

}
