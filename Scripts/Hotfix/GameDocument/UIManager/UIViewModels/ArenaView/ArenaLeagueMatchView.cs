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
using ETHotfix.PetUtils;

namespace ETHotfix
{
    [UIViewModel("ArenaLeagueMatchView", EnumUIType.Page)]
    public partial class ArenaLeagueMatchView : UIViewModelBase, IUIUpdator
    {
        ArenaManager manager;
        Coroutine refreshCoroutine;
        DelayFrameTask delayFrameTask;
        int taskNumEachFrame = 2;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.ArenaManager;
            Btn_Record_ButtonEx.onClick.Add(RequestRecord);
            Btn_Team_ButtonEx.onClick.Add(OnShowTeam);
            Btn_Award_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<ArenaRewardsView>();
            });
            BackBtn_ButtonEx.onClick.Add(Hide);
            Btn_ReturnMainview_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<ArenaView>();
            });
            currencyBar.SetType(MoneyType.Item, null, manager.ArenaConfig.challengeconsume[1]);
            PlayerPrefsUtils.SetString(PlayerPrefsUtils.OpenLeagueMatchKey, PlayerPrefsUtils.OneStr);
            Btn_More_ButtonEx.onClick.Add(async () =>
            {
                // GameDocument.Instance.UIManager.ShowUI<ArenaRankListPanel>();
                // UniversalRankView.Invoke(EnumRankingType.ErtArenaGainScore);
                var rankIns = await GameDocument.Instance.HonorWallManager.GetRankInstanceByRankDataTypeAsync(EnumRankingType.ErtArenaScoreLocal);
                if (rankIns != null)
                {
                    var request = await manager.Send_CS_ClaimRanking(EnumRankingType.ErtArenaScoreCross);
                    rankIns.SetRankingData(request);    // (manager.ClaimRankingData);
                    var rankView = GameDocument.Instance.UIManager.ShowUI<UniversalRankView>();
                    rankView.SetData(rankIns);
                }
            });
            Btn_Attack_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<ArenaChallengeView>();
            });
            ShopBtn_ButtonEx.onClick.Add(() =>
            {
                TargetManager.GoToView(TargetView.ShopArena);
            });
            MissionBtn_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<ArenaMissionView>();
            });
            Btn_Current_ButtonEx.onClick.Add(async () =>
            {
                var request = await manager.Send_CS_ClaimRanking(EnumRankingType.ErtArenaScoreLocalDan);
                if(request != null)
                {
                    GameDocument.Instance.UIManager.ShowUI<ArenaRankNewView>().Init(request);
                }
            });
            delayFrameTask = new DelayFrameTask(0, 0, taskNumEachFrame, OnGetMinMaxIndex, OnDoTask);
        }
        IEnumerator AutoRefresh()
        {
            while (true)
            {
                yield return new WaitForSeconds(manager.ArenaConfig.rankrefrshtime);
                manager.ReqRankingInfo();
            }
        }
        private void OnShowTeam()
        {
            var war = GameDocument.Instance.UIManager.ShowUI<PrepareWar>();
            war.SetEnterType(BattleSubTypeEnum.BsteArena, TeamTypeEnum.TteArena, null, ArenaTeamEnum.Defend);
            war.SetArenaTeamLock(manager.GetSelfTeamCfg()[(int)war.CurTeamInfo.TeamNum]);
        }

        private void RequestRecord()
        {
            if (!manager.TryRequestClaimArenaRecords())
            {
                OnGetRecord();
            }
        }

        protected override void OnShow()
        {
            if (refreshCoroutine != null)
            {
                StopCoroutine(refreshCoroutine);
                refreshCoroutine = null;
            }
            refreshCoroutine = StartCoroutine(AutoRefresh());
            OnRefresh();
            SetSelfInfo();
            manager.ReqRankingInfo();
            manager.GetRankingAction += OnGetRank;
            manager.RefreshOpponentAction += OnRefresh;
            manager.RefreshArenaAction += OnRefresh;
            manager.GetRecordAction += OnGetRecord;
            GameDocument.Instance.PrepareWarManager.OnPrepareWarUpdate += PrepareWarManager_OnPrepareWarUpdate;
            GameDocument.Instance.ArenaManager.ArenaBattleResultAction += ArenaManager_ArenaBattleResultAction;
            manager.TryShowDanTip();
            if (manager.LastBattleResult != null)
            {
                manager.ShowScoreChangeViewQueue();
                manager.LastBattleResult = null;
            }

            PrepareEmptySlotController.SetTeamNum(ArenaTeamEnum.Defend);
        }


        private async void ArenaManager_ArenaBattleResultAction()
        {
            await CommonTools.AwaitUIShowAndHide<PetFightSettleView>();
            manager.ShowScoreChangeViewQueue();
            manager.LastBattleResult = null;
        }

        public void InitArena()
        {
            SetSelfInfo();
            UpdateView();
        }

        protected override void OnHide()
        {
            manager.GetRankingAction -= OnGetRank;
            manager.RefreshOpponentAction -= OnRefresh;
            manager.GetRecordAction -= OnGetRecord;
            GameDocument.Instance.PrepareWarManager.OnPrepareWarUpdate -= PrepareWarManager_OnPrepareWarUpdate;
            GameDocument.Instance.ArenaManager.ArenaBattleResultAction -= ArenaManager_ArenaBattleResultAction;
            manager.RefreshArenaAction -= OnRefresh;
            if (refreshCoroutine != null)
            {
                StopCoroutine(refreshCoroutine);
                refreshCoroutine = null;
            }
        }

        private void PrepareWarManager_OnPrepareWarUpdate(TeamTypeEnum typeEnum)
        {
            SetPetAblity();
        }

        private void OnGetRecord()
        {
            if (GameDocument.Instance.ArenaManager.arenaRecords.Count > 0)
            {
                GameDocument.Instance.UIManager.ShowUI<ArenaRecordView>();
            }
            else
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[1114]);
            }
        }

        private void OnRefresh()
        {
            UpdateView();
        }

        private void OnGetRank()
        {
            UpdateView();
        }

        public void SetSelfInfo()
        {
            LeagueName.text = GameDocument.Instance.StrLib[manager.GetArenaLeagueConfig(manager.SelfLeague).name];
            ArenaDan dancfg = manager.GetArenaDan(manager.dan);
            danBgIcon.SetSprite(dancfg.namebgimg);
            danIcon.SetSprite(dancfg.nameimg);
        }
        private void SetPetAblity()
        {
            long sum = GameDocument.Instance.PrepareWarManager.GetSelfAbility(BattleSubTypeEnum.BsteArena, false);
            Power_Text.text = (sum).ToKMString();
        }

        public void UpdateView()
        {
            var avatorRes = GameDocument.Instance.PlayerManager.FindAvatarById(GameDocument.Instance.PlayerManager.AvatarId);
            HeadIcon.SetSprite(avatorRes);
            Lvl.text = CommonTools.GetLvlString(GameDocument.Instance.PlayerManager.PlayerLv);
            Name_Text.text = GameDocument.Instance.PlayerManager.PlayerName;
            SetPetAblity();
            Point.text = manager.PlayerScore.ToString();
            RankNumber.text = manager.PlayerRanking > 0 ? manager.PlayerRanking.ToString() : GameDocument.Instance.StrLib[1068];
            ///晋升分数
            ArenaDan arenaDan = manager.GetArenaDan(manager.dan);
            if (!arenaDan.needsettledan)
            {
                SettleDan_VerticalLayoutGroup.gameObject.SetActive(false);
            }
            else
            {
                SettleDan_VerticalLayoutGroup.gameObject.SetActive(true);
                PointCondition.gameObject.SetActive(true);
                RankCondition.gameObject.SetActive(true);
                if (arenaDan.upgradescore <= manager.PlayerScore)
                {
                    PointNot.gameObject.SetActive(false);
                    PointOk.gameObject.SetActive(true);
                }
                else
                {
                    PointNot.gameObject.SetActive(true);
                    PointOk.gameObject.SetActive(false);
                }
                if ((manager.PlayerRanking > 0) && (arenaDan.upgraderanking >= manager.PlayerRanking))
                {
                    RankNot.gameObject.SetActive(false);
                    RankOk.gameObject.SetActive(true);
                }
                else
                {
                    RankNot.gameObject.SetActive(true);
                    RankOk.gameObject.SetActive(false);
                }

                PointConditionTip.text = string.Format(GameDocument.Instance.StrLib[1278], arenaDan.upgradescore);

                RankConditionTip.text = string.Format(GameDocument.Instance.StrLib[1279], arenaDan.upgraderanking, manager.GetShortDanName(manager.dan + 1));


                if (GameDocument.Instance.ArenaManager.EndTime < 0)
                {
                    countDownPlayer_CountDownPlayerCtrl.Hide();
                }
                else
                {
                    countDownPlayer_CountDownPlayerCtrl.Show();
                }
                countDownPlayer_CountDownPlayerCtrl.SetEndTime(GameDocument.Instance.ArenaManager.EndTime, (timeNumber) =>
                {
                    string str = null;
                    if (timeNumber > 0)
                    {
                        str = string.Format(GameDocument.Instance.StrLib[1312], TimeSpan.FromMilliseconds(timeNumber).ToAutoDayOrHMS());
                        timeNot.gameObject.SetActive(true);
                        timeOk.gameObject.SetActive(false);
                    }
                    else
                    {
                        str = GameDocument.Instance.StrLib[2308];
                        timeNot.gameObject.SetActive(false);
                        timeOk.gameObject.SetActive(true);
                    }
                    return str;
                });
            }
            delayFrameTask.StartTask(5);

            for (int i = 0; i < ArenaRankModelItems.Count; i++)
            {
                if (manager.RankingInfos.Count > i)
                    ArenaRankModelItems[i].FirstHide();
            }
            //rankCountDown_CountDownPlayerCtrl.SetEndTime();

        }


        private void OnDoTask(int index)
        {
            ArenaRankModelItems[index].SetInfo(manager.RankingInfos[index]);
        }

        private Vector2Int OnGetMinMaxIndex()
        {
            return new Vector2Int(0, ArenaRankModelItems.Count);
        }

        public void OnUpdate()
        {
            delayFrameTask.UpdateTask();
        }
    }
}