using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using FightLogic_Hotfix.Scripts.Core.Config;
using GameClass;
using GameClass.UI;
using GPCommon;
using SuperScrollView;
using UnityEngine;
using Timer = GPCommon.Timer;

namespace ETHotfix
{
    /// <summary>
    /// 擂台赛
    /// </summary>
    [UIViewModel("ContestArenaView", EnumUIType.Page)]
    public partial class ContestArenaView : UIViewModelBase, IRevertableUI
    {
        private ContestArenaManager mgr;

        private GameObjectPool tableObjPool;

        private ContestArenaViewTable viewTableClone;
        private ContestArenaViewPlayer viewPlayerClone;

        private Timer tenEndTimer;
        private DateTime tenEndDateTime;
        protected override void OnAwake()
        {
            mgr = GameDocument.Instance.ContestArenaManager;

            back_ButtonEx.onClick.AddListener(OnClickBack);
            RewardButton_ButtonEx.onClick.AddListener(OnClickReward);
            RewardButton_FunctionType.onClick.Add(() => { CommonTools.FunctionUnLcokTips(RewardButton_FunctionType.enumType); });
            GodOfWarButton_ButtonEx.onClick.AddListener(OnClickGodOfWar);
            TeamCpButton_ButtonEx.onClick.AddListener(OnClickTeamCp);
            TeamCpButton_FunctionType.onClick.Add(() => { CommonTools.FunctionUnLcokTips(TeamCpButton_FunctionType.enumType); });
            CrazyFightButton_ButtonEx.onClick.AddListener(OnClickCrazyFight);
            CrazyFightButton_FunctionType.onClick.Add(() => { CommonTools.FunctionUnLcokTips(CrazyFightButton_FunctionType.enumType); });
            PeakButton_ButtonEx.onClick.AddListener(OnClickPeak);
            PeakButton_FunctionType.onClick.Add(() => { CommonTools.FunctionUnLcokTips(PeakButton_FunctionType.enumType); });
            FightButton_ButtonEx.onClick.AddListener(OnClickFight);
            FightButton_FunctionType.onClick.Add(()=> { CommonTools.FunctionUnLcokTips(FightButton_FunctionType.enumType);});
            HonorTaskBtn_ButtonEx.onClick.AddListener(OnClickMission);
            AchievButton_ButtonEx.onClick.AddListener(OnClickAchiev);
            HonorShopBtn_ButtonEx.onClick.AddListener(OnClickShop);
            TeamBtn_ButtonEx.onClick.AddListener(OnClickTeam);
          
            HonorButton_ButtonEx.onClick.AddListener(OnClickHonor);
            QuickBtn_ButtonEx.onClick.AddListener(OnClickQuick);
            ChatBtn_ButtonEx.onClick.AddListener(OnClickChat);
            EventIcon1_ButtonEx.onClick.AddListener(OnClickEvent1);
            // EventIcon2_ButtonEx.onClick.AddListener(OnClickEvent2);
            NPCRole_ButtonEx.onClick.AddListener(OnClickNpcRole);
            SceneLevelUpBtn_ButtonEx.onClick.AddListener(OnClickSceneLevelUp);
            WeekBoxBtn_ButtonEx.onClick.AddListener(OnClickWeekBox);
            // MatchingCloseBtn_ButtonEx.onClick.AddListener(OnClickMatchingClose);
            // SceneListBtn_ButtonEx.onClick.AddListener(OnClickSceneList);
            SelfAvatar.OnClick += OnClickSelfAvatar;

            tableObjPool = GameObjectPool.CreateSetActivePool(ContestArenaConst.POOL_TABLE_NAME, GOPool.transform);

            EventIcon1_ButtonEx.gameObject.SetActiveEx(false);
            MatchingTime.gameObject.SetActiveEx(false);

            TitleImage_ButtonEx.onClick.AddListener(() => { GameDocument.Instance.UIManager.ShowUI<ContestArenaHonorListView>(); });
        }

        private bool isInitInfo;
        protected override void OnShow()
        {
            FightButton_FunctionType.SetLockStatus(CommonTools.FunctionUnLcokStatus(FightButton_FunctionType.enumType, GameDocument.Instance.PlayerManager.FunctionUnlockAnimation));
            CrazyFightButton_FunctionType.SetLockStatus(CommonTools.FunctionUnLcokStatus(CrazyFightButton_FunctionType.enumType, GameDocument.Instance.PlayerManager.FunctionUnlockAnimation));
            RewardButton_FunctionType.SetLockStatus(CommonTools.FunctionUnLcokStatus(RewardButton_FunctionType.enumType, GameDocument.Instance.PlayerManager.FunctionUnlockAnimation));
            TeamCpButton_FunctionType.SetLockStatus(CommonTools.FunctionUnLcokStatus(TeamCpButton_FunctionType.enumType, GameDocument.Instance.PlayerManager.FunctionUnlockAnimation));
            PeakButton_FunctionType.SetLockStatus(CommonTools.FunctionUnLcokStatus(PeakButton_FunctionType.enumType, GameDocument.Instance.PlayerManager.FunctionUnlockAnimation));
            mgr.OnCrossArenaInfo += OnCrossArenaInfo;
            mgr.OnCrossArenaChangeLevel += OnCrossArenaChangeLevel;
            mgr.OnCrossArenaEventList += OnCrossArenaEventList;
            mgr.OnCrossArenaWeekBoxReward += OnCrossArenaWeekBoxReward;
            // mgr.OnTablePlayerDefChanged += OnTablePlayerDefChanged;
            mgr.OnCrossArenaMatching += OnCrossArenaMatching;
            mgr.OnCrossArenaActivityTime += OnCrossArenaActivityTime;
            mgr.OnSetCurrentEvent += OnSetAdventureReward;
            // mgr.ReqCrossArenaInfo();
            EventManager.Regist(HotfixEventId.FightResultByBattleSubType,OnEventFightResult);

            OnCrossArenaInfo();
            OnCrossArenaEventList();
            // AllQueueInfo.gameObject.SetActiveEx(false);
            #region 队列准备阶段界面填充
            if (mgr.EnterReadyView)
            {
                GameDocument.Instance.UIManager.ShowUI<ContestArenaReadyView>().Init(mgr.Temp_TableReady);
            }
            else if (GameDocument.Instance.UIManager.IsUIViewShowing<ContestArenaReadyView>() && mgr.Temp_TableReady != null)
            {
                //这里是防止OnShow调用两次的特殊处理
                GameDocument.Instance.UIManager.ShowUI<ContestArenaReadyView>().Init(mgr.Temp_TableReady);
            }

            mgr.PlayerHandle.Start();
            #endregion
            //显示擂台赛特权等级提升
            var prefsLvl = GameDocument.Instance.CrossArenaVipModuleManager.PlayerPrefVipLvl;
            if (prefsLvl < GameDocument.Instance.ContestArenaManager.LvGrade)
            {
                GameDocument.Instance.UIManager.ShowUI<ContestArenaHonorLvlUpView>();
            }
            //新增判断是否需要弹出进阶成功界面
            if (GameDocument.Instance.ContestArenaManager.LastMaxSceneId != 0 && GameDocument.Instance.ContestArenaManager.CrossArenaInfo.MaxSceneId > GameDocument.Instance.ContestArenaManager.LastMaxSceneId)
            {
                GameDocument.Instance.ContestArenaManager.LastMaxSceneId = GameDocument.Instance.ContestArenaManager.CrossArenaInfo.MaxSceneId;
                GameDocument.Instance.UIManager.ShowUI<ContestArenaSceneSuccessView>();
            }
            #region 任务红点处理
            GameDocument.Instance.CrossArenaTaskManager.action_TaskRedPoint += OnTaskRedPoint;
            _ = GameDocument.Instance.CrossArenaTaskManager.InitCrossArenaTask();
            #endregion
            mgr.IsInUI = true;
        }

        protected override void OnHide()
        {
            mgr.OnCrossArenaInfo -= OnCrossArenaInfo;
            mgr.OnCrossArenaChangeLevel -= OnCrossArenaChangeLevel;
            mgr.OnCrossArenaEventList -= OnCrossArenaEventList;
            mgr.OnCrossArenaWeekBoxReward -= OnCrossArenaWeekBoxReward;
            // mgr.OnTablePlayerDefChanged -= OnTablePlayerDefChanged;
            mgr.OnCrossArenaMatching -= OnCrossArenaMatching;
            mgr.OnCrossArenaActivityTime -= OnCrossArenaActivityTime;
            mgr.OnSetCurrentEvent -= OnSetAdventureReward;
            GameDocument.Instance.CrossArenaTaskManager.action_TaskRedPoint -= OnTaskRedPoint;
            EventManager.UnRegist(HotfixEventId.FightResultByBattleSubType,OnEventFightResult);

            isInitInfo = false;
            tenEndTimer = null;
        }

        private void OnCrossArenaActivityTime()
        {
            NotOpenLocalText.gameObject.SetActiveEx(mgr.CrossArenaInfo.TenCloseTime == 0);
        }

        #region UI刷新

        private void RefreshLevel()
        {
            var cfg = LogicConfigManager.Instance.CrossArenaScene_id[mgr.CrossArenaInfo.SceneId];
            if (cfg == null)
            {
                return;
            }

            LevelNameText_Text.text = GameDocument.Instance.StrLib[cfg.name];
        }
        private void RefreshHeadUI()
        {
            var maxGrade = mgr.CrossArenaInfo.MaxGrade <= 0 ? mgr.CrossArenaInfo.CurrGrade : mgr.CrossArenaInfo.MaxGrade;
            int currGrade = mgr.CrossArenaInfo.CurrGrade;
            //当前拥有的泰坦积分到达上限，显示Tip
            TitleNumNode.SetActiveEx(currGrade < maxGrade);
            TitleNumTip.gameObject.SetActiveEx(currGrade >= maxGrade);
            TitleNum.text = $"{mgr.CrossArenaInfo.CurrGrade}/{maxGrade}";

            SelfAvatar.SetSelfData();
            // TitleProgressSlider.value = (float)mgr.CrossArenaInfo.CurrGrade / mgr.CrossArenaInfo.MaxGrade;
            // CurrWinCountText_Text.text = mgr.CrossArenaInfo.CurrWinNum.ToString();
            // TodayMaxWinCountText_Text.text = mgr.CrossArenaInfo.DayWinNum.ToString();

            var cfg = LogicConfigManager.Instance.CrossArenaLvCfg_lv[mgr.LvGrade];
            if (cfg != null)
            {
                TitleImage_Image.gameObject.SetActiveEx(!string.IsNullOrEmpty(cfg.icon));
                if (!string.IsNullOrEmpty(cfg.icon))
                {
                    TitleImage_Image.SetSprite(cfg.icon);
                }
                TitleText_LocalizationText.text = GameDocument.Instance.StrLib[cfg.name];
            }

            ContestArenaUtil.SetWinning(CurrWinImage, CurrWinCountText_Text, mgr.CrossArenaInfo.CurrWinNum);
            ContestArenaUtil.SetWinning(TodayMaxWinImage, TodayMaxWinCountText_Text, mgr.CrossArenaInfo.DayWinNum);
            
            
            // if (mgr.CrossArenaInfo.TenCloseTime > 0)
            // {
            //     tenEndDateTime = CommonTools.BaseTime.AddMilliseconds(mgr.CrossArenaInfo.TenCloseTime);
            // }

            RoleName.text = GameDocument.Instance.PlayerManager.PlayerName;
            OnCrossArenaActivityTime();
        }

        // private void RefreshMatchingTime()
        // {
        //     MatchingTime.gameObject.SetActiveEx(mgr.IsQueuing());
        //     if (mgr.IsQueuing())
        //     {
        //         var time = mgr.GetMatchingTime();
        //         MatchingTimeText.text = GameDocument.Instance.StrLib[1800037] +
        //                                 GameDocument.Instance.StrLib[3491].Format(time);
        //     }
        // }
        #endregion

        private void CheckLoseGuide()
        {
            if (mgr.IsLoseGuide == false)
            {
                return;
            }
            var selfCfg = mgr.SelfVipCfg;
            //保护卡
            if (mgr.CrossArenaInfo.LastSerialWin > 0 && mgr.CrossArenaInfo.CurrWinNum == 0 &&
                selfCfg.serialwinprotect - mgr.CrossArenaInfo.TodayUseWinProtect > 0)
            {
                MessageBox.Invoke(null,
                    GameDocument.Instance.StrLib[1800051]
                        .Format(mgr.CrossArenaInfo.LastSerialWin, selfCfg.serialwinprotect),
                    MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL,
                    (it) =>
                    {
                        if (it == MessageBox.MessageBoxStyleFlag.BTN_OK)
                        {
                            mgr.ReqCrossArenaUseProtect();
                        }
                        else
                        {
                            ShowLoseResultMsg();
                        }
                        mgr.IsLoseGuide = false;
                    });
                return;
            }
            ShowLoseResultMsg();
        }

        private async void ShowTenWinningRewardView()
        {
            await mgr.ReqCrossArenaWinPanel();
            GameDocument.Instance.UIManager.ShowUI<ContestArenaTenWinningRewardView>();            
        }
        
        private void OnQuickSuccess()
        {
            TipsView.ShowTipsView(8884);
            // RefreshWaitingStatusUI();
        }    
        
        private void ShowLoseResultMsg()
        {
            if (mgr.CrossArenaInfo.LastSerialWin == 0)
            {
                return;
            }
            
            MessageBox.Invoke(GameDocument.Instance.StrLib[6561],
                GameDocument.Instance.StrLib[6562]
                    .Format(mgr.CrossArenaInfo.LastSerialWin),
                MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL | MessageBox.MessageBoxStyleFlag.BTN_CLOSE,
                (it) =>
                {
                    if (it == MessageBox.MessageBoxStyleFlag.BTN_OK)
                    {
                        mgr.ReqCrossArenaAttack(0,OnQuickSuccess);
                    }else if (it == MessageBox.MessageBoxStyleFlag.BTN_CANCEL)
                    {
                        ShowTenWinningRewardView();
                    }
                    mgr.IsLoseGuide = false;
                },GameDocument.Instance.StrLib[6564],GameDocument.Instance.StrLib[6563]);            
        }
        
        private void ShowTenWinningBossEvent()
        {
            MessageBox.Invoke(GameDocument.Instance.StrLib[6565], GameDocument.Instance.StrLib[6566],
                MessageBox.MessageBoxStyleFlag.BTN_OK,
                (it) =>
                {
                    if (it == MessageBox.MessageBoxStyleFlag.BTN_OK)
                    {
                        GameDocument.Instance.UIManager.ShowUI<ContestArenaTenWinningView>();
                    }
                });
        }
        
        private void OnCrossArenaInfo()
        {
#if CA_SCROLL_VIEW_TABLE
            if (isInitInfo == false)
            {
                isInitInfo = true;
                // SelectContestLevel.SetCurrLevel(mgr.CrossArenaInfo.SceneId);
                ScreenCtrl.RequestLoadMoreDataList(1);
            }
#endif

            RefreshHeadUI();
            RefreshLevel();
            // RefreshMatchingTime();
            CheckLoseGuide();
            EventIcon3_ContestArenaViewEventIcon.SetData(ContestArenaEventType.TenWinning);
        }

        private void OnCrossArenaChangeLevel()
        {
            RefreshLevel();
        }

        private void OnCrossArenaEventList()
        {
            bool showAdventureEvent = mgr.AdventureEventMsgs.Count > 0;
            EventIcon1_ButtonEx.gameObject.SetActiveEx(showAdventureEvent);
            if (showAdventureEvent)
            {
                int itemId = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.GameConfig>()["id"][1].contestarenaeventshowreward[1];
                string iconStr = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.Item>()["id"][itemId].icon;
                AdventureEventIcon.SetSprite(iconStr);

                var eventMsgs = mgr.AdventureEventMsgs.Values.ToList();
                if (eventMsgs != null && eventMsgs.Count > 0)
                {
                    OnSetAdventureReward(LogicConfigManager.Instance.CrossArenaEvent_id[eventMsgs[0].EventId]);
                }
            }
            // EventIcon2_ButtonEx.gameObject.SetActiveEx(mgr.PassThroughEventMsgs.Count > 0);
            var hasTenEvent = mgr.CanTenWinningCount > 0;
            NPCChatBubble_HorizontalLayoutGroup.gameObject.SetActive(hasTenEvent);
            if (hasTenEvent && mgr.IsTenWinningBossMsg == false)
            {
                ShowTenWinningBossEvent();
                mgr.IsTenWinningBossMsg = true;
            }
        }

        private async void OnCrossArenaWeekBoxReward()
        {
            await Awaiters.Until(()=>
            {
                return GameDocument.Instance.UIManager.GetUIViewShowing<CommGetView>() == null;
            });
            OnClickWeekBox();
        }

        // private void OnTablePlayerDefChanged()
        // {
        //     MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[1800032],
        //         MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL,
        //         (it) =>
        //         {
        //             if (it == MessageBox.MessageBoxStyleFlag.BTN_CANCEL)
        //             {
        //                 mgr.ReqCrossArenaAttack(-1, null);
        //             }
        //         }, GameDocument.Instance.StrLib[8727]);
        // }

        private void OnCrossArenaMatching()
        {
            // RefreshMatchingTime();
        }

        private void Exit()
        {
            Hide();
            mgr.PlayerHandle.Stop();         
            if (!mgr.IsQueuing())
            {
                mgr.ReqCrossArenaClose();
            }

            mgr.IsInUI = false;
        }
        #region 擂台按钮

        private void OnClickBack()
        {
            if (GameDocument.Instance.CompareFightManager.SelfRoom != null)
            {
                GameDocument.Instance.UIManager.ShowUI<CompareFightErrorView>().SetQuitAction(Exit);
                return;
            }
            
            Exit();
        }
        private void OnClickGodOfWar()
        {
            //战神
            GameDocument.Instance.UIManager.ShowUI<GodOfWarListView>();
        }

        private void OnClickTeamCp()
        {
            //组队玩法
            GameDocument.Instance.CrossArenaCPManager.EnterCP();
        }

        private void OnClickCrazyFight()
        {
            GameDocument.Instance.UIManager.ShowUI<CrazyDuelView>();
        }

        private void OnClickPeak()
        {
            //巅峰赛
            GameDocument.Instance.CrossArenaTopPlayManager.EnterTopPlayerView();
        }

        private async void OnClickFight()
        {
            // 切磋
            bool b = await GameDocument.Instance.CompareFightManager.InitCompareFight();
            if (b)
            {
                GameDocument.Instance.UIManager.ShowUI<CompareFightView>();
            }
        }

        private async void OnClickMission()
        {
            //任务
            bool b = await GameDocument.Instance.CrossArenaTaskManager.InitCrossArenaTask();
            if (b)
            {
                GameDocument.Instance.UIManager.ShowUI<CrossArenaTaskView>();
            }
        }

        private void OnClickAchiev()
        {
            //成就
            GameDocument.Instance.UIManager.ShowUI<CrossArenaHonorView>();
        }

        private void OnClickShop()
        {
            //商店
            CrossArenaShopView.ShowShop(ShopTypeEnum.SteCrossArena);
        }

        private async void OnClickReward()
        {
            bool b = await GameDocument.Instance.OfferRewardManager.InitOfferReward();
            if (b)
            {
                GameDocument.Instance.UIManager.ShowUI<OfferRewardView>();
            }
        }

        private void OnClickTeam()
        {
            var view = GameDocument.Instance.UIManager.ShowUI<PrepareWar>();
            view.SetEnterType(BattleSubTypeEnum.BsteMatchArenaLeitai, TeamTypeEnum.TteMatchArenaLeiTai);
        }

        private async void OnClickHonor()
        {
            var response = await mgr.ReqCrossArenaGradePanel();
            GameDocument.Instance.UIManager.ShowUI<ContestArenaHonorView>().SetData(response);
        }

        private void OnClickQuick()
        {
            GameDocument.Instance.UIManager.ShowUI<ContestArenaQueueView>();
        }

        private void OnClickChat()
        {
            //聊天
            GameDocument.Instance.UIManager.ShowUI<ChatMessageView>().SetChannel(GameDocument.Instance.ChatManager.LeiTaiChannel);
        }

        private void OnClickEvent1()
        {
            OnCrossArenaEventList();
            if (mgr.AdventureEventMsgs.Count == 0)
            {
                return;
            }
            GameDocument.Instance.UIManager.ShowUI<ContestArenaEventView>().SetData(mgr.AdventureEventMsgs.Values.ToList());
        }

        // private void OnClickEvent2()
        // {
        //     OnCrossArenaEventList();
        //     if (mgr.PassThroughEventMsgs.Count == 0)
        //     {
        //         return;
        //     }
        //     GameDocument.Instance.UIManager.ShowUI<ContestArenaEventView>().SetData(mgr.PassThroughEventMsgs.Values.ToList());
        // }        
        private void OnClickNpcRole()
        {
            GameDocument.Instance.UIManager.ShowUI<ContestArenaNpcTipView>();
        }

        private void OnClickSceneLevelUp()
        {
            GameDocument.Instance.UIManager.ShowUI<ContestArenaSceneLevelUpView>();
        }

        private async void OnClickWeekBox()
        {
            var response = await mgr.ReqCrossArenaWeekBoxPanel();
            GameDocument.Instance.UIManager.ShowUI<ContestArenaWeekBoxView>().SetData(response);
        }

        private void OnClickSelfAvatar()
        {
            GameDocument.Instance.UIManager.ShowUI<RoleInfo>().SetToggle(2);
        }

        private void OnSetAdventureReward(Excel.CrossArenaEvent currentEvent)
        {
            ContestArenaExeType currentExeType = (ContestArenaExeType)currentEvent.exetype;
            AdventureRewardNode.gameObject.SetActiveEx(currentExeType == ContestArenaExeType.Reward || currentExeType == ContestArenaExeType.EitherOr);
        }

        private void OnTaskRedPoint(bool show)
        {
            TaskRedPoint.gameObject.SetActive(show);
        }

        // private void OnClickMatchingClose()
        // {
        //     mgr.ReqCrossArenaAttack(-1,OnMatchingExitSuccess);
        // }
        //
        // private void OnMatchingExitSuccess()
        // {
        //     TipsView.ShowTipsView(82014);
        //     // RefreshMatchingTime();
        // }        
        #endregion

        #region 对象池相关

        public ContestArenaViewTable PoolGetTablePrefab(Transform parent)
        {
            if (viewTableClone == null)
            {
                viewTableClone = CreateChildController<ContestArenaViewTable>(UIControllerBase.AssetList.ContestArenaTable, GOPool.transform);
                viewTableClone.gameObject.SetActiveEx(false);
                // viewTableClone.gameObject.transform.localPosition = new Vector3(0,3000,0);
            }

            var go = tableObjPool.Get(viewTableClone.gameObject, parent);
            if (go == null)
            {
                return null;
            }

            go.SetActiveEx(true);
            return go.GetController<ContestArenaViewTable>(this);
        }
        
        private void OnEventFightResult(object arg1, object arg2)
        {
            BattleSubTypeEnum battleSubType = (BattleSubTypeEnum)arg1;
            if (battleSubType != BattleSubTypeEnum.BsteMatchArenaLeitai)
            {
                return;
            }
            PetFightSettleView.FightResult fightResult = (PetFightSettleView.FightResult)arg2;

            mgr.IsLoseGuide = fightResult != PetFightSettleView.FightResult.Win;
        }
        
        public void PoolRemoveTablePrefab(ContestArenaViewTable viewTable)
        {
            if (tableObjPool == null)
            {
                return;
            }
            tableObjPool.Release(viewTable.gameObject);
        }

        public ContestArenaViewPlayer PoolGetPlayerPrefab(Transform parent)
        {
            if (viewPlayerClone == null)
            {
                viewPlayerClone = CreateChildController<ContestArenaViewPlayer>(UIControllerBase.AssetList.ContestArenaPlayer, GOPool.transform);
                viewPlayerClone.gameObject.name = "PlayerClone";
                viewPlayerClone.gameObject.SetActiveEx(false);
            }

            var go = tableObjPool.Get(viewPlayerClone.gameObject, parent);
            if (go == null)
            {
                return null;
            }

            go.SetActiveEx(true);
            return go.GetController<ContestArenaViewPlayer>(this);
        }

        public void PoolRemovePlayerPrefab(ContestArenaViewPlayer viewPlayer)
        {
            if (tableObjPool == null)
            {
                return;
            }
            tableObjPool.Release(viewPlayer.gameObject);
        }
        #endregion

        
        public void RevertUI()
        {
            mgr.ReqCrossArenaInfo();
            ScreenCtrl.RevertUI();
        }
    }
}