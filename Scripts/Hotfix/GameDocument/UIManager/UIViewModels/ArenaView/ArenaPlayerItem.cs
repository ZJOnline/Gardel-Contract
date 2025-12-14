using ETHotfix.PetUtils;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System;
using GameClass;
using Google.Protobuf.Collections;
using ETHotfix.PetUtils;
namespace ETHotfix
{
    public partial class ArenaPlayerItem : UIControllerBase
    {
        [UIFieldInit("headIcon")]
        private AvatarController headIcon;
        [UIFieldInit("Toggles")]
        private List<Toggle> Toggles;
        [UIFieldInit("TeamToggles")]
        private GameObject TeamToggles;
        [UIFieldInit("DanName")]
        private Text DanName;
        [UIFieldInit("PetGrid")]
        private UIControlPool Pool;
        [UIFieldInit("BattlePower")]
        private Text BattlePower;
        [UIFieldInit("Name")]
        private Text Name;
        [UIFieldInit("RankNumber")]
        private Text RankNumber;
        [UIFieldInit("NotRankList")]
        private GameObject NotRankList;
        [UIFieldInit("RankItem")]
        private GameObject RankItem;


        PlayerManager playerManager;
        List<CommPetItem> commPetItems = new List<CommPetItem>();
        Dictionary<TeamNumEnum, List<IPetDisplay>> teamsInfo = new Dictionary<TeamNumEnum, List<IPetDisplay>>();
        Dictionary<TeamNumEnum, List<IPetDisplay>> selfTeamsInfo = new Dictionary<TeamNumEnum, List<IPetDisplay>>();
        double fighting = 0;
        ArenaPlayerSimpleInfo playerInfo;
        ArenaManager manager;
        protected override void OnAwake()
        {
            playerManager = GameDocument.Instance.PlayerManager;
            manager = GameDocument.Instance.ArenaManager;
            Toggles[0].onValueChanged.Add(OnTeam1);
            Toggles[1].onValueChanged.Add(OnTeam2);
            Toggles[2].onValueChanged.Add(OnTeam3);
        }
        TeamNumEnum startIndex;
        public int index = 0;
        public TeamNumEnum CurrentTeam => startIndex + index;
        public void SetPets()
        {
            Pool.UpdateList<IPetDisplay, CommPetItem>(teamsInfo.ContainsKey(CurrentTeam) ? teamsInfo[CurrentTeam] : null);
        }
        private void OnTeam3(bool obj)
        {
            if (obj)
            {
                index = 2;
                SetPets();
            }
        }
        private void OnTeam2(bool obj)
        {
            if (obj)
            {
                index = 1;
                SetPets();
            }
        }
        private void OnTeam1(bool obj)
        {
            if (obj)
            {
                index = 0;
                SetPets();
            }
        }
        const string empty = "  ";
        List<TeamInfo> list = null;
        public void SetInfo(ArenaOpponentTotalInfo totalInfo)
        {
            SetInfo(totalInfo.OpponnentInfo.Ranking, totalInfo.OpponnentInfo.SimpleInfo, totalInfo.TeamsInfo);
        }
        public void SetInfo(int rank, ArenaPlayerSimpleInfo playerInfo, RepeatedField<ArenaPlayerTeamInfo> infos)
        {
            this.playerInfo = playerInfo;
            DanName.text = GameDocument.Instance.StrLib[GameDocument.Instance.ArenaManager.GetArenaDan(playerInfo.Dan).arenaname];
            teamsInfo.Clear();
            startIndex = infos.count > 0 ? infos.First().TeanNum : TeamNumEnum.TneArenaDefense1;
            foreach (var it in infos)
            {
                if (startIndex > it.TeanNum)
                {
                    startIndex = it.TeanNum;
                }
                teamsInfo.Add(it.TeanNum, new List<IPetDisplay>());
                foreach (var s in it.Pets)
                {
                    teamsInfo[it.TeanNum].Add(new PetDisplay(s.PetCfgId, s.PetLevel, s.PetRarity, s.Awake, s.EvolveLv));
                }
            }
            Name.text = GameDocument.Instance.ArenaManager.GetContinsServerName(playerInfo.Name, playerInfo.ServerIndex);

            BattlePower.text = ((long)(playerInfo.FightAbility.ToRealAbilityNumber())).ToKMString();
            RankNumber.text = rank.ToString();
            NotRankList.SetActive(rank <= 0);
            RankItem.SetActive(rank > 0);
            headIcon.SetData(playerInfo.AvatarBorder, playerInfo.Avatar, playerInfo.AvatarBorderRank);
            TeamToggles.SetActive(teamsInfo.Count > 1);
            Toggles[0].isOn = true;
            Toggles[1].isOn = false;
            Toggles[2].isOn = false;
            index = 0;
            SetPets();
        }

        #region Self


        public void SetSelf()
        {
            index = 0;
            selfTeamsInfo.Clear();
            startIndex = TeamNumEnum.TneArenaDefense1;
            selfTeamsInfo.Add(TeamNumEnum.TneArenaDefense1, new List<IPetDisplay>());
            selfTeamsInfo.Add(TeamNumEnum.TneArenaDefense2, new List<IPetDisplay>());
            selfTeamsInfo.Add(TeamNumEnum.TneArenaDefense3, new List<IPetDisplay>());
            list = GameDocument.Instance.PrepareWarManager.ArenaDefendTeams;
            DanName.text = GameDocument.Instance.StrLib[manager.GetArenaDan(manager.dan).arenaname];
            foreach (var it in selfTeamsInfo)
            {
                it.Value.Clear();
            }
            foreach (var it in list)
            {
                foreach (var s in it.PetMap)
                {
                    PetInfo petInfo = GameDocument.Instance.PetViewManager.PetDataInfoDic[s.PetIdx];
                    selfTeamsInfo[it.TeamNum].Add(petInfo);
                }
            }

            Name.text = GameDocument.Instance.PlayerManager.PlayerName + empty + (string.IsNullOrEmpty(LoginManager.CurServInfo.serverName) ? string.Empty : LoginManager.CurServInfo.serverName);
            List<List<IPetDisplay>> petList = new List<List<IPetDisplay>>();
            foreach (var info in selfTeamsInfo.Values)
            {
                petList.Add(info);
            }
            long sum = 0;
            foreach (var it in teamsInfo)
            {
                sum += (long)it.Value.GetPetSumFighting();
            }
            BattlePower.text = (sum).ToKMString();

            NotRankList.SetActive(manager.PlayerRanking < 0);
            RankItem.SetActive(manager.PlayerRanking > 0);
            RankNumber.text = manager.PlayerRanking.ToString();
            headIcon.SetSelfData();
            int teamCount = 0;
            foreach (var it in selfTeamsInfo)
            {
                if (it.Value.Count > 0)
                {
                    teamCount++;
                }
            }
            TeamToggles.SetActive(teamCount > 1);
            Toggles[0].isOn = true;
            Toggles[1].isOn = false;
            Toggles[2].isOn = false;
            if (teamCount == 1)
            {
                startIndex = selfTeamsInfo.FirstOrDefault((it) => it.Value.Count > 0).Key;
            }
            Pool.UpdateList<IPetDisplay, CommPetItem>(selfTeamsInfo.ContainsKey(CurrentTeam) ? selfTeamsInfo[CurrentTeam] : null);
        }
        #endregion
    }
}