using System;
using System.Linq;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using FightLogic_Hotfix.Scripts.Core.Config;
using GameClass;
using GPCommon;
using UnityEngine.UI;
using static ETHotfix.UIControllerBase;
using Timer = GPCommon.Timer;

namespace ETHotfix
{
    [UIViewModel("QualifyingView", EnumUIType.Page)]
    public partial class QualifyingView : UIViewModelBase
    {
        QualifyingManager mgr;

        private int matchmarkingSec = 0;
        private Timer matchmarkingTimer;
        private UIEffectObject limitRewardEffect;
        private QualifyingLTController QualifyingLTController;
        private bool isLt = false;
        
        private MatchTimeInfo curMatchTimeInfo;
        public static void ShowView()
        {
            GameDocument.Instance.QualifyingManager.OnMatchArenaInfo += OnStaticMatchArenaInfo;
            GameDocument.Instance.QualifyingManager.ReqMatchArenaInfo();
        }

        private static void OnStaticMatchArenaInfo()
        {
            GameDocument.Instance.UIManager.ShowUI<QualifyingView>();
            GameDocument.Instance.QualifyingManager.OnMatchArenaInfo -= OnStaticMatchArenaInfo;
        }

        protected override void OnAwake()
        {
            mgr = GameDocument.Instance.QualifyingManager;
            BackBtn_ButtonEx.onClick.Add(Hide);
            StartButton_ButtonEx.onClick.Add(OnClickStartMatch);
            RankButton_ButtonEx.onClick.Add(OnClickRank);
            WorldRankButton_ButtonEx.onClick.Add(OnClickWorldRank);
            DanButton_ButtonEx.onClick.Add(OnClickDan);
            ReadyButton_ButtonEx.onClick.Add(OnClickReadyFight);
            MatchmarkingCloseBtn_ButtonEx.onClick.Add(OnClickMatchMsgBoxClose);
            TaskButton_ButtonEx.onClick.Add(()=> 
            {
                GameDocument.Instance.UIManager.ShowUI<QualifyingTaskView>();
            });
            PpToggle_Toggle.onValueChanged.Add((isOn) =>
            {
                if (isOn)
                    OnValueChanged(PpToggle_Toggle);
            });

            LtToggle_Toggle.onValueChanged.Add((isOn)=>
            {
                if (isOn)
                    OnValueChanged(LtToggle_Toggle);
            });
        }

        private void OnValueChanged(Toggle toogle)
        {
            if (QualifyingLTController ==null && toogle == LtToggle_Toggle )
            {
                QualifyingLTController = CreateChildController<QualifyingLTController>(AssetList.QualifyingLTController, LtNode.transform);
                QualifyingLTController.gameObject.SetActive(true);
            }
            isLt = toogle == LtToggle_Toggle;
        }

        protected override void OnShow()
        {
            mgr.OnMatchArenaInfo += OnMatchArenaInfo;
            mgr.OnMatchArenaStart += OnMatchArenaStart;
            mgr.OnMatchArenaCancel += OnMatchArenaCancel;      
            
            PpToggle_Toggle.isOn = true;
            OnValueChanged(PpToggle_Toggle);
            CloseMatchmarkingMsgBox();
            if (mgr.IsMatchmarking)
            {
                ShowMatchmarkingMsgBox();
            }
            RefreshView();
            ShowScoreChange();
            LoadLimitEffect();
            Timer_EndlessRepeat(1, OnUpdate);
        }
        
        protected override void OnHide()
        {
            mgr.OnMatchArenaInfo -= OnMatchArenaInfo;
            mgr.OnMatchArenaStart -= OnMatchArenaStart;
            mgr.OnMatchArenaCancel -= OnMatchArenaCancel;
            mgr.OnMatchArenaInfo -= OnStaticMatchArenaInfo;
        }
        private void ShowScoreChange()
        {
            if (mgr.LastBattleScore != null && mgr.LastBattleScore.OldScore < mgr.LastBattleScore.NewScore)
            {
                GameDocument.Instance.UIManager.ShowUI<ArenaScoreChangeView>().
                    SetInfo(mgr.LastBattleScore.Win, mgr.LastBattleScore.OldScore, mgr.LastBattleScore.NewScore);
            }            
            mgr.LastBattleScore = null;
        }
        public void RefreshView()
        {
            RefreshMatchStatus();
        }
        
        private void RefreshQualifyView()
        {
            LocalRankText.text = mgr.MatchArenaInfo.LocalRanking > 0 ? mgr.MatchArenaInfo.LocalRanking.IntToString() : GameDocument.Instance.StrLib[1068];
            WorldRankText.text = mgr.MatchArenaInfo.CrossRanking > 0 ? mgr.MatchArenaInfo.CrossRanking.IntToString() : GameDocument.Instance.StrLib[1068];
            ScoreText.text = mgr.MatchArenaInfo.Score.IntToString();
            MedalOfValorText.text = mgr.MatchArenaInfo.GainMedalCount.IntToString();
            
            var danCfg = LogicConfigManager.Instance.MatchArenaDanConfig_id[mgr.MatchArenaInfo.Dan];
            DanText.text = GameDocument.Instance.StrLib[danCfg.danname];

            DanImage.SetSprite(UISpriteLoader.QualifyingView._common_huizhang_1.Replace("_1", "_" + mgr.MatchArenaInfo.Dan));
            
            SeasonCdTimeText.text = mgr.GetSeasonEndTimeStr();
            RuleText.text = GameDocument.Instance.StrLib[9316].Format(GameDocument.Instance.PrepareWarManager.UnlockPosition);

            StartTimeText.text = mgr.GetOpenTime();
            MatchStatusText.text = GameDocument.Instance.StrLib[9319];
        }

        private async void RefreshMatchView()
        {
            MatchStartTimeText.text = mgr.GetOpenMatchTime();
            MatchStatusText.text = GameDocument.Instance.StrLib[9318];
            MatchRuleText.text = GameDocument.Instance.StrLib[9324].Format("-","-");
            var battleInfo = await mgr.ReqMatchArenaBattleInfo();
            MatchRuleText.text = GameDocument.Instance.StrLib[9324].Format(battleInfo.PetRarity,battleInfo.PetLevel);
        }
        
        private void RefreshMatchStatus()
        {
            RightDanStatus.gameObject.SetActiveEx(false);
            RightMatchStatus.gameObject.SetActiveEx(false);

            curMatchTimeInfo = mgr.GetCurrentMatchStatus();
            
            switch (curMatchTimeInfo.Status)
            {
                case MatchTimeStatus.MatchGame:
                    RightMatchStatus.gameObject.SetActiveEx(true);
                    RefreshMatchView();
                    break;
                case MatchTimeStatus.Qualifying:
                    RightDanStatus.gameObject.SetActiveEx(true);
                    RefreshQualifyView();
                    break;
                default:
                    RightMatchStatus.gameObject.SetActiveEx(true);
                    RefreshMatchView();
                    MatchStatusText.text = GameDocument.Instance.StrLib[9325];
                    return;
            }
            // curMatchTimeInfo.EndDateTime
        }

        private void RefreshStatusText(TimeSpan timeSpan)
        {
            if (curMatchTimeInfo == null)
            {
                return;
            }
            switch (curMatchTimeInfo.Status)
            {
                case MatchTimeStatus.MatchGame:
                    MatchStatusText.text = GameDocument.Instance.StrLib[9318] + $"({timeSpan.ToStr(ShowTimeType.AutoHourMinuteSecond)})";
                    break;
                case MatchTimeStatus.Qualifying:
                    MatchStatusText.text = GameDocument.Instance.StrLib[9319] + $"({timeSpan.ToStr(ShowTimeType.AutoHourMinuteSecond)})";
                    break;
                default:
                    MatchStatusText.text = GameDocument.Instance.StrLib[9325];
                    break;
            }
        }

        private void OnChangeMatchStatus()
        {
            RefreshMatchStatus();
        }

        private void CheckMatchStatus()
        {
            var newStatus = mgr.GetCurrentMatchStatus();
            if (newStatus.Status != curMatchTimeInfo.Status)
            {
                curMatchTimeInfo = newStatus;
                OnChangeMatchStatus();
            }
        }
        private void OnUpdate()
        {
            if (curMatchTimeInfo == null)
            {
                return;
            }

            if (curMatchTimeInfo.Status == MatchTimeStatus.None)
            {
                CheckMatchStatus();
                return;
            }
            var timeSpan = curMatchTimeInfo.EndDateTime - CommonTools.ServerTime;
            if (timeSpan.TotalSeconds+0.1 < 0)
            {
                CheckMatchStatus();
                return;
            }
            
            RefreshStatusText(timeSpan);
        }
        private void LoadLimitEffect()
        {
            limitRewardEffect = CreateUIEffect(mgr.GetSeasonLimitRewardEffect(), LimitReward.transform);
            LimitNameImage.SetSprite(mgr.GetSeasonLimitRewardName(),true);
        }
        // private void RefreshQualifyTime()
        // {
        //     var openTimes = mgr.GetOpenTime();
        //     StartTimeText.text = $"{openTimes[0]} {openTimes[1]}";
        // }
        
        private void StartMatch()
        {
            TeamNumEnum teamNumEnum;
            TeamTypeEnum teamTypeEnum;
            BattleSubTypeEnum subTypeEnum;
            if (curMatchTimeInfo.Status == MatchTimeStatus.MatchGame)
            {
                teamNumEnum = TeamNumEnum.TneMatchArenaNormal1;
                teamTypeEnum = TeamTypeEnum.TteMatchArenaNormal;
                subTypeEnum = BattleSubTypeEnum.BsteArenaMatchNormal;
            }else if (curMatchTimeInfo.Status == MatchTimeStatus.Qualifying)
            {
                teamNumEnum = TeamNumEnum.TneMatchArenaRank1;
                teamTypeEnum = TeamTypeEnum.TteMatchArenaRank;
                subTypeEnum = BattleSubTypeEnum.BsteMatchArenaRanking;
            }
            else
            {
                return;
            }
            
            if (GameDocument.Instance.PrepareWarManager.AllTeams[teamNumEnum].PetMap.FirstOrDefault(s => s != null && s.PetIdx != null) == null)//编队是否有宠物
            {
                MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[9311], MessageBox.MessageBoxStyleFlag.BTN_OK, (it) =>
                {//是否使用主线编队
                    var view = GameDocument.Instance.UIManager.ShowUI<PrepareWar>();
                    view.SetEnterType(subTypeEnum, teamTypeEnum);
                    // view.UseMainLineBestTeam();
                });
                //     var view = GameDocument.Instance.UIManager.ShowUI<PrepareWar>();
                //     view.SetEnterType(BattleSubTypeEnum.BsteMatchArena, TeamTypeEnum.TteMatchArena);                
            }
            else
            {
                mgr.ReqMatchArenaStart();
            }
        }

        private void ShowMatchmarkingMsgBox()
        {
            matchmarkingSec = 0;
            OnTimerMatchmarking();
            RemoveAndKillTimer(matchmarkingTimer);
            matchmarkingTimer = Timer_EndlessRepeat(1, OnTimerMatchmarking);
            
            MatchPlayerMsgBox.gameObject.SetActiveEx(true);
        }

        private void OnTimerMatchmarking()
        {
            MatchmarkingText.text = $"({matchmarkingSec}){GameDocument.Instance.StrLib[9303]}";
            matchmarkingSec++;
        }
        
        private void CloseMatchmarkingMsgBox()
        {
            RemoveAndKillTimer(matchmarkingTimer);
            matchmarkingTimer = null;
            MatchPlayerMsgBox.gameObject.SetActiveEx(false);
        }
        private void OnClickMatchMsgBoxClose()
        {
            mgr.ReqMatchArenaCancel();
            CloseMatchmarkingMsgBox();
        }
        
        private void OnMatchArenaInfo()
        {
            RefreshView();
        }
        
        private void OnMatchArenaCancel()
        {
            CloseMatchmarkingMsgBox();
        }

        private void OnMatchArenaStart()
        {
            ShowMatchmarkingMsgBox();
        }

        // private void OnMatchArenaInfo()
        // {
        //     
        // }

        private void OnClickReadyFight()
        {
            if (isLt)
            {
                GameDocument.Instance.UIManager.ShowUI<PrepareWar>().SetEnterType(BattleSubTypeEnum.BsteMatchArenaLeitai, TeamTypeEnum.TteMatchArenaLeiTai);
                return;
            }

            if (curMatchTimeInfo == null || curMatchTimeInfo.Status == MatchTimeStatus.None)
            {
                TipsView.ShowTipsView(9325);
                return;
            }

            if (curMatchTimeInfo.Status == MatchTimeStatus.MatchGame)
            {
                GameDocument.Instance.UIManager.ShowUI<PrepareWar>().SetEnterType(BattleSubTypeEnum.BsteArenaMatchNormal, TeamTypeEnum.TteMatchArenaNormal);
            }else if (curMatchTimeInfo.Status == MatchTimeStatus.Qualifying)
            {
                GameDocument.Instance.UIManager.ShowUI<PrepareWar>().SetEnterType(BattleSubTypeEnum.BsteMatchArenaRanking, TeamTypeEnum.TteMatchArenaRank);
            }
        }

        private void OnClickDan()
        {
            GameDocument.Instance.UIManager.ShowUI<QualifyingRewardView>();
        }

        private void OnClickRank()
        {
            GameDocument.Instance.UIManager.ShowUI<QualifyingRankView>().SetRankType(EnumRankingType.ErtMatchArenaLocal);
        }

        private void OnClickWorldRank()
        {
            GameDocument.Instance.UIManager.ShowUI<QualifyingRankView>().SetRankType(EnumRankingType.ErtMatchArenaCross);
        }

        private void OnClickStartMatch()
        {
            if (curMatchTimeInfo == null)
            {
                return;;
            }

            if (curMatchTimeInfo.Status == MatchTimeStatus.None)
            {
                TipsView.ShowTipsView(9325);
                return;
            }
            StartMatch();         
        }
        
    }
}