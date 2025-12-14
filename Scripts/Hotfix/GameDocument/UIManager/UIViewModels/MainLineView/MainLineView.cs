using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using GPCommon;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using System.Linq;
using ETHotfix.Proto;
using System;
using ETHotfix.GameManager;
using ILRuntime.Runtime;

namespace ETHotfix
{
    [UIViewModel("MainLineView", EnumUIType.Page)]
    public partial class MainLineView : UIViewModelBase, IUIUpdator
    {
        private Tweener doMove;
        private bool isShow = true;
        public MainLineViewMapNode Map;
        private int iChapterId;
        private GPCommon.Timer timer;
        private Vector3 vector = new Vector3(0, 0, 90);
        private TweenerCore<Vector3, Vector3, VectorOptions> doRotatoin;
        private float ShowPos;
        private GPCommon.Timer EnemyIntrusiontimer;
        private GPCommon.Timer trainingEndTimer;

        public bool readyShowFirstPay; //TODO : 表示当前通关关卡ID是否等于Gameconfig配置ID 
        public override CommonTools.BroadcastType broadcastType => base.broadcastType | CommonTools.BroadcastType.EMS_MainLine;
        protected override void OnAwake()
        {
            ShowPos = TopBtn_Image.rectTransform.localPosition.x;
            MainLineHookRewardViewItem1_MainLineHookRewardViewItem.SetType(Proto.RewardTypeEnum.RteGold);
            MainLineHookRewardViewItem2_MainLineHookRewardViewItem.SetType(Proto.RewardTypeEnum.RteItem);
            MainLineHookRewardViewItem3_MainLineHookRewardViewItem.SetType(Proto.RewardTypeEnum.RteExp);
            //MainLineHookRewardViewItem3.gameObject.SetActive(false);
            Map = null;
            BackBtn_ButtonEx.onClick.Add(() =>
            {
                if (GameDocument.Instance.UIManager.IsLastPage(this))
                {
                    GameDocument.Instance.UIManager.ShowUI<MainView>();
                }
                else
                {
                    Hide();
                }
            });
            RankBtn_ButtonEx.onClick.Add(() =>
            {
                //var plots = GameDocument.Instance.MainLineManager.PlotConfig.ToList();
                //var plotIds = plots.Where(s => s.id > 0).Select(s => s.id).ToList();
                UniversalRankView.Invoke(EnumRankingType.ErtMainLine);
                //GameDocument.Instance.UIManager.ShowUI<MainLineRankView>();

            });

            QuickHookBtn_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<MainLineQuickHook>();

            });
            RewardBtn_ButtonEx.onClick.Add(() =>
            {
                // GameDocument.Instance.UIManager.ShowUI<MainLineHookReward>();
                GameDocument.Instance.UIManager.ShowUI<MainLineHookDesc>();
            });
            InfoBtn_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<MainLineHookDesc>();

            });

            MapBtn_ButtonEx.onClick.Add(async () =>
           {
               //GameDocument.Instance.UIManager.ShowUI<WorldMapView>();
               await SceneSwitcher.BeginSwitchUIOnly<WorldMapView>(LoadingView.ViewStyle.Cloud, LoadingView.ViewSubStyle.None, async (setProgress) =>
              {
                  setProgress(0.5f);
                  await Awaiters.NextFrame;
                  setProgress(1f);
                  await Awaiters.NextFrame;
              });
           });

            Pet_ButtonEx.onClick.Add(() =>
            {
                TargetManager.GoToView(TargetView.PetPackage);
            });

            Prepare_ButtonEx.onClick.Add(() => { GameDocument.Instance.UIManager.ShowUI<PrepareWar>().SetEnterType(BattleSubTypeEnum.BsteMainLineCheckPoint, TeamTypeEnum.TteCommon); });

            RectMaskbtn_ButtonEx.onClick.Add(() =>
            {
                //GameDocument.Instance.UIManager.ShowUI<CommentView>().SetData( CommentTypeEnum.CteMainLine,1);
                if (isShow)
                {
                    doRotatoin?.Kill();
                    doRotatoin = ILDotween.To(
                        () => vector,
                        (value) =>
                        {
                            vector = value;
                            RectMaskImage_Image.transform.SetRotatoin(value.x, value.y, value.z);
                        },
                         Vector3.zero,
                        0.5f
                        );
                    doMove?.Kill();

                    doMove = TopBtn_Image.rectTransform.DOLocalMoveX((TopBtn_Image.rectTransform.localPosition.x + TopBtn_Image.rectTransform.rect.width), 0.5f);
                    doMove.OnCompleteEx(() =>
                    { isShow = false; });

                }
                else
                {
                    doRotatoin?.Kill();
                    doRotatoin = ILDotween.To(
                        () => vector,
                        (value) =>
                        {
                            RectMaskImage_Image.transform.SetRotatoin(value.x, value.y, value.z);
                            vector = value;
                        },
                         new Vector3(0, 0, -180),
                    0.5f
                        );
                    doMove?.Kill();
                    doMove = TopBtn_Image.rectTransform.DOLocalMoveX(ShowPos, 0.5f);
                    doMove.OnCompleteEx(() => { isShow = true; });
                }
            });

            EnemyIntrusion_ButtonEx.onClick.Add(() =>
            {
                if (GameDocument.Instance.ActivityManager.EnemyIntrusionActivity.State == GameManager.Activity.EnumActivityState.Activiting)
                {
                    GameDocument.Instance.UIManager.ShowUI<EnemyIntrusionView>();
                }
                else
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[343]);
                }
            });
            
            TaskBtn_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<MainLinePlotTaskView>().SetData
              (GameDocument.Instance.MainLineManager.CurChapterId, GameDocument.Instance.MainLineManager.CurKeyNodeId);
            });

            EpisodeBtn_ButtonEx.onClick.Add(()=> 
            {
                GameDocument.Instance.UIManager.ShowUI<MainLineEpisodeView>().SetData();
            });

        }

        protected override void OnShow()
        {
            GameDocument.Instance.TrainingManager.action_ShowMainlineView?.Invoke();
            if (isShow == false)
            {
                RectMaskbtn_ButtonEx.onClick.Invoke();
            }
            EventManager.Regist(HotfixEventId.TrainingOpenInfo, OnTrainingOpenInfo);

            EffectImageGo.gameObject.SetActive(false);
            if (GameDocument.Instance.MainLineManager.StartOnHookTime != CommonTools.BaseTime &&
                GameDocument.Instance.MainLineManager.MainLineHookCheckNode != 0)
            {
                RewardTime_Text.gameObject.SetActive(true);
                MainLineManager_OnSettleOnHookRewardUpdate();
            }
            else
            {
                RewardTime_Text.gameObject.SetActive(false);
            }
            NextpOpt_Image.gameObject.SetActive(false);
            Raycastmask_SimpleRaycast.enabled = false;
            GameDocument.Instance.EnemyIntrusionManager.OnForInvStatus += EnemyManager_OnForInvStatus;
            GameDocument.Instance.MainLineManager.OnSettleOnHookRewardUpdate += MainLineManager_OnSettleOnHookRewardUpdate;
            activityText.text = string.Empty;
            CurrencyBar.SetType(GameManager.MoneyType.Gold);
            CurrencyBar1.SetType(GameManager.MoneyType.Diamond);
            iChapterId = GameDocument.Instance.MainLineManager.ShowChapterId;
            if (GameDocument.Instance.MainLineManager.NewUnLockChapterId.Contains(iChapterId))
            {
    
                if (GameDocument.Instance.MainLineManager.ChapterPassCheckPointConfig.ContainsKey(GameDocument.Instance.MainLineManager.ReallyOldChapterId))
                {
                    iChapterId = GameDocument.Instance.MainLineManager.ReallyOldChapterId;
                }

               // NextpOpt_Image.gameObject.SetActive(GameDocument.Instance.MainLineManager.AllEvents.Count > 0);
            }
            //if (GameDocument.Instance.MainLineManager.NewUnLockChapterId.Contains(iChapterId))
            //{
            //    var config = GameDocument.Instance.MainLineManager.GetConfigByMainLineMissionId(iChapterId);
            //    if (config != null)
            //    {
            //        GameDocument.Instance.UIManager.ShowUI<MainLineBarrageView>().SetData(config.comics, -iChapterId);
            //    }
            //    GameDocument.Instance.MainLineManager.NewUnLockChapterId.Remove(iChapterId);
            //}
            var chaptConfig = GameDocument.Instance.MainLineManager.GetConfigByMainLineMissionId(iChapterId);
            if (Map == null && chaptConfig != null)
            {
                Map = CreateChildController<MainLineViewMapNode>(chaptConfig.mapres, MapNode.transform);
            }
            else
            {
                if (Map != null && Map.ChapterId != iChapterId)
                {
                    Map.ClearAll();
                    Map.Dispose();
                    Map = CreateChildController<MainLineViewMapNode>(chaptConfig.mapres, MapNode.transform);
                }
            }

            if (Map != null)
            {
                Map.LogicMap(iChapterId);
                if (GameDocument.Instance.MainLineManager.AllEvents.Count > 0)
                {
                    Map.MainLineAnimManager(GameDocument.Instance.MainLineManager.AllEvents);
                }
                GameDocument.Instance.MainLineManager.CurEventConfig.LoadConditonEffect(iChapterId);
            }
            EnemyManager_OnForInvStatus(GameDocument.Instance.EnemyIntrusionManager.StatusEnum);
            var curTeamInfo = GameDocument.Instance.PrepareWarManager.TeamInfos[GameDocument.Instance.PrepareWarManager.Selection];
            PrepareEmptySlotController.SetTeamNum(curTeamInfo.TeamNum);
            EpisodeBtn_ButtonEx.gameObject.SetActive(GameDocument.Instance.MainLineEpisodeManager.EpisodeInfos.Count>1);

            OnTrainingOpenInfo();
        }
        
        private void OnTrainingOpenInfo()
        {
            TrainingBtns_UIControlPool.UpdateList<TrainingOpenInfo,MainLineViewTrainingBtn>(GameDocument.Instance.TrainingManager.OpenMapInfos);
        }
        
        private void EnemyManager_OnForInvStatus(ForeignInvasionStatusEnum statusEnum)
        {
            EnemyIntrusion_ButtonEx.gameObject.SetActive(statusEnum == ForeignInvasionStatusEnum.FiseFirstStage ||
                statusEnum == ForeignInvasionStatusEnum.FiseSecondStage ||
                statusEnum == ForeignInvasionStatusEnum.FiseTransition ||
                statusEnum == ForeignInvasionStatusEnum.FisePrepare);
            if (statusEnum == ForeignInvasionStatusEnum.FisePrepare)
            {
                //EnemyIntrusion_ButtonEx.interactable = false;
                EnemyIntrusiontimer.TryKill();
                var timespan = GameDocument.Instance.EnemyIntrusionManager.ReadyEndTime - CommonTools.ServerTime;
                ShowEnemyIntrusionTime(GameDocument.Instance.EnemyIntrusionManager.ReadyEndTime, 343);
            }
            else if (statusEnum == ForeignInvasionStatusEnum.FiseFirstStage ||
                statusEnum == ForeignInvasionStatusEnum.FiseSecondStage ||
                statusEnum == ForeignInvasionStatusEnum.FiseTransition)
            {
                //  EnemyIntrusion_ButtonEx.interactable = true;
                ShowEnemyIntrusionTime(GameDocument.Instance.ActivityManager.EnemyIntrusionActivity.ActivityTime.end, 344);
            }
        }

        private void MainLineManager_OnSettleOnHookRewardUpdate()
        {
            var timeSpace = CommonTools.ServerTime - GameDocument.Instance.MainLineManager.StartOnHookTime;
            var Maxhour = GameDocument.Instance.PlayerManager.VipAddition.onhooktime;
            timer.TryKill();
            if (timeSpace.TotalHours < Maxhour)
            {
                var totalSpan = new System.TimeSpan(Maxhour, 0, 0);
                timer = GPCommon.Timer.Repeat((float)totalSpan.TotalSeconds, 1f, ShowTime);
            }

            ShowTime();
        }

        private void ShowTextChange()
        {
            long Previousgold, Previousexp, PreviousitemNum;
            HookRes(GameDocument.Instance.MainLineManager.PreviousHookCheckNode, out Previousgold, out Previousexp, out PreviousitemNum);

            long gold, exp, itemNum;
            HookRes(GameDocument.Instance.MainLineManager.MainLineHookCheckNode, out gold, out exp, out itemNum);

            if (gold - Previousgold > 0)
            {
                FlyTextUtils.StartFly(addText1_LocalizationText.gameObject, $"+{gold - Previousgold}");
            }
            if (itemNum - PreviousitemNum > 0)
                FlyTextUtils.StartFly(addText2_LocalizationText.gameObject, $"+{itemNum - PreviousitemNum }");
            if (exp - Previousexp > 0)
            {
                FlyTextUtils.StartFly(addText3_LocalizationText.gameObject, $"+{exp - Previousexp }");
            }
        }

        private static void HookRes(int iHookCheckNode, out long gold, out long exp, out long itemNum)
        {
            List<RewardView> addition = CommonTools.GetRewardView(GameDocument.Instance.PlayerManager.VipAddition.onhookexaddtion);
            var Config = GameDocument.Instance.MainLineManager.GetConfigByNodePointId(iHookCheckNode);
            gold = 0;
            exp = 0;
            itemNum = 0;
            if (Config != null)
            {
                var resRewardList = CommonTools.GetRewardView(Config.onhookresourceoutput);
                foreach (var item in resRewardList)
                {
                    switch (item.Type)
                    {
                        case Proto.RewardTypeEnum.RteGold:
                            gold += item.Num;
                            break;
                        case Proto.RewardTypeEnum.RteItem:
                            if (item.Id == 1014)
                            {
                                itemNum += item.Num;
                            }
                            break;
                        case Proto.RewardTypeEnum.RteExp:
                            exp += item.Num;
                            break;
                    }
                }
            }
            var pinfo = addition.FirstOrDefault(s => s.Type == RewardTypeEnum.RteGold);
            if (pinfo != null)
            {
                gold = (int)(gold * (1 + pinfo.Num / 100.0f));
            }
            var pinfo3 = addition.FirstOrDefault(s => s.Type == RewardTypeEnum.RteItem);
            if (pinfo3 != null)
            { itemNum = (int)(itemNum * (1 + pinfo3.Num / 100.0f)); }

            var pinfo4 = addition.FirstOrDefault(s => s.Type == RewardTypeEnum.RteExp);
            if (pinfo4 != null)
            { exp = (int)(exp * (1 + pinfo4.Num / 100.0f)); }
        }

        public IEnumerator AnimOver()
        {
            if (GameDocument.Instance.MainLineManager.NewUnLockChapterId.Count > 0)
            {
                GameDocument.Instance.MainLineManager.NewUnLockChapterId.Remove(GameDocument.Instance.MainLineManager.NewUnLockChapterId[0]);
                TargetManager.GoToView(TargetView.MainLine);
            }
            Raycastmask_SimpleRaycast.enabled = false;
            //NextpOpt_Image.gameObject.SetActive(GameDocument.Instance.MainLineManager.NewUnLockChapterId.Count > 0 && GameDocument.Instance.MainLineManager.AllEvents.Count > 0);
            //GameDocument.Instance.PlayerManager.ShowLevelUpView();
            yield return new WaitUntil(() =>
            {
                var mainLinePassView = GameDocument.Instance.UIManager.GetUIViewModel<LevelUpView>();
                var fuctionView = GameDocument.Instance.UIManager.GetUIViewModel<FunctionOpenView>();

                return (mainLinePassView == null || mainLinePassView.UIState != EnumViewState.Shown) && (fuctionView == null || fuctionView.UIState != EnumViewState.Shown);
            });
            if (readyShowFirstPay)
            {
                var firstPayAct = GameDocument.Instance.ActivityManager.FirstPayActivity;
                if (firstPayAct != null && (!firstPayAct.IsCumuPayEnable || !firstPayAct.IsFirstPayEnable))
                {
                    GameDocument.Instance.UIManager.ShowWindowWithSequence<FirstPayView>();
                }
            }
            if (GameDocument.Instance.MainLineManager.IsPass)
            {
                EventManager.Dispatch(HotfixEventId.MainlineStageClearByUI);
            }
            GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.CheckShowOpenFlag();
            ShowTextChange();
            //EventManager.Dispatch(HotfixEventId.SpecifyMainlineStageClear, iChapterId.ToString());
        }
        public void OnUpdate()
        {
            if (Map != null)
            {
                Map.UpdateShowItem();
            }
            if (Map != null && GameDocument.Instance.MainLineManager.MainLineProgressesList.Count > 0)
            {
                try
                {
                    // Debug.Log("AllEvents:" + GameDocument.Instance.MainLineManager.AllEvents.Count);
                    if (GameDocument.Instance.MainLineManager.AllEvents.Count == 0)
                    {
                        var pro = GameDocument.Instance.MainLineManager.MainLineProgressesList[0];
                        // Debug.Log("当前处理的消息:" + Newtonsoft.Json.JsonConvert.SerializeObject(pro));
                        GameDocument.Instance.MainLineManager.AllEvents = GameDocument.Instance.MainLineManager.differenceMainline(pro);
                        if (DebugConsole.NeedToLog)
                        {
                            foreach (var item in GameDocument.Instance.MainLineManager.AllEvents)
                            {
                                Debug.Log($"3======{item.Item1},{item.Item2},{item.Item3}");
                            }
                        }
                        Map.MainLineAnimManager(GameDocument.Instance.MainLineManager.AllEvents);
                        GameDocument.Instance.MainLineManager.MainLineProgressesList.Remove(pro);
                    }
                }
                catch (Exception e)
                {
                    Debug.Log(e);
                }

            }
        }

        private void ShowEnemyIntrusionTime(DateTime date, int strIndex)
        {
            var timespan = date - CommonTools.ServerTimeByTimeZone;
            EnemyIntrusiontimer.TryKill();
            if (timespan.TotalSeconds > 0)
            {
                EnemyIntrusionTime_Text.text = timespan.ToStr(ShowTimeType.AutoHourMinuteSecond).ColoredByUse(ByUseColor.Normal);
            }
            EnemyIntrusiontimer = GPCommon.Timer.Repeat((float)timespan.TotalSeconds, 1f, () =>
            {
                timespan = date - CommonTools.ServerTimeByTimeZone;
                EnemyIntrusionTime_Text.text = timespan.ToStr(ShowTimeType.AutoHourMinuteSecond).ColoredByUse(ByUseColor.Normal);

            });
            EnemyIntrusionTip_LocalizationText.text = GameDocument.Instance.StrLib[strIndex];
        }

        private void ShowTime()
        {
            RewardTime_Text.gameObject.SetActive(!GameDocument.Instance.PlayerManager.FunctionLockStatus(Proto.EnumFunction.AutoOnHook));
            if (GameDocument.Instance.PlayerManager.FunctionLockStatus(Proto.EnumFunction.AutoOnHook))
            {
                timer.TryKill();
                return;
            }
            if (gameObject == null)
            {
                Debug.Log($"MainLineView");
                timer.TryKill();
                return;
            }
            var Maxhour = GameDocument.Instance.PlayerManager.VipAddition.onhooktime;
            var timeSpace = CommonTools.ServerTime - GameDocument.Instance.MainLineManager.StartOnHookTime;
            if (timeSpace.TotalHours >= 3)
            {
                ui_guajibaoxiang.Play("ui_guajibaoxiang_02");
            }
            else if (timeSpace.TotalHours >= 6)
            {
                ui_guajibaoxiang.Play("ui_guajibaoxiang_03");
            }
            else
            {
                ui_guajibaoxiang.Play("ui_guajibaoxiang_01");
            }
            if (timeSpace.TotalHours < Maxhour)
            {

                RewardTime_Text.text = timeSpace.ToStr(ShowTimeType.AutoHourMinuteSecond).ColoredByUse(ByUseColor.Normal);
                GameDocument.Instance.RedNoticeManager.SetNodeStateFalse(RedTreeNodeName.MAINLINEQUICKHOOK_LEAF);
            }
            else
            {
                RewardTime_Text.text = ($"{Maxhour:00}:00").ColoredByUse(ByUseColor.Insufficient);
            }
        }
        protected override void OnHide()
        {
            //if (map != null)
            //    map.Dispose();
            //map = null;
            timer.TryKill();
            EnemyIntrusiontimer.TryKill();
            trainingEndTimer?.TryKill();
            trainingEndTimer = null;
            //GameDocument.Instance.MainLineManager.OnMainLineUpdate -= MainLineManager_OnMainLineUpdate;
            GameDocument.Instance.MainLineManager.OnSettleOnHookRewardUpdate -= MainLineManager_OnSettleOnHookRewardUpdate;
            GameDocument.Instance.EnemyIntrusionManager.OnForInvStatus -= EnemyManager_OnForInvStatus;
            StopAllCoroutines();
            GameDocument.Instance.MainLineManager.CurEventConfig.ReleaseEffect(iChapterId);
            EventManager.UnRegist(HotfixEventId.TrainingOpenInfo, OnTrainingOpenInfo);
        }

        public bool GetStageEnableToFight(int mainlineStageId)
        {
            if (Map != null)
            {
                if (Map.mainLineItems.ContainsKey(mainlineStageId))
                {
                    return Map.mainLineItems[mainlineStageId].MainLineItemIsBattle;
                }
                if (Map.mainLineBoxItems.ContainsKey(mainlineStageId))
                {
                    return Map.mainLineBoxItems[mainlineStageId].MainLineItemIsBattle;
                }
            }
            return false;
        }

        public bool MainCameraMove(NewbeeVector2Int pos)
        {
            if (Map != null)
            {
                Map.MovePos(pos.x, pos.y);
                return true;
            }
            return false;
        }
    }


}
