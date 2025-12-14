using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Linq;
using System.Collections.Generic;

namespace ETHotfix
{
    public class PrepareEmptySlotController : UIControllerBase
    {
        [UIFieldInit("point")]
        public UnityEngine.UI.Image point;

        [UISerializable]
        public TeamTypeEnum CurteamType;

        [UISerializable]
        public TeamNumEnum teamNumEnum;

        private bool ArenaTeam;

        private ArenaTeamEnum arenaTeamEnum;
        protected override void OnAwake()
        {
            point.gameObject.SetActive(false);
        }

        protected override void OnShow()
        {
            EventManager.Regist(ETModel.EventId.TheWarTeamUpdate, OnTheWarUpdate);
            GameDocument.Instance.PrepareWarManager.OnPrepareWarTeamNumUpdate += PrepareWarManager_OnPrepareWarTeamNumUpdate;
            GameDocument.Instance.MainLineManager.OnMainLinePassUpdate += MainLineManager_OnMainLinePassUpdate;
            SetTeamNum(teamNumEnum);
        }

        private void MainLineManager_OnMainLinePassUpdate()
        {
            PrepareWarManager_OnPrepareWarTeamNumUpdate(teamNumEnum);
        }

        public void SetTeamNum(TeamNumEnum numEnum)
        {
            ArenaTeam = false;
            teamNumEnum = numEnum;
            PrepareWarManager_OnPrepareWarTeamNumUpdate(teamNumEnum);
        }

        private void PrepareWarManager_OnPrepareWarTeamNumUpdate(TeamNumEnum typeEnum)
        {
            if (ArenaTeam == false)
            {
                if (GameDocument.Instance.PrepareWarManager.AllTeams.ContainsKey(typeEnum) && typeEnum == teamNumEnum)
                {
                    if (GameDocument.Instance.MainLineManager.IsNodePassByNodeId(2))
                    {
                        var teamInfo = GameDocument.Instance.PrepareWarManager.AllTeams[typeEnum];

                        var count = teamInfo.PetMap.Where(s => s != null).Count();

                        point.gameObject.SetActive(count < GameDocument.Instance.PrepareWarManager.UnlockPosition);
                    }
                }
                else if (typeEnum == TeamNumEnum.TneTeamNull)//远征队伍特殊处理
                {
                    if (GameDocument.Instance.TheWarManager.Environment != null)
                    {
                        var teamInfo = GameDocument.Instance.TheWarManager.Environment.TeamManager.CurrentUse;
                        var count = 0;
                        var theWar = teamInfo.GetTeamSlotList();
                        foreach (var item in theWar)
                        {
                            if (item.PetIdx != 0)
                            {
                                count++;
                            }
                        }
                        point.gameObject.SetActive(count < GameDocument.Instance.TheWarManager.Environment.StationSlotMaxCount);
                    }
                }

            }
            else
            {
                ArenaTeamUpdate(arenaTeamEnum);
            }

        }

        private void OnTheWarUpdate()
        {
            PrepareWarManager_OnPrepareWarTeamNumUpdate(teamNumEnum);
        }

        private void ArenaTeamUpdate(ArenaTeamEnum arenaTeam)
        {
            point.gameObject.SetActive(false);

            List<TeamInfo> arenaTeamInfos = new List<TeamInfo>();
            switch (arenaTeam)
            {
                case ArenaTeamEnum.Attack:
                    arenaTeamInfos = GameDocument.Instance.PrepareWarManager.ArenaAttackTeams;
                    break;
                case ArenaTeamEnum.Defend:
                    arenaTeamInfos = GameDocument.Instance.PrepareWarManager.ArenaDefendTeams;
                    break;
            }
            foreach (var teamInfo in arenaTeamInfos)
            {
                var flag = GameDocument.Instance.ArenaManager.IsTeamNumberUnLock(teamInfo.TeamNum);
                if (flag)
                {
                    var count = teamInfo.PetMap.Where(s => s != null).Count();
                    var num = GameDocument.Instance.ArenaManager.GetSelfTeamCfg()[(int)teamInfo.TeamNum];
                    if (count < Mathf.Min(num, GameDocument.Instance.PrepareWarManager.UnlockPosition))
                    {
                        point.gameObject.SetActive(true);
                        break;
                    }
                }
            }
        }

        public void SetTeamNum(ArenaTeamEnum arenaTeam)
        {
            ArenaTeam = true;
            arenaTeamEnum = arenaTeam;
            ArenaTeamUpdate(arenaTeam);

        }

        protected override void OnHide()
        {
            GameDocument.Instance.MainLineManager.OnMainLinePassUpdate -= MainLineManager_OnMainLinePassUpdate;
            GameDocument.Instance.PrepareWarManager.OnPrepareWarTeamNumUpdate -= PrepareWarManager_OnPrepareWarTeamNumUpdate;
            EventManager.UnRegist(ETModel.EventId.TheWarTeamUpdate, OnTheWarUpdate);
        }


    }
}
