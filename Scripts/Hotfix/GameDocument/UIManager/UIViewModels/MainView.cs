using Excel;
using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using DG.Tweening;
using System.Linq;
using ETHotfix.GameManager;
using System;
using ETHotfix.Proto;
using GPCommon;
using Timer = GPCommon.Timer;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using static CommonTools;
using Jing.ULiteWebView;
using GPPlatform;

namespace ETHotfix
{
    [UIViewModel("MainView", EnumUIType.Page)]
    public partial class MainView : UIViewModelBase
    {
        int level = 1;
        private bool isShow = true;
        private float ShowPos;
        private Timer _timer;
        private TweenerCore<Vector3, Vector3, VectorOptions> doRotatoin;
        private Tweener doMove;
        private Tweener doAlpha;
        public override BroadcastType broadcastType => BroadcastType.EMS_AllScene | BroadcastType.EMS_MainScene |
            BroadcastType.EMS_DrawCard | BroadcastType.EMS_RuneTrueTreasure | BroadcastType.EMS_TheWar;

        private FunctionType[] AllfunctionType;

        private List<ForeignInvasionController> invasionControllers = new List<ForeignInvasionController>();


        protected override void OnAwake()
        {
            AdaptiveImage();
            AllfunctionType = gameObject.GetComponentsInChildren<FunctionType>();

            Mask.Visible = false;
            ShowPos = TopBtn_Image.rectTransform.localPosition.x;
            PetButton_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<PetPackageMainUI>();
            });

            ArtifactButton_ButtonEx.onClick.Add(() => TargetManager.GoToView(TargetView.Artifact));
            ArtifactButton_FunctionType.onClick.Add(() =>
            {
                CommonTools.FunctionUnLcokTips(ArtifactButton_FunctionType.enumType);
            });

            //QualifyingBtn_FunctionType.onClick.Add(() =>
            //{
            //    CommonTools.FunctionUnLcokTips(QualifyingBtn_FunctionType.enumType);
            //});

            WheelButton_ButtonEx.onClick.Add(() => GameDocument.Instance.UIManager.ShowUI<WheelView>());

            BattleButton_ButtonEx.onClick.Add(async () =>
            {
                //GameDocument.Instance.UIManager.ShowUI<MistPointGoldStoneView>();
                TargetManager.GoToView(TargetView.MainLine);
                //GameDocument.Instance.UIManager.ShowUI<MainLineBarrageView>();
            });

            FeatBtn_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<FeatView>();
            });

            MinecraftButton_ButtonEx.onClick.Add(async () =>
            {
                //GameDocument.Instance.MinecraftManager.BeginJoinMinecraft();
                //GameDocument.Instance.FarmManager.EnterFarmMine();
                GameDocument.Instance.StoneRiftManager.Enter();
            });
            MinecraftButton_FunctionType.onClick.Add(() =>
            {
                CommonTools.FunctionUnLcokTips(MinecraftButton_FunctionType.enumType);
            });

            SignInButton_ButtonEx.onClick.Add(() =>
            {
                // GameDocument.Instance.UIManager.ShowUI<CumuSignInView>();
                GameDocument.Instance.ActivityManager.ShowAcitivty(GameDocument.Instance.ActivityManager.SevenDayActivity);
            });
            FirstPayBtn_ActivityIndependentCtrlBtn.SetInfo(()=>GameDocument.Instance.ActivityManager.FirstPayActivity, TargetView.FirstPayView);
            RechargeButton_ButtonEx.onClick.Add(async () =>
            {
                TargetManager.GoToView(TargetView.Recharge);
            });

            Avatar.OnClick += () => GameDocument.Instance.UIManager.ShowUI<RoleInfo>();

            BtnMail_ButtonEx.onClick.Add(() => GameDocument.Instance.UIManager.ShowUI<MailView>());

            PrepareButton_ButtonEx.onClick.Add(() =>
            {
                var view = GameDocument.Instance.UIManager.ShowUI<PrepareWar>();
                if (view != null)
                {
                    view.SetEnterType(BattleSubTypeEnum.BsteMainLineCheckPoint, TeamTypeEnum.TteCommon);
                }
            });


            TaskButton_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<MissionView>();
            });

            PackButton_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<BagView>();
            });

            RuneButton_ButtonEx.onClick.Add(() => { GameDocument.Instance.UIManager.ShowUI<PetRuneView>(); });
            RuneButton_FunctionType.onClick.Add(() => CommonTools.FunctionUnLcokTips(RuneButton_FunctionType.enumType));

            EndlessSpire_ButtonEx.onClick.Add(() =>
            {
                TargetManager.GoToView(TargetView.EndlessSpire);
            });
            EndlessSpire_FunctionType.onClick.Add(() =>
            {
                CommonTools.FunctionUnLcokTips(EndlessSpire_FunctionType.enumType);
            });

            MistButton_ButtonEx.onClick.Add(OnClickMistButton);
            MistButton_FunctionType.onClick.Add(() =>
            {
                CommonTools.FunctionUnLcokTips(MistButton_FunctionType.enumType);
            });

            PetDelegate_ButtonEx.onClick.Add(() => { GameDocument.Instance.UIManager.ShowUI<PetDelegateMainView>(); });
            PetDelegate_FunctionType.onClick.Add(() => CommonTools.FunctionUnLcokTips(PetDelegate_FunctionType.enumType));

            BtnFriends_ButtonEx.onClick.Add(() => GameDocument.Instance.UIManager.ShowUI<FriendView>());

            BtnChat_ButtonEx.onClick.Add(() => GameDocument.Instance.UIManager.ShowUI<ChatMessageView>().SetChannel(null));

            ThePatrol_ButtonEx.onClick.Add(() =>
            {
                //GameDocument.Instance.PatrolManager.PatrolIfFinishRequest();
                // GameDocument.Instance.UIManager.ShowUI<ThePatrolEnterView>();
                TargetManager.GoToView(TargetView.CrossArena);
            });
            ThePatrol_FunctionType.onClick.Add(() =>
            {
                CommonTools.FunctionUnLcokTips(ThePatrol_FunctionType.enumType);
            });


            CourageTrial_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<FunctionExploreView>();
                //TargetManager.GoToView(TargetView.CourageTrial);
            });
            CourageTrial_FunctionType.onClick.Add(() =>
            {
                CommonTools.FunctionUnLcokTips(CourageTrial_FunctionType.enumType);
            });

            BossTower_ButtonEx.onClick.Add(() =>
           {
               TargetManager.GoToView(TargetView.MagicThron);
           });
            BossTower_FunctionType.onClick.Add(() =>
            {
                CommonTools.FunctionUnLcokTips(BossTower_FunctionType.enumType);
            });

            Plan_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<PlanView>();
            });

            BlackMarket_ButtonEx.onClick.Add(() => ShopView.ShowShopByID(ShopTypeEnum.SteBlackMarket));
            BlackMarket_FunctionType.onClick.Add(() => CommonTools.FunctionUnLcokTips(BlackMarket_FunctionType.enumType));

            //进入抽卡UI后，主界面抽卡按钮的气泡消失
            DrawCardButton_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<DrawCardView>();
            });
            DrawCardButton_FunctionType.onClick.Add(() => CommonTools.FunctionUnLcokTips(DrawCardButton_FunctionType.enumType));

            AncientCall_ButtonEx.onClick.Add(() => GameDocument.Instance.UIManager.ShowUI<AncientCallView>());
            AncientCall_FunctionType.onClick.Add(() => CommonTools.FunctionUnLcokTips(AncientCall_FunctionType.enumType));
            AdBonusButton_ButtonEx.onClick.Add(() =>
            // GameDocument.Instance.UIManager.ShowUI<AdBonusBannerView>()
            GameDocument.Instance.ActivityManager.ShowAcitivty(GameDocument.Instance.ActivityManager.AdsActivity)
            );
            //ActivityBtn_ButtonEx.onClick.Add(() => { GameDocument.Instance.UIManager.ShowUI<EnemyIntrusionView>(); });
            ActivityBtn_ButtonEx.onClick.Add(() => { GameDocument.Instance.ActivityManager.ShowAcitivty(null, EnumClientActivityTabType.EcattNormal); });
            WelfareActivitiesBtn_ButtonEx.onClick.Add(() => { GameDocument.Instance.ActivityManager.ShowAcitivty(null, EnumClientActivityTabType.EcattWelfare); });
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
                    doAlpha?.Kill();
                    doAlpha = ILDotween.To(() => TopBtn_CanvasGroup.alpha, (value) => { TopBtn_CanvasGroup.alpha = value; }, 0, 0.5f);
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
            new Vector3(0, 0, -45),
                    0.5f
                        );
                    doMove?.Kill();
                    doAlpha?.Kill();
                    doAlpha = ILDotween.To(() => TopBtn_CanvasGroup.alpha, (value) => { TopBtn_CanvasGroup.alpha = value; }, 1, 0.5f);
                    doMove = TopBtn_Image.rectTransform.DOLocalMoveX(ShowPos, 0.5f);
                    doMove.OnCompleteEx(() => { isShow = true; });
                }
            });
            Vip_ButtonEx.gameObject.SetActive(!GameDocument.Instance.GameConfig.islockvip);
            Vip_ButtonEx.onClick.Add(() =>
            {
                TargetManager.GoToView(TargetView.Vip);
            });
            BtnTimeLimit_ButtonEx.onClick.Add(() =>
            {
                if (GameDocument.Instance.TimeLimitGiftManager.timeLimitGiftInfos.Count > 0)
                {
                    GameDocument.Instance.UIManager.ShowUI<TimeLimitGiftView>().SetData(GameDocument.Instance.TimeLimitGiftManager.timeLimitGiftInfos[0]);
                }

            });

            if (GameDocument.Instance.GameConfig.islockpayment)
            {
                NoPayBtnParent.gameObject.SetActive(false);
                //ActivityBtn_ButtonEx.transform.SetParent(NoPayBtnParent.transform);
                //SignInButton_ButtonEx.transform.SetParent(NoPayBtnParent.transform);
                MonthlyBtn_ButtonEx.transform.SetParent(NoPayBtnParent.transform);
                DailyFristBtn_ButtonEx.transform.SetParent(NoPayBtnParent.transform);
                TimeLimitPurchaseBtn_ButtonEx.transform.SetParent(NoPayBtnParent.transform);
                FirstPayBtn_ButtonEx.transform.SetParent(NoPayBtnParent.transform);
                BtnTimeLimit_ButtonEx.transform.SetParent(NoPayBtnParent.transform);
            }
            ArenaBtn_ButtonEx.onClick.Add(() =>
            {
                TargetManager.GoToView(TargetView.Arena);
            });
            ArenaBtn_FunctionType.onClick.Add(() => CommonTools.FunctionUnLcokTips(ArenaBtn_FunctionType.enumType));
            MonthlyBtn_ButtonEx.onClick.Add(() =>
            {
                // GameDocument.Instance.UIManager.ShowUI<MonthlyCardView>();
                TargetManager.GoToView(TargetView.MonthlyCard);
            });
            if (GameDocument.Instance.ActivityManager.NoviceCreditDataActivity == null)
            {
                NoviceCreditButton_ActivityIndependentCtrlBtn.Hide();
            }
            NoviceCreditButton_ActivityIndependentCtrlBtn.SetInfo(()=>GameDocument.Instance.ActivityManager.NoviceCreditDataActivity, TargetView.NoviceCredit);
            BtnGrowing_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<GrowingUpView>();
            });

            TurntableBtn_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<PetTurntableView>();
            });

            TreasureBtn_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<PetTreasureView>();
            });

            ForeignInvasionBtn_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<ForeignInvasionActivityView>();
            });


            TheWarBtn_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<TheWarEntryView>();

            });
            TheWarBtn_FunctionType.onClick.Add(() =>
            {
                CommonTools.FunctionUnLcokTips(TheWarBtn_FunctionType.enumType);
                // TipsView.ShowTipsView(string.Format(GameDocument.Instance.StrLib[3977], CommonTools.GetUnlockLevel(EnumFunction.TheWar)));
            });


            TimeLimitPurchaseBtn_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<TimeLimitPurchaseView>();
            });

            ApocalypseBlessingBtn_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<ApocalypseBlessingView>();
            });
            RuneTreasureBtn.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<RuneTreasureView>();
            });

            MistMazeBtn.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<MistMazeEntryView>();
            });

            MistGhostBtn.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<MistGhostBusterActivityView>();
            });

            DailyFristBtn_ButtonEx.onClick.Add(async () =>
            {
                GameDocument.Instance.UIManager.ShowUI<DailyFirstRechargeView>();
            });

            BtnWiki_ButtonEx.onClick.Add(() => { GameDocument.Instance.UIManager.ShowUI<WiKiView>(); });

            //GloryRoadButton_ButtonEx.onClick.Add(() =>{  GloryRoadView.ShowView(); });
            // GloryRoadButton_FunctionType.onClick.Add(() => CommonTools.FunctionUnLcokTips(GloryRoadButton_FunctionType.enumType));

            GloryWall_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<HonorWallView>();
            });
            GloryWall_FunctionType.onClick.Add(() => CommonTools.FunctionUnLcokTips(GloryWall_FunctionType.enumType));
            LuckRichManBtn_ButtonEx.onClick.Add(() => LuckRichManView.ShowView());
            QualifyingBtn_ButtonEx.onClick.Add(() => TargetManager.GoToView(TargetView.Qualifying));
            ResourceRecycleButton_ButtonEx.onClick.Add(() => { GameDocument.Instance.UIManager.ShowUI<ResourceRecycleView>(); });

            MapButton_ButtonEx.onClick.Add(OnClickMap);
            CrossArenaButton_ButtonEx.onClick.Add(() =>
            {
                //CrossArenaShopView.ShowShop(ShopTypeEnum.SteCrossArenaVip);
                //GameDocument.Instance.CrossArenaCPManager.EnterCP();
                GameDocument.Instance.UIManager.ShowUI<CrossArenaHonorView>();
            });

            ULiteWebView.Ins.RegistJsInterfaceAction("callUnity", (param) =>
            {
                if (param == "close")
                {
                    ULiteWebView.Ins.Close();
                }
            });
            FestivalBossButton_ActivityIndependentCtrlBtn.SetInfo(()=>GameDocument.Instance.FestivalBossManager.Activity, TargetView.FestivalBoss);
            PetEscapeButton_ActivityIndependentCtrlBtn.SetInfo(() => GameDocument.Instance.PetEscapeManager.Activity, TargetView.PetEscape);
            StarrySkyTreasureBtn_ActivityIndependentCtrlBtn.SetInfo(()=>GameDocument.Instance.StarrySkyTreasureManager.CurActivity, TargetView.StarrySkyTreasure);
        }

     
        private void NewBeeMoveCenter(object arg1)
        {
            GameObject target = (GameObject)arg1;
            var itemCenterPositionInScroll = GetWorldPointInWidget(RearGoScrollView_ScrollRect.GetComponent<RectTransform>(), GetWidgetWorldPoint(target.transform as RectTransform));
            var targetPositionInScroll = GetWorldPointInWidget(RearGoScrollView_ScrollRect.GetComponent<RectTransform>(), GetWidgetWorldPoint(RearGoScrollView_ScrollRect.viewport));
            var difference = targetPositionInScroll - itemCenterPositionInScroll;
            difference.z = 0f;
            var newNormalizedPosition = new Vector2(difference.x / (RearGoScrollView_ScrollRect.content.rect.width - RearGoScrollView_ScrollRect.viewport.rect.width),
            difference.y / (RearGoScrollView_ScrollRect.content.rect.height - RearGoScrollView_ScrollRect.viewport.rect.height));
            newNormalizedPosition.y = 0f;
            newNormalizedPosition = RearGoScrollView_ScrollRect.normalizedPosition - newNormalizedPosition;
            newNormalizedPosition.x = Mathf.Clamp01(newNormalizedPosition.x);
            newNormalizedPosition.y = Mathf.Clamp01(newNormalizedPosition.y);
            if (newNormalizedPosition != RearGoScrollView_ScrollRect.normalizedPosition)
            {
                ILDotween.To(() => RearGoScrollView_ScrollRect.normalizedPosition, x => RearGoScrollView_ScrollRect.normalizedPosition = x, newNormalizedPosition, 0.5f);
            }
        }

        private void OnClickContest()
        {
            // GameDocument.Instance.UIManager.ShowUI<ContestArenaView>();
            TargetManager.GoToView(TargetView.CrossArena);
        }

        private void OnClickMap()
        {
            GameDocument.Instance.UIManager.ShowUI<MapMainView>();
        }

        Vector3 vector = new Vector3(0, 0, -45);
        private void OnClickMistButton()
        {
            GameDocument.Instance.UIManager.ShowUI<MistForestEntry>();
        }

        public void AdaptiveImage()
        {
            var temp = RectMaskBg_Image.rectTransform.offsetMax;
            temp.x = GameDocument.Instance.UIManager.CutoffRange;
            RectMaskBg_Image.rectTransform.offsetMax = temp;
            Canvas.ForceUpdateCanvases();
        }
        protected override void OnShow()
        {
            EventManager.Regist(HotfixEventId.NewbeeMainViewCenter, NewBeeMoveCenter);
            ForeignInvasionNode_SimpleRaycast.raycastTarget = false;
            ForeignInvasionBtn_ButtonEx.gameObject.SetActive(false);
            _timer = GPCommon.Timer.EndlessRepeat(1.0f, TimeUpdate, null);
            TimeUpdate();
            var playerManager = GameDocument.Instance.PlayerManager;
            playerManager.OnNameUpdate += PlayerManager_OnNameUpdate;
            playerManager.OnAvatarUpdate += PlayerManager_OnAvatarUpdate;
            playerManager.OnBorderUpdate += PlayerManager_OnAvatarUpdate;
            playerManager.OnLevelUpdate += PlayerManager_OnLevelUpdate;
            playerManager.OnVipLevelUpdate += PlayerManager_OnVipLevelUpdate;
            playerManager.OnOnTotalAbilityUpdate += PlayerManager_OnOnTotalAbilityUpdate;
            playerManager.OnFunctionAnimUpdate += PlayerManager_OnFunctionAnimUpdate;
            GameDocument.Instance.ApocalypseBlessingManager.OnMissionDataInited += ApocalypseBlessingManager_OnMissionDataInited;
            GameDocument.Instance.DailyFirstRechargeManager.InitAction += DailyFirstRechargeManager_InitAction;
            GameDocument.Instance.ForeignInvasionManager.OnForInvStatus += ForeignInvasionManager_OnForInvStatus;
            var EnemyManager = GameDocument.Instance.EnemyIntrusionManager;
            EnemyManager.OnForInvStatus += EnemyManager_OnForInvStatus;
            GameDocument.Instance.TimeLimitGiftManager.OnTimeLimitGiftUpdate += TimeLimitGiftManager_OnTimeLimitGiftUpdate;
            GameDocument.Instance.ActivityManager.ActivityInit += ActivityManager_ActivityInit;
            SignInButton_ButtonEx.gameObject.SetActive(GameDocument.Instance.ActivityManager.SevenDayActivity != null);
            FirstPayBtn_ButtonEx.gameObject.SetActive(GameDocument.Instance.ActivityManager.FirstPayActivity != null);
            PlayerManager_OnNameUpdate();
            PlayerManager_OnAvatarUpdate();
            EnemyManager_OnForInvStatus(EnemyManager.StatusEnum);
            Gold.SetType(MoneyType.Gold);
            Diamond.SetType(MoneyType.Diamond);
            TokenMoney.SetType(MoneyType.Coupon);
            VipLevel_Text.text = $"{playerManager.VipLevel}";
            PlayerManager_OnOnTotalAbilityUpdate();
            PlayerManager_OnLevelUpdate();

            FirstPayBtn_ButtonEx.gameObject.SetActive(GameDocument.Instance.ActivityManager.FirstPayActivity != null);

            UpdateAdBonusButtonState();
            GameDocument.Instance.AdBonusManager.OnStateChanged += UpdateAdBonusButtonState;
            NoviceCreditButton_ButtonEx.gameObject.SetActive(GameDocument.Instance.ActivityManager.NoviceCreditDataActivity != null);
            FestivalBossButton_ButtonEx.gameObject.SetActive(FestivalBossManager.IsOpen);
            PetEscapeButton_ActivityIndependentCtrlBtn.gameObject.SetActive(PetEscapeManager.IsOpen);
            TimeLimitGiftManager_OnTimeLimitGiftUpdate();
            MissionManager_OnGrowthTrackDataUpdate();
            var curTeamInfo = GameDocument.Instance.PrepareWarManager.TeamInfos[GameDocument.Instance.PrepareWarManager.Selection];
            PrepareEmptySlotController.SetTeamNum(curTeamInfo.TeamNum);
            //UnLockFunctionAnim();
            // StartCoroutine(CreateController(false));
            GameDocument.Instance.UIManager.AddFunctionToShowUISequence(async () =>
            {
                if (gameObject != null && gameObject.activeSelf)
                {
                    ForeignInvasionManager_OnForInvStatus();
                    await Awaiters.Until(() => { return effectCount == 0; });
                }
            });
            ApocalypseBlessingManager_OnMissionDataInited();
            DailyFirstRechargeManager_InitAction();
            ActivityManager_ActivityInit(null);
            TitleIdentifyControl.SetTitle(playerManager.PlayerTitle);

            GameDocument.Instance.UIManager.AddFunctionToShowUISequence(async () =>
            {
                if (GameDocument.Instance.TrainingManager.IsOpen && GameDocument.Instance.TrainingManager.ShowJumpUI)
                {
                    GameDocument.Instance.TrainingManager.ShowJumpUI = false;
                    GameDocument.Instance.UIManager.ShowUI<TrainingOpenView>();
                }
                if (GameDocument.Instance.MailManager.mails.Count >= GameDocument.Instance.GameConfig.mailtipnum)
                {
                    MessageBox.Invoke(GameDocument.Instance.StrLib[202202], GameDocument.Instance.MailManager.mails.Count >= GameDocument.Instance.GameConfig.maxmailboxcapacity ?
                        GameDocument.Instance.StrLib[202203] : GameDocument.Instance.StrLib[202204], MessageBox.MessageBoxStyleFlag.BTN_OK, (flag) =>
                          {
                              if (flag == MessageBox.MessageBoxStyleFlag.BTN_OK)
                              {
                                  GameDocument.Instance.UIManager.ShowUI<MailView>();
                              }
                          }, GameDocument.Instance.StrLib[202205]);
                }
            });
        }

        private void ActivityManager_ActivityInit(Activity obj)
        {
            var sevenDayActivity = GameDocument.Instance.ActivityManager.SevenDayActivity;
            if (sevenDayActivity != null && sevenDayActivity.State == Activity.EnumActivityState.Activiting)
            {
                string pointName = string.Empty;
                switch (sevenDayActivity.ActivityPageType)
                {
                    case EnumClientActivityTabType.EcattIndependent:
                        pointName = RedTreeNodeName.ACTIVITIESINDEPENDENTINS_LEAF;
                        break;
                    case EnumClientActivityTabType.EcattNormal:
                        pointName = RedTreeNodeName.ACTIVITYNORMALINS_LEAF;
                        break;
                    case EnumClientActivityTabType.EcattWelfare:
                        pointName = RedTreeNodeName.ACTIVITYWELFAREINS_LEAF;
                        break;
                }
                SevenDayRedPoint.SetPoint(pointName, sevenDayActivity.ID.ToString());
            }
            else
            {
                SevenDayRedPoint.SetPoint(string.Empty, string.Empty);
            }
        }

        private void DailyFirstRechargeManager_InitAction()
        {
            if (GameDocument.Instance.ActivityManager.DailyFirstRechagrgeActivity != null && GameDocument.Instance.ActivityManager.DailyFirstRechagrgeActivity.State == Activity.EnumActivityState.Activiting)
            {
                DailyFristRedPoint.SetPoint(RedTreeNodeName.ACTIVITIESINDEPENDENTINS_LEAF, GameDocument.Instance.ActivityManager.DailyFirstRechagrgeActivity.ID.ToString());
            }
            else
            {
                DailyFristRedPoint.SetPoint(string.Empty, string.Empty);
            }
        }

        private void ApocalypseBlessingManager_OnMissionDataInited()
        {
            if (GameDocument.Instance.ActivityManager.ApocalypseBlessingActivity != null && GameDocument.Instance.ActivityManager.ApocalypseBlessingActivity.State == Activity.EnumActivityState.Activiting)
            {
                ApocalypseBlessingBtncomRedPoint.SetPoint(RedTreeNodeName.ACTIVITIESINDEPENDENTINS_LEAF, GameDocument.Instance.ActivityManager.ApocalypseBlessingActivity.ID.ToString());
            }
            else
            {
                ApocalypseBlessingBtncomRedPoint.SetPoint(string.Empty, string.Empty);
            }
        }

        public void TestEfffect()
        {
            ShowOrHideEffect(false);
            StartCoroutine(CreateController(true, true));
        }
        private void ForeignInvasionManager_OnForInvStatus()
        {
            if (gameObject == null && gameObject.activeSelf == false)
            {
                StopAllCoroutines();
            }
            ForeignInvasionBtn_ButtonEx.gameObject.SetActive(GameDocument.Instance.ForeignInvasionManager.CurStatusEnum != NewForeignInvasionStatusEnum.NfiseIdle);
            ShowOrHideEffect(GameDocument.Instance.ForeignInvasionManager.CurStatusEnum != NewForeignInvasionStatusEnum.NfiseOpen);
            switch (GameDocument.Instance.ForeignInvasionManager.CurStatusEnum)
            {
                case NewForeignInvasionStatusEnum.NfiseIdle:
                    StartCoroutine(DisableForeignInvasionController(false));
                    break;
                case NewForeignInvasionStatusEnum.NfisePrepare:
                    ForeignInvasionBtn_ButtonEx.gameObject.SetActive(true);
                    break;
                case NewForeignInvasionStatusEnum.NfiseOpen:
                    StartCoroutine(CreateController(GameDocument.Instance.ForeignInvasionManager.ShowEffect));
                    break;
                case NewForeignInvasionStatusEnum.NfiseSettle:
                    StartCoroutine(DisableForeignInvasionController(false));
                    break;
            }
        }



        private void ForeignInvasionManager_OnForInvStatus(NewForeignInvasionStatusEnum Status)
        {
            switch (Status)
            {
                case NewForeignInvasionStatusEnum.NfiseIdle:
                    ForeignInvasionBtn_ButtonEx.gameObject.SetActive(false);
                    break;
                case NewForeignInvasionStatusEnum.NfisePrepare:
                    ForeignInvasionBtn_ButtonEx.gameObject.SetActive(true);
                    break;
                case NewForeignInvasionStatusEnum.NfiseOpen:
                    StartCoroutine(CreateController(GameDocument.Instance.ForeignInvasionManager.ShowEffect));
                    break;
                case NewForeignInvasionStatusEnum.NfiseSettle:
                    StartCoroutine(DisableForeignInvasionController(false));
                    break;
            }
        }

        UIEffectObject effect;
        public int effectCount;
        private ForeignInvasionEffectController ForeignInvasionEffectController;
        private IEnumerator CreateController(bool isEffect, bool isTest = false)
        {
            effectCount = 0;
            foreach (var item in invasionControllers)
            {
                item.gameObject.SetActive(false);
            }
            ForeignInvasionNode_SimpleRaycast.raycastTarget = true;

            if (ForeignInvasionEffectController == null)
            {
                ForeignInvasionEffectController = CreateChildController<ForeignInvasionEffectController>(ForeignInvasionController.AssetList.ForeignInvasionEffectController, BlackHoleTf.transform);
            }
            ForeignInvasionEffectController.SetData(isEffect, this);

            foreach (var item in GameDocument.Instance.ForeignInvasionManager.BuildInfoDic)
            {
                var target = AllfunctionType.FirstOrDefault(s => s.enumType == item.Key);
                if (target != null && item.Value.remainWave > 0)
                {
                    var controll = invasionControllers.FirstOrDefault(s => s.buildInfo.BuildId == item.Key);
                    if (controll == null)
                    {
                        controll = CreateChildController<ForeignInvasionController>(ForeignInvasionController.AssetList.ForeignInvasionController, target.ForeignInvasionGo.transform);
                        (controll.gameObject.transform as RectTransform).anchoredPosition = Vector2.zero;
                        if (controll != null)
                        {
                            controll.PlayEffect(item.Value, BlackHoleTf.transform, isEffect, this);
                            invasionControllers.Add(controll);
                        }
                    }
                    else
                    {
                        controll.PlayEffect(item.Value, BlackHoleTf.transform, isEffect, this);
                    }
                }
            }
            while (effectCount != 0)
                yield return null;
            yield return 0.5f;
            foreach (var item in invasionControllers)
            {
                item.SetData();
            }
            if (isTest == false)
            {
                GameDocument.Instance.ForeignInvasionManager.SetDayLook();
                if (GameDocument.Instance.ForeignInvasionManager.CurStatusEnum != NewForeignInvasionStatusEnum.NfiseOpen)
                {
                    ForeignInvasionManager_OnForInvStatus();
                }
            }
            ForeignInvasionNode_SimpleRaycast.raycastTarget = false;
        }


        public void ShowOrHideEffect(bool isShow)
        {
            foreach (var item in ForeignInvasionNode_MainViewEffect.effectList)
            {
                if (item != null)
                {
                    item.gameObject.SetActive(isShow);
                }
            }
        }

        public IEnumerator DisableForeignInvasionController(bool isEffect)
        {
            if (ForeignInvasionEffectController != null)
            {
                ForeignInvasionEffectController.gameObject.SetActive(false);
            }
            if (isEffect)
            {
                ForeignInvasionNode_SimpleRaycast.raycastTarget = true;
                if (effect == null)
                {
                    effect = CreateUIEffect(UIEffectloader.ui_gwrq_heidong_01, BlackHoleTf.transform);
                    effect.StopAnimationInLast();
                }
                //yield return new WaitForSeconds(1.5f);
                foreach (var item in invasionControllers)
                {
                    item.DisableEffect(BlackHoleTf.transform);
                }
                yield return new WaitForSeconds(0.5f);
                if (effect != null)
                {
                    effect.Reverse();
                }
                yield return new WaitForSeconds(2f);
                ReleaseUIEffect(effect);
                effect = null;
                ForeignInvasionNode_SimpleRaycast.raycastTarget = false;
            }
            else
            {
                foreach (var item in invasionControllers)
                {
                    item.gameObject.SetActive(false);
                }
            }
        }

        private void PlayerManager_OnFunctionAnimUpdate()
        {
            FunctionStatus();
            GameDocument.Instance.HonorWallManager.CheckHonorWallRedPoint();
            // EventManager.Dispatch(HotfixEventId.ResourceBattleRefreshRedPoint);
        }

        private void UnLockFunctionAnim()
        {
            //List<IEnumerator> itors = new List<IEnumerator>();
            List<int> Remove = new List<int>();
            foreach (var item in GameDocument.Instance.PlayerManager.UnLockFunctions)
            {
                if (!GameDocument.Instance.PlayerManager.FunctionUnlockAnimation.Contains(item))
                {
                    foreach (var fun in AllfunctionType)
                    {
                        if (fun.enumType == item)
                        {
                            var func = new Func<ETTask>(async () =>
                            {
                                if (RearGoScrollView_ScrollRect != null)
                                {
                                    await CenterOnItem(item, RearGoScrollView_ScrollRect.transform as RectTransform, fun.gameObject.transform as RectTransform);
                                }
                            });
                            GameDocument.Instance.UIManager.AddFunctionToShowUISequence(func);
                            Remove.Add(item);
                            //itors.Add(CenterOnItem(item, RearGoScrollView_ScrollRect.transform as RectTransform, oneFunction.gameObject.transform as RectTransform));
                            break;
                        }
                    }
                    //var oneFunction = AllfunctionType.FirstOrDefault(s => s.enumType == item);
                    //Debug.Log("UnLockFunctionAnim333");
                    //if (oneFunction != null)
                    //{
                    //    Debug.Log($"UnLockFunctionAnim{item}");
                    //    var func = new Func<ETTask>(async () =>
                    //    {
                    //        await CenterOnItem(item, RearGoScrollView_ScrollRect.transform as RectTransform, oneFunction.gameObject.transform as RectTransform);
                    //    });
                    //    GameDocument.Instance.UIManager.AddFunctionToShowUISequence(func);
                    //    //itors.Add(CenterOnItem(item, RearGoScrollView_ScrollRect.transform as RectTransform, oneFunction.gameObject.transform as RectTransform));

                    //}
                }
            }
            foreach (var item in Remove)
            {
                GameDocument.Instance.PlayerManager.UnLockFunctions.Remove(item);
            }
            //StartCoroutine(PlayAnim(itors));
        }
        private IEnumerator PlayAnim(List<IEnumerator> itors)
        {
            foreach (var item in itors)
            {
                while (item.MoveNext())
                {
                    yield return item.Current;
                }

            }

        }

        private void TimeLimitGiftManager_OnTimeLimitGiftUpdate()
        {
            BtnTimeLimit_ButtonEx.gameObject.SetActive(GameDocument.Instance.TimeLimitGiftManager.timeLimitGiftInfos.Count > 0);
        }

        private void UpdateAdBonusButtonState()
        {
            AdBonusButton_ButtonEx.gameObject.SetActive(false);
            WheelButton_ButtonEx.gameObject.SetActive(GameDocument.Instance.AdBonusManager.HasWheelBonusChance);
        }

        private void PlayerManager_OnOnTotalAbilityUpdate()
        {
            PowerText.text = GameDocument.Instance.PlayerManager.TotalAbility.ToKMString();
        }

        private void PlayerManager_OnVipLevelUpdate()
        {
            VipLevel_Text.text = $"{GameDocument.Instance.PlayerManager.VipLevel}";
        }

        private void TimeUpdate()
        {
            int batteryLevel = Mathf.Abs((int)(SystemInfo.batteryLevel * 100) / 25);
            for (int i = 0; i < battery.Count; i++)
            {
                battery[i].gameObject.SetActive(i < batteryLevel);
            }
            var serverTime = CommonTools.ServerTimeByTimeZone;
            TimeText_Text.text = $"{serverTime.Hour:00}:{serverTime.Minute:00}";
            var name = UISpriteLoader.MainView._common_xinhao3;
            if (GameDocument.ping <= 200)
            {
                name = UISpriteLoader.MainView._common_xinhao3;
            }
            else if (GameDocument.ping <= 500)
            {
                name = UISpriteLoader.MainView._common_xinhao2;
            }
            else
            {
                name = UISpriteLoader.MainView._common_xinhao1;
            }
            Wifi.SetSprite(name, true);
            //var count = TopBtn_GridLayoutGroup.transform.GetComponentsInChildren<ButtonEx>(false).Length;
            //if (count > 7)
            //{
            //    count = 7;
            //}
            //TopBtn_GridLayoutGroup.constraintCount = count;

            // var state = GameDocument.Instance.TheWarManager.CurrentPlan.State;
            WishWellEntryBtn.UpdateUI();

            TurntableBtn_ButtonEx.gameObject.SetActive(GameDocument.Instance.ActivityManager.PetTurntableActivity != null && GameDocument.Instance.ActivityManager.PetTurntableActivity.State == Activity.EnumActivityState.Activiting);
            TreasureBtn_ButtonEx.gameObject.SetActive(GameDocument.Instance.ActivityManager.PetTreasureActivity != null && GameDocument.Instance.ActivityManager.PetTreasureActivity.State == Activity.EnumActivityState.Activiting);
            TimeLimitPurchaseBtn_ButtonEx.gameObject.SetActive(GameDocument.Instance.ActivityManager.DirectPurchaseGiftActivity != null && GameDocument.Instance.ActivityManager.DirectPurchaseGiftActivity.State == Activity.EnumActivityState.Activiting);
            ApocalypseBlessingBtn_ButtonEx.gameObject.SetActive(GameDocument.Instance.ActivityManager.ApocalypseBlessingActivity != null && GameDocument.Instance.ActivityManager.ApocalypseBlessingActivity.State == Activity.EnumActivityState.Activiting);
            RuneTreasureBtn.gameObject.SetActive(GameDocument.Instance.ActivityManager.RuneTreasureActivity != null && GameDocument.Instance.ActivityManager.RuneTreasureActivity.State == Activity.EnumActivityState.Activiting);
            DailyFristBtn_ButtonEx.gameObject.SetActive(GameDocument.Instance.ActivityManager.DailyFirstRechagrgeActivity != null && GameDocument.Instance.ActivityManager.DailyFirstRechagrgeActivity.State == Activity.EnumActivityState.Activiting);
            LuckRichManBtn_ButtonEx.gameObject.SetActive(GameDocument.Instance.ActivityManager.LuckRichManActivity != null && GameDocument.Instance.ActivityManager.LuckRichManActivity.State == Activity.EnumActivityState.Activiting);
            MistMazeBtn.gameObject.SetActive(GameDocument.Instance.ActivityManager.MistMazeActivity != null && GameDocument.Instance.ActivityManager.MistMazeActivity.State == Activity.EnumActivityState.CommingSoon ||
                GameDocument.Instance.ActivityManager.MistMazeActivity != null && GameDocument.Instance.ActivityManager.MistMazeActivity.State == Activity.EnumActivityState.Activiting);
            MistMazeTime_RemainTimeCounter.gameObject.SetActive(GameDocument.Instance.ActivityManager.MistMazeActivity != null && GameDocument.Instance.ActivityManager.MistMazeActivity.State == Activity.EnumActivityState.CommingSoon);
            if (GameDocument.Instance.ActivityManager.MistMazeActivity != null && GameDocument.Instance.ActivityManager.MistMazeActivity.State == Activity.EnumActivityState.CommingSoon)
            {
                MistMazeTime_RemainTimeCounter.timeTxt.text = TimeSpan.FromSeconds(GameDocument.Instance.ActivityManager.MistMazeActivity.GetStateRelativeTimeSpan().TotalSeconds).ToStr(MistMazeTime_RemainTimeCounter.timeFormat);
            }
            ResourceRecycleButton_ButtonEx.gameObject.SetActive(GameDocument.Instance.ResourceRecycleManager.CanShowBtn);

            MistGhostBtn.gameObject.SetActive(GameDocument.Instance.ActivityManager.MistGhostBusterActivity != null && GameDocument.Instance.ActivityManager.MistGhostBusterActivity.State == Activity.EnumActivityState.CommingSoon ||
                  GameDocument.Instance.ActivityManager.MistGhostBusterActivity != null && GameDocument.Instance.ActivityManager.MistGhostBusterActivity.State == Activity.EnumActivityState.Activiting);
            bool islocked = GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.TheWar);
            // bool isClosed = GameDocument.Instance.TheWarManager.CurrentPlan.State != TheWarPlan.PlanStateEnum.Activity;
            TheWarBtn_FunctionType.SetLockStatus(islocked);
            RedPacketTipControll.gameObject.SetActive(GameDocument.Instance.GloryRoadManager != null && (GameDocument.Instance.GloryRoadManager.RedPacketEndTime - CommonTools.ServerTime).TotalSeconds > 0);
            FestivalBossButton_ButtonEx.gameObject.SetActive(FestivalBossManager.IsOpen);
            StarrySkyTreasureBtn_ButtonEx.gameObject.SetActive(GameDocument.Instance.ActivityManager.StarrySkyTreasureActivity != null && GameDocument.Instance.ActivityManager.StarrySkyTreasureActivity.State == Activity.EnumActivityState.Activiting);
            EventManager.Dispatch(ETHotfix.HotfixEventId.MainViewUpdate);
        }
        private async void PlayerManager_OnLevelUpdate()
        {
            Lv.text = $"{GameDocument.Instance.PlayerManager.PlayerLv}";
            Exp.value = GameDocument.Instance.PlayerManager.CurExp * 1.0f / GameDocument.Instance.PlayerManager.NextLevelExp;
            ExpText_Text.text = $"{GameDocument.Instance.PlayerManager.CurExp}/{ GameDocument.Instance.PlayerManager.NextLevelExp}";
            GameDocument.Instance.GloryRoadManager.ShowGloryRoadAd();
            FunctionStatus();
            UnLockFunctionAnim();
        }

        private void FunctionStatus()
        {
            DrawCardButton_FunctionType.SetLockStatus(CommonTools.FunctionUnLcokStatus(DrawCardButton_FunctionType.enumType, GameDocument.Instance.PlayerManager.FunctionUnlockAnimation));
            BlackMarket_FunctionType.SetLockStatus(CommonTools.FunctionUnLcokStatus(BlackMarket_FunctionType.enumType, GameDocument.Instance.PlayerManager.FunctionUnlockAnimation));
            CourageTrial_FunctionType.SetLockStatus(CommonTools.FunctionUnLcokStatus(CourageTrial_FunctionType.enumType, GameDocument.Instance.PlayerManager.FunctionUnlockAnimation));
            MinecraftButton_FunctionType.SetLockStatus(CommonTools.FunctionUnLcokStatus(MinecraftButton_FunctionType.enumType, GameDocument.Instance.PlayerManager.FunctionUnlockAnimation));
            PetDelegate_FunctionType.SetLockStatus(CommonTools.FunctionUnLcokStatus(PetDelegate_FunctionType.enumType, GameDocument.Instance.PlayerManager.FunctionUnlockAnimation));
            ThePatrol_FunctionType.SetLockStatus(CommonTools.FunctionUnLcokStatus(ThePatrol_FunctionType.enumType, GameDocument.Instance.PlayerManager.FunctionUnlockAnimation));
            EndlessSpire_FunctionType.SetLockStatus(CommonTools.FunctionUnLcokStatus(EndlessSpire_FunctionType.enumType, GameDocument.Instance.PlayerManager.FunctionUnlockAnimation));
            MistButton_FunctionType.SetLockStatus(CommonTools.FunctionUnLcokStatus(MistButton_FunctionType.enumType, GameDocument.Instance.PlayerManager.FunctionUnlockAnimation));
            ArenaBtn_FunctionType.SetLockStatus(CommonTools.FunctionUnLcokStatus(ArenaBtn_FunctionType.enumType, GameDocument.Instance.PlayerManager.FunctionUnlockAnimation));
            AncientCall_FunctionType.SetLockStatus(CommonTools.FunctionUnLcokStatus(AncientCall_FunctionType.enumType, GameDocument.Instance.PlayerManager.FunctionUnlockAnimation));
            BossTower_FunctionType.SetLockStatus(CommonTools.FunctionUnLcokStatus(BossTower_FunctionType.enumType, GameDocument.Instance.PlayerManager.FunctionUnlockAnimation));
            ArtifactButton_FunctionType.SetLockStatus(CommonTools.FunctionUnLcokStatus(ArtifactButton_FunctionType.enumType, GameDocument.Instance.PlayerManager.FunctionUnlockAnimation));
            RuneButton_FunctionType.SetLockStatus(CommonTools.FunctionUnLcokStatus(RuneButton_FunctionType.enumType, GameDocument.Instance.PlayerManager.FunctionUnlockAnimation));
            bool islocked = GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.TheWar);
            //bool isClosed = GameDocument.Instance.TheWarManager.CurrentPlan.State != TheWarPlan.PlanStateEnum.Activity;
            TheWarBtn_FunctionType.SetLockStatus(islocked);
            //QualifyingBtn_FunctionType.SetLockStatus(CommonTools.FunctionUnLcokStatus(QualifyingBtn_FunctionType.enumType, GameDocument.Instance.PlayerManager.FunctionUnlockAnimation));
            //islocked = GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.EfGloryRoad);
            //GloryRoadButton_FunctionType.SetLockStatus(islocked);
            GloryWall_FunctionType.SetLockStatus(CommonTools.FunctionUnLcokStatus(GloryWall_FunctionType.enumType, GameDocument.Instance.PlayerManager.FunctionUnlockAnimation));
            EventManager.Dispatch(HotfixEventId.ResourceBattleRefreshRedPoint);
        }

        private void EnemyManager_OnForInvStatus(ForeignInvasionStatusEnum Status)
        {
            ActivityEffect.SetActive(Status == ForeignInvasionStatusEnum.FiseFirstStage ||
                Status == ForeignInvasionStatusEnum.FiseSecondStage ||
                Status == ForeignInvasionStatusEnum.FiseTransition);
        }

        private void PlayerManager_OnAvatarUpdate()
        {
            Avatar.SetSelfData();
        }

        private void PlayerManager_OnNameUpdate()
        {
            var PlayerManager = GameDocument.Instance.PlayerManager;
            Name_Text.text = PlayerManager.PlayerName;
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(HotfixEventId.NewbeeMainViewCenter, NewBeeMoveCenter);
            _timer.TryKill();
            GameDocument.Instance.PlayerManager.OnNameUpdate -= PlayerManager_OnNameUpdate;
            GameDocument.Instance.PlayerManager.OnAvatarUpdate -= PlayerManager_OnAvatarUpdate;
            GameDocument.Instance.PlayerManager.OnBorderUpdate -= PlayerManager_OnAvatarUpdate;
            GameDocument.Instance.EnemyIntrusionManager.OnForInvStatus -= EnemyManager_OnForInvStatus;
            GameDocument.Instance.PlayerManager.OnLevelUpdate -= PlayerManager_OnLevelUpdate;
            GameDocument.Instance.PlayerManager.OnVipLevelUpdate -= PlayerManager_OnVipLevelUpdate;
            GameDocument.Instance.PlayerManager.OnOnTotalAbilityUpdate -= PlayerManager_OnOnTotalAbilityUpdate;
            GameDocument.Instance.AdBonusManager.OnStateChanged -= UpdateAdBonusButtonState;
            GameDocument.Instance.TimeLimitGiftManager.OnTimeLimitGiftUpdate -= TimeLimitGiftManager_OnTimeLimitGiftUpdate;
            GameDocument.Instance.PlayerManager.OnFunctionAnimUpdate -= PlayerManager_OnFunctionAnimUpdate;
            GameDocument.Instance.ForeignInvasionManager.OnForInvStatus -= ForeignInvasionManager_OnForInvStatus;
            GameDocument.Instance.ApocalypseBlessingManager.OnMissionDataInited -= ApocalypseBlessingManager_OnMissionDataInited;
            GameDocument.Instance.DailyFirstRechargeManager.InitAction -= DailyFirstRechargeManager_InitAction;
            GameDocument.Instance.ActivityManager.ActivityInit -= ActivityManager_ActivityInit;
            StopAllCoroutines();
        }

        protected override void OnDispose()
        {
            base.OnDispose();
            _timer.TryKill();
        }
        private void MissionManager_OnGrowthTrackDataUpdate()
        {
            var lvlData = GameDocument.Instance.MissionManager.lvlData;
            var funcData = GameDocument.Instance.MissionManager.funcData;

            //旧成长任务隐藏
            //var count = funcData.Where(s => s.missionSt == null || s.missionSt.Status == MissionStatusEnum.MseUnFinished).Count();
            //var count2 = lvlData.Where(s => s.missionSt == null || s.missionSt.Status == MissionStatusEnum.MseUnFinished).Count();
            //BtnGrowing_ButtonEx.gameObject.SetActive(count != 0 || count2 != 0);
            BtnGrowing_ButtonEx.gameObject.SetActive(false);
        }

        public async ETTask CenterOnItem(int functionId, RectTransform rectTransform, RectTransform target)
        {
            if (gameObject == null || RearGoScrollView_ScrollRect == null || target == null)
            {
                return;
            }
            var itemCenterPositionInScroll = GetWorldPointInWidget(RearGoScrollView_ScrollRect.GetComponent<RectTransform>(), GetWidgetWorldPoint(target));
            //var itemCenterPositionInScroll = RearGoScrollView_ScrollRect.transform.InverseTransformPoint(target.position);
            var targetPositionInScroll = GetWorldPointInWidget(RearGoScrollView_ScrollRect.GetComponent<RectTransform>(), GetWidgetWorldPoint(RearGoScrollView_ScrollRect.viewport));
            //var targetPositionInScroll = RearGoScrollView_ScrollRect.transform.InverseTransformPoint(rectTransform.position);
            var difference = targetPositionInScroll - itemCenterPositionInScroll;
            difference.z = 0f;
            var newNormalizedPosition = new Vector2(difference.x / (RearGoScrollView_ScrollRect.content.rect.width - RearGoScrollView_ScrollRect.viewport.rect.width),
            difference.y / (RearGoScrollView_ScrollRect.content.rect.height - RearGoScrollView_ScrollRect.viewport.rect.height));
            newNormalizedPosition.y = 0f;

            newNormalizedPosition = RearGoScrollView_ScrollRect.normalizedPosition - newNormalizedPosition;

            newNormalizedPosition.x = Mathf.Clamp01(newNormalizedPosition.x);
            newNormalizedPosition.y = Mathf.Clamp01(newNormalizedPosition.y);
            if (newNormalizedPosition != RearGoScrollView_ScrollRect.normalizedPosition)
            {
                ILDotween.To(() => RearGoScrollView_ScrollRect.normalizedPosition, x => RearGoScrollView_ScrollRect.normalizedPosition = x, newNormalizedPosition, 0.5f);
                //yield return new WaitForSeconds(0.5f);
                await Awaiters.Seconds(0.5f);
            }
            var effect = CreateUIEffect(UIEffectloader.ui_jiesuodonghua, target.transform);
            GameDocument.Instance.PlayerManager.UpdateFunctionUnlockAnimation(functionId);
            await Awaiters.Seconds(1f);
            ReleaseUIEffect(effect);

        }

        Vector3 GetWidgetWorldPoint(RectTransform target)
        {
            //pivot position + item size has to be included
            var pivotOffset = new Vector3(
                (0.5f - target.pivot.x) * target.rect.size.x,
                (0.5f - target.pivot.y) * target.rect.size.y,
                0f);
            var localPosition = target.localPosition + pivotOffset;
            return target.parent.TransformPoint(localPosition);
        }
        Vector3 GetWorldPointInWidget(RectTransform target, Vector3 worldPoint)
        {
            return target.InverseTransformPoint(worldPoint);
        }

    }
}
