using ETModel;
using System;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.UI;
using ETModel.Proto;
using GameClass;
using ETHotfix.GameManager;
using NPOI.SS.Formula.Functions;
using Google.Protobuf.Collections;
using ETHotfix.Proto;
using FightLogic_Hotfix.Scripts.Skill;
using static ETHotfix.PetFightSettleView;
using ETHotfix.HttpPlatform;
using HotfixExcel;

namespace ETHotfix
{
    public class GuideStepBehaviour
    {
        public EnumGuideActionType ActionType;
        public bool CompleteThisNewbeeOnServer;
        #region guidePointParam
        public string ShowUIName;
        public string CloseUIName;
        public List<string> UITargetPath = new List<string>();
        public bool NeedMask = true;
        public bool ClickTarget = true;
        public float MaskAlpha = 0.5f;
        public float DialogMaskAlpha = 0f;
        public int DescribTxt;
        public NewbeeVector2 DescribTxtOffset;
        public bool UseLogicTarget;
        public EnumHeedCallTypeFlag LogicTargetType;
        public float PointerAngle;
        public NewbeeVector2 PointerOffset;
        public NewbeeVector2 ArrowPointerOffset;
        public int PointStyleIndex;
        public bool ShowPointerOnly;
        public bool SetMirrorFlip;
        public bool ShowTargetBorder;
        public NewbeeVector2 BorderScale = new NewbeeVector2 { x = 1, y = 1 };
        public bool ForceWaitButtonClick;
        public float HollowRadius = 100;
        public float HollowLerp = 0.5f;
        #endregion
        #region guideTextParam
        public int GuideText;
        public NewbeeVector2 GuideTextOffset;
        public bool WaitClick;
        #endregion
        #region PetFightControl
        public bool PausePetFight;
        public float CameraPosX;
        public bool EnableAutoCamera;
        public bool EnableCameraDrag;
        public bool NeedWaitCameraMover = true;
        #endregion
        #region PetFightDrag
        public int DragTip;
        public NewbeeVector2 DragTipOffset;
        public int DragCardIndex;
        public NewbeeVector2 BattlelineOffset;
        public bool UseBattlelineRegion;
        public NewbeeColor BattleRegionColor;
        public float BattleRegionWidth;
        public bool AlwaysShowBattleline;
        public int EnemyBaseEffectId;
        public BattleResultEnum battleResult;
        public FightResult FightResult;
        #endregion
        #region WaitUI
        public string WaitUIName;
        public float WaitSeconds;
        #endregion
        #region WaitEvent
        public EnumNbGuideTriggerEvent WaitEventType;
        #endregion
        #region EnableUI
        public bool DisableUI;
        #endregion
        #region MistForest
        public MistUnitTypeEnum MistTargetType;
        public List<int> MistSayWords = new List<int>();
        public float MistWordDuration;
        public float MistWordInterval;
        public long MistUnitId;
        #endregion
        #region PlaySFX
        public int AudioID;
        public bool WaitAudioPlayOver;
        /// <summary> 关闭自动移除功能 </summary>
        public bool DisableAutoKill;
        public float delayPlayTime;
        #endregion
        #region ShowDialog
        public List<DialogConfig> DialogConfig;
        #endregion
        #region GameobjectActive
        public bool SetShowOrHide;
        #endregion
        #region MonsterDeadWords
        public int MonsterDeadwords;
        public NewbeeVector2 wordsOffset;
        #endregion
        #region EnterMistForest
        public int EnterMistLevelId;
        public NewbeeVector2 WaitRectMinCornerPos;
        public NewbeeVector2 RectSize;
        public bool isEnter = true;
        #endregion
        #region Misc
        public int forceCreateNewbeeId;
        public int NeedPlayerLevel;
        public string AutoHideOrShowUIName;
        public List<string> AutoHideOrShowUIName_Path = new List<string>();
        public bool AutoHideOrShowUIName_Path_HideWhenTargetShow;
        #endregion
        #region Shake
        public float duration = 1;
        public float interval = 0.03f;
        public float strengthX = 1;
        public float strengthY = 1;
        public float rotateStrenth = 0;
        public float startDumpTime = -1;
        #endregion
        #region ShowNewbeeIntroImageView
        public List<string> SpriteName;
        #endregion
        #region ForceSetPetForm
        public TeamNumEnum teamNum;
        public List<NewbeeVector2Int> PetPos = new List<NewbeeVector2Int>();
        public List<NewbeeVector2Int> SkillMap = new List<NewbeeVector2Int>();
        #endregion
        public int SkillKindType;
        public long FocusPet_PetIdx;
        public int PetEffectId;
        public bool Focus_On_Off;
        public float Focus_Zoom = 3;
        public float Focus_Interpolates = 0.1f;
        public string PetActionName;
        public int SetNewbeeTag;
        public int MainlineStageId;
        public float skipDelayShow;
        public NewbeeVector2Int CellPos;
        public FightLogic_Hotfix.Scripts.Data.CampEnum CampType;

        public int UnitId;

        public NewbeeVector2Int MainLinePos;

        public int ComicsId;

        public int TrainingId;
        public float CameraMovetime;
        #region condition
        public ConditionOperation conditionOperation;
        public ConditionType conditionType;
        public int conditionarg0;
        public int conditionParam;
        #endregion
        public bool Executed { get; private set; }
        public bool Executing { get; private set; }

        private NewbeeGuide m_hostGuide { get; set; }

        private List<UIControllerBase> newbeeUIInstance = new List<UIControllerBase>();
        private List<AudioSource> audioSourceList = new List<AudioSource>();

        public async ETTask Execute(NewbeeGuide hostGuide)
        {
            Executing = true;
            m_hostGuide = hostGuide;

            if (conditionType == ConditionType.NULL || ConditionTools.IsConditon(conditionType, conditionarg0, conditionOperation, conditionParam))
                switch (ActionType)
                {
                    case EnumGuideActionType.ACT_SHOWUI:
                        GameDocument.Instance.UIManager.ShowUI(ShowUIName);
                        break;
                    case EnumGuideActionType.ACT_CLOSEUI:
                        var getView = GameDocument.Instance.UIManager.GetUIViewModel(CloseUIName);
                        if (getView != null && getView.UIState == UIObject.EnumViewState.Shown)
                        {
                            getView.Hide();
                        }
                        break;
                    case EnumGuideActionType.ACT_GuideClick:
                        Func<ETTask<GameObject>> targetFinder = null;
                        if (UseLogicTarget)
                            targetFinder = () => { return GetLogicUITarget(LogicTargetType); };
                        else
                            targetFinder = () => { return GetUITarget(ShowUIName, UITargetPath); };

                        var uiView = CreateNewbeeUI<NewbeeUI_Pointer>("NewbeeUI_Pointer");
                        uiView.ViewModelName = AutoHideOrShowUIName;
                        uiView.Path = AutoHideOrShowUIName_Path;
                        uiView.HideWhenTargetShow = AutoHideOrShowUIName_Path_HideWhenTargetShow;
                        if (ShowPointerOnly)
                        {
                            uiView.Border.gameObject.SetActive(ShowTargetBorder);
                            var temp = (Vector3)BorderScale.ToVector2();
                            temp.z = 1;
                            uiView.Border.GetChild(0).localScale = temp;

                            uiView.SetTarget(
                                targetFinder,
                                NeedMask,
                                ClickTarget,
                                MaskAlpha,
                                DescribTxt,
                                DescribTxtOffset.ToVector2(),
                                PointerAngle,
                                PointerOffset.ToVector2(),
                                ArrowPointerOffset.ToVector2(),
                                PointStyleIndex,
                                SetMirrorFlip,
                                ForceWaitButtonClick,
                                HollowRadius,
                                HollowLerp,
                                duration,
                                Focus_On_Off,
                                AudioID,
                                skipDelayShow
                                );
                        }
                        else
                        {
                            uiView.Border.gameObject.SetActive(ShowTargetBorder);
                            var temp = (Vector3)BorderScale.ToVector2();
                            temp.z = 1;
                            uiView.Border.GetChild(0).localScale = temp;

                            await uiView.SetTarget(
                            targetFinder,
                            NeedMask,
                            ClickTarget,
                            MaskAlpha,
                            DescribTxt,
                            DescribTxtOffset.ToVector2(),
                            PointerAngle,
                            PointerOffset.ToVector2(),
                            ArrowPointerOffset.ToVector2(),
                            PointStyleIndex,
                            SetMirrorFlip,
                            ForceWaitButtonClick,
                            HollowRadius,
                            HollowLerp,
                            duration,
                            Focus_On_Off,
                            AudioID,
                            0
                            );
                        }
                        break;
                    case EnumGuideActionType.ACT_GuideText:
                        var textUI = CreateNewbeeUI<NewbeeUI_Text>("NewbeeUI_Text");
                        await textUI.SetText(GameDocument.Instance.StrLib[GuideText], GuideTextOffset.ToVector2(), WaitClick, MaskAlpha, AudioID, DisableAutoKill, delayPlayTime);
                        break;
                    case EnumGuideActionType.ACT_PetFightControl:
                        if (PausePetFight)
                            GameDocument.Instance.FightManager.PauseFight();
                        else
                            GameDocument.Instance.FightManager.ResumeFight();
                        break;
                    case EnumGuideActionType.ACT_PetFightDragCard:
                        var collection_Dragcard = await NewbeeUI_DragCard.CollectDependency_DragCard(DragCardIndex, BattlelineOffset.ToVector2());
                        var dragCardUI = CreateNewbeeUI<NewbeeUI_DragCard>("NewbeeUI_DragCard");
                        dragCardUI.BeginDragGuide(
                            collection_Dragcard.cardDragRegion,
                            DragTip,
                            DragTipOffset.ToVector2(),
                            collection_Dragcard.startTrans,
                            collection_Dragcard.battleLineOffset,
                            (Vector3)PointerOffset.ToVector2(),
                            NeedMask,
                            MaskAlpha
                            );

                        if (UseBattlelineRegion)
                        {
                            dragCardUI.SetBattleRegion(BattlelineOffset.x, BattleRegionColor.ToColor(), BattleRegionWidth);
                        }

                        break;
                    case EnumGuideActionType.ACT_WaitUI:
                        await WaitUIShown(WaitUIName);
                        break;
                    case EnumGuideActionType.ACT_WaitSecends:
                        await WaitSeconds;
                        break;
                    case EnumGuideActionType.ACT_WaitEvent:
                        await NewbeeEventDispatcher.WaitEvent(WaitEventType);
                        break;
                    case EnumGuideActionType.ACT_ShowPetFightBattleLine:
                        GameDocument.Instance.FightManager.SetBattleLineTempShow(AlwaysShowBattleline);
                        break;
                    case EnumGuideActionType.ACT_PetFightDragSkill:
                        var collection_Dragskill = await NewbeeUI_DragSkill.CollectDependency_DragSkill(FocusPet_PetIdx, PointerOffset.ToVector2());

                        var dragSkillUI = CreateNewbeeUI<NewbeeUI_DragSkill>("NewbeeUI_DragSkill");
                        dragSkillUI.BeginDragGuide(
                            collection_Dragskill.targetSkillItemUIRect,
                            DragTip,
                            DragTipOffset.ToVector2(),
                            collection_Dragskill.startTrans.position,
                            collection_Dragskill.targetPosition,
                            MaskAlpha
                            );

                        break;
                    case EnumGuideActionType.ACT_BlockUIOp:
                        GameDocument.Instance.UIManager.EnableUI = !DisableUI;
                        break;
                    case EnumGuideActionType.ACT_FocusMistTarget:
                        var focuseUI = CreateNewbeeUI<NewbeeUI_FocusTreasureBox>("NewbeeUI_FocusTreasureBox");
                        focuseUI.FocuseMistUnit(UnitId);
                        break;
                    case EnumGuideActionType.ACT_PlaySFX:
                        if (WaitAudioPlayOver)
                            await PlaySFX(AudioID, DisableAutoKill);
                        else
                            PlaySFX(AudioID, DisableAutoKill);
                        break;
                    case EnumGuideActionType.ACT_ShowDialog:
                        if ( GameDocument.Instance.PlayerManager.CloseMainlinePlot ==false &&DialogConfig != null && DialogConfig.Count > 0)
                        {
                            List<int> watchList = new List<int>();
                            List<int> skipList = new List<int>();
                            var dialogView = CreateNewbeeUI<NewbeeUI_Dialog>("NewbeeUI_Dialog");
                            dialogView.PopUp();
                            bool isSkip = false;
                            foreach (var conf in DialogConfig)
                            {
                                var dialogContent = conf.DialogContent;
                                if (GameDocument.Instance.HotfixExcelLoader.GetExcelData<Hotfix_GameConfig>()["id"][1].reportnewbeadialogue.Contains(dialogContent))
                                {
                                    if (isSkip)
                                    {
                                        skipList.Add(dialogContent);
                                    }
                                    else
                                    {
                                        watchList.Add(dialogContent);
                                    }
                                }
                                if (!isSkip)
                                {
                                    var content = GameDocument.Instance.StrLib[dialogContent];
                                    var name = GameDocument.Instance.StrLib[conf.Name];
                                    isSkip = await dialogView.SetupDialog(content, conf.AudioId, conf.Left, conf.HeadRes, name, DialogMaskAlpha);
                                }
                            }
                            HttpPlatformInterface.ReportPlot(HttpPlatformInterface.ReportPlotEnum.Newbie, watchList, skipList);
                            await dialogView.PopClose();
                            dialogView.Hide();
                        }
                        break;
                    case EnumGuideActionType.ACT_InterceptTargetClick:
                        Func<ETTask<GameObject>> targetFinder2 = null;
                        if (UseLogicTarget)
                            targetFinder2 = () => { return GetLogicUITarget(LogicTargetType); };
                        else
                            targetFinder2 = () => { return GetUITarget(ShowUIName, UITargetPath); };

                        var interceptClick = CreateNewbeeUI<NewbeeUI_InterceptClick>("NewbeeUI_InterceptClick");
                        interceptClick.ViewModelName = AutoHideOrShowUIName;
                        await interceptClick.InterceptClick(targetFinder2);
                        break;
                    case EnumGuideActionType.ACT_ControllGameobjectActiveState:
                        Func<ETTask<GameObject>> targetFinder3 = null;
                        if (UseLogicTarget)
                            targetFinder3 = () => { return GetLogicUITarget(LogicTargetType); };
                        else
                            targetFinder3 = () => { return GetUITarget(ShowUIName, UITargetPath); };

                        var targetGo = await targetFinder3.Invoke();
                        //localScale 等于Vector3.zero时节点下面有ScollView的Content会一直变动
                        targetGo.transform.localScale = SetShowOrHide ? Vector3.one : Vector3.right;
                        break;
                    case EnumGuideActionType.ACT_MonsterDeadwords:
                        var deadwords = GameDocument.Instance.StrLib[MonsterDeadwords];
                        await CreateNewbeeUI<NewbeeUI_PetDeadWords>("NewbeeUI_PetDeadWords").WaitEnemyDead(deadwords, WaitSeconds, wordsOffset.ToVector2());
                        break;
                    case EnumGuideActionType.ACT_EnterMistForestNewbeeMap:
                        GameDocument.Instance.MistBattleManager.BegionJoinMistForestOffline(EnterMistLevelId);
                        break;
                    case EnumGuideActionType.ACT_ForceCompleteEvent:
                        ForceComplete(WaitEventType);
                        break;
                    case EnumGuideActionType.ACT_OpenEnterableStage:
                        GameDocument.Instance.MainLineManager.OpenEnterableStage();
                        break;
                    case EnumGuideActionType.ACT_WaitUIHide:
                        await WaitUIHidden(WaitUIName);
                        break;
                    case EnumGuideActionType.ACT_Monsterwords:
                        var words = GameDocument.Instance.StrLib[MonsterDeadwords];
                        await CreateNewbeeUI<NewbeeUI_PetDeadWords>("NewbeeUI_PetDeadWords").WaitAnyEnemy(words, WaitSeconds, wordsOffset.ToVector2());
                        break;
                    case EnumGuideActionType.ACT_PetFightCameraMove:
                        if (NeedWaitCameraMover)
                        {
                            bool isMoveOver = false;
                            Action callback = () => isMoveOver = true;
                            GameDocument.Instance.FightManager.SmoothMoveCamera(CameraPosX, callback);
                            await new WaitUntil(() => isMoveOver);
                        }
                        else
                        {
                            GameDocument.Instance.FightManager.SmoothMoveCamera(CameraPosX);
                        }
                        break;
                    case EnumGuideActionType.ACT_EnableOrDisableCameraAuotMove:
                        GameDocument.Instance.FightManager.EnableOrDisableCameraAutoControl(EnableAutoCamera);
                        break;
                    case EnumGuideActionType.ACT_LockOrUnlockFightCameraDrag:
                        GameDocument.Instance.FightManager.EnableOrDisableCameraDrag(EnableCameraDrag);
                        break;
                    case EnumGuideActionType.ACT_WaitMistPlayerEnterRect:
                        await WaitCoordination(WaitRectMinCornerPos.ToVector2(), RectSize.ToVector2(), isEnter);
                        break;
                    case EnumGuideActionType.ACT_FocuseEnemyBase:
                        CreateNewbeeUI<NewbeeUI_FocusEnemyBase>("NewbeeUI_FocusEnemyBase").FocuseEnemyBase(PointerOffset.ToVector2(), EnemyBaseEffectId, PointerAngle);
                        break;
                    case EnumGuideActionType.ACT_CreateNewbeeInstance:
                        GameDocument.Instance.NewbeeGuideManager.CreateNewbeeInstance(forceCreateNewbeeId, false);
                        break;
                    case EnumGuideActionType.ACT_RemoveNewbeeInstance:
                        GameDocument.Instance.NewbeeGuideManager.RemoveNewbeeInstance(forceCreateNewbeeId, false);
                        break;
                    case EnumGuideActionType.ACT_CheckLevelUpper:
                        await new WaitUntil(() => GameDocument.Instance.PlayerManager.PlayerLv >= NeedPlayerLevel);
                        break;
                    case EnumGuideActionType.ACT_EnterMainLine:
                        TargetManager.GoToView(TargetView.MainLine);
                        break;
                    case EnumGuideActionType.ACT_LightOn:
                        if (NewbeeUI_Light.Instance == null)
                            CreateNewbeeUI<NewbeeUI_Light>("NewbeeUI_Light");
                        await NewbeeUI_Light.Instance.LightOn();
                        break;
                    case EnumGuideActionType.ACT_LightOff:
                        if (NewbeeUI_Light.Instance == null)
                            CreateNewbeeUI<NewbeeUI_Light>("NewbeeUI_Light");
                        await NewbeeUI_Light.Instance.LightOff();
                        break;
                    case EnumGuideActionType.ACT_CancelMovePandDrag:
                        GameDocument.Instance.UIManager.GetUIViewModel<MistForestBattleUI>()?.MovePad_MovePad.EndDrag();
                        break;
                    case EnumGuideActionType.ACT_ShakeUI:
                        GameDocument.Instance.UIManager.WindowShaker.Shake(duration, interval, strengthX, strengthY, rotateStrenth, startDumpTime);
                        break;
                    case EnumGuideActionType.ACT_SetNewbeeTag:
                        ETHotfix.Proto.MessageSendHelper.CsRecordnewbeeguide(new Proto.CS_RecordNewBeeGuide() { GuideIndex = SetNewbeeTag });
                        break;
                    case EnumGuideActionType.ACT_WaitFirstMainlineBattleStart:
                        {
                            bool invoked = false;
                            Action<object> action = (stageId) =>
                            {
                                if (stageId is int fightMakeId)
                                {
                                    if (fightMakeId == 101001)//主线第一关fightmakeId
                                        invoked = true;
                                }
                            };
                            EventManager.Regist(EventId.OnEnterBattle, action);
                            await Awaiters.Until(() => invoked);
                            EventManager.UnRegist(EventId.OnEnterBattle, action);
                        }
                        break;
                    case EnumGuideActionType.ACT_WaitSecondMainlineBattleStart:
                        bool invoked2 = false;
                        Action<object> action2 = (stageId) =>
                        {
                            if (stageId is int fightMakeId)
                            {
                                if (fightMakeId == 101002)//主线第二关fightmakeId
                                    invoked2 = true;
                            }
                        };
                        EventManager.Regist(EventId.OnEnterBattle, action2);
                        await Awaiters.Until(() => invoked2);
                        EventManager.UnRegist(EventId.OnEnterBattle, action2);
                        break;
                    case EnumGuideActionType.ACT_ClaimNewbeeMistForestReward:
                        var request = new Proto.CS_ClaimNewbeeMistReward();
                        await ETHotfix.Proto.MessageSendHelper.CsClaimnewbeemistreward(request, 1, true);
                        break;
                    case EnumGuideActionType.ACT_ShowNewbeeIntroImageView:
                        var view = GameDocument.Instance.UIManager.ShowUI<NewbeeIntroImage>();
                        view.SetImage(SpriteName.ToArray());
                        await Awaiters.Until(() => view.UIState != UIObject.EnumViewState.Shown);
                        break;
                    case EnumGuideActionType.ACT_ShowMovePad:
                        var battleUI = GameDocument.Instance.UIManager.GetUIViewModel<MistForestBattleUI>();
                        if (battleUI != null)
                            battleUI.MovePad_MovePad.SetPadVisible();
                        break;
                    case EnumGuideActionType.ACT_WaitMainStageUIEnableToFight:
                        await Awaiters.Until(() =>
                        {
                            var mainlineView = GameDocument.Instance.UIManager.GetUIViewModel<MainLineView>();
                            if (mainlineView == null || mainlineView.UIState != UIObject.EnumViewState.Shown) return false;

                            return mainlineView.GetStageEnableToFight(MainlineStageId);
                        });
                        break;
                    case EnumGuideActionType.ACT_EnableSkipButton:
                        CreateNewbeeUI<NewbeeUI_SkipButton>("NewbeeUI_SkipButton").SetAction(skipDelayShow, hostGuide.ForceSkip);
                        break;
                    case EnumGuideActionType.ACT_SetBlockPetDown:
                        var warView = await GetUIViewModel<PrepareWar>();
                        if (warView != null)
                        {
                            warView.DisablePetOff = true;
                        }
                        break;
                    case EnumGuideActionType.ACT_WaitThirdMainlineBattleStart:
                        bool invoked3 = false;
                        Action<object> action3 = (stageId) =>
                        {
                            if (stageId is int fightMakeId)
                            {
                                if (fightMakeId == 101003)//主线第三关fightmakeId
                                    invoked2 = true;
                            }
                        };
                        EventManager.Regist(EventId.OnEnterBattle, action3);
                        await Awaiters.Until(() => invoked3);
                        EventManager.UnRegist(EventId.OnEnterBattle, action3);
                        break;
                    case EnumGuideActionType.ACT_SetCommTeamForm:
                        var petForm = new RepeatedField<PositionPetMap>();
                        foreach (var petFormData in PetPos)
                        {
                            var petInfo = GameDocument.Instance.PetViewManager.FindPetInfoByBookId(petFormData.y);
                            if (petInfo != null)
                            {
                                petForm.Add(new PositionPetMap { PetIdx = petInfo.InsId, Position = (TeamPetPositionEnum)petFormData.x });
                            }
                        }
                        if (petForm.Count > 0)
                        {
                            var skillMap = new RepeatedField<SkillMap>();
                            foreach (var skillData in SkillMap)
                            {
                                skillMap.Add(new Proto.SkillMap { SkillCfgId = skillData.y, SkillPosition = (TeamSkillPositionEnum)skillData.x });
                            }
                            await ETHotfix.Proto.MessageSendHelper.CsUpdateteam(new CS_UpdateTeam() { TeamNum = teamNum, Maps = petForm, SkillMap = skillMap }, 1, true);
                        }
                        else
                        {
                            Debug.Log("设置阵容为空，跳过强制设置主线阵容");
                        }
                        //await GameDocument.Instance.PrepareWarManager.SetTeamInfoPet(teamNum, petForm, skillMap, true);
                        break;
                    case EnumGuideActionType.ACT_WaitMainlineBattleStart:
                        bool invoked4 = false;
                        Action<object> action4 = (stageId) =>
                        {
                            if (stageId is int fightMakeId)
                            {
                                if (fightMakeId == MainlineStageId)
                                    invoked4 = true;
                            }
                        };
                        EventManager.Regist(EventId.OnEnterBattle, action4);
                        await Awaiters.Until(() => invoked4);
                        EventManager.UnRegist(EventId.OnEnterBattle, action4);
                        break;
                    case EnumGuideActionType.ACT_OpenCurrentIntroView:
                        await Awaiters.Until(() => MistForestBattle_DetailBtn.Instance != null);
                        await Awaiters.NextFrame;
                        MistForestBattle_DetailBtn.Instance.OnClick();
                        break;
                    case EnumGuideActionType.ACT_EnterFightOffline:
                        GameDocument.Instance.ClientFightManager.EnterFight(MainlineStageId, BattleSubTypeEnum.BsteNull);
                        break;
                    case EnumGuideActionType.ACT_FocusPet:
                        if (Focus_On_Off)
                        {
                            GameDocument.Instance.FightManager.SmoothFocusPet(FocusPet_PetIdx.ToString(), Focus_Zoom, Focus_Interpolates);
                        }
                        else
                        {
                            GameDocument.Instance.FightManager.SmoothUnfocus(Focus_Zoom, Focus_Interpolates);
                        }
                        break;
                    case EnumGuideActionType.ACT_FightAI:
                        GameDocument.Instance.FightManager.EnablePetAI(FocusPet_PetIdx.ToString(), Focus_On_Off);
                        break;
                    case EnumGuideActionType.ACT_PlayPetAction:
                        GameDocument.Instance.FightManager.PetPlayAnimation(FocusPet_PetIdx.ToString(), PetActionName);
                        break;
                    case EnumGuideActionType.ACT_PetTalkPop:
                        {
                            var talkWords = GameDocument.Instance.StrLib[MonsterDeadwords];
                            var unitPet = GameDocument.Instance.FightManager.GetPetByPetIndex(FocusPet_PetIdx.ToString());
                            await CreateNewbeeUI<NewbeeUI_PetDeadWords>("NewbeeUI_PetDeadWords").SayWords(unitPet, talkWords, WaitSeconds, wordsOffset.ToVector2());
                        }
                        break;
                    case EnumGuideActionType.ACT_HighLightPlayerSpawnCellBorders:
                        TheWarGuider.FocusPlayerSpawnNear();
                        break;
                    case EnumGuideActionType.ACT_MoveCameraToCellPos:
                        TheWarGuider.MoveCameraToCellSmooth(CellPos.ToVector2Int());
                        break;
                    case EnumGuideActionType.ACT_MoveCameraToPlayerSpawn:
                        TheWarGuider.MoveCameraToSpawn();
                        break;
                    case EnumGuideActionType.ACT_PausePetFightLogic:
                        if (PausePetFight)
                            GameDocument.Instance.FightManager.PauseFightLogic();
                        else
                            GameDocument.Instance.FightManager.ResumeFightLogic();
                        break;
                    case EnumGuideActionType.ACT_EnterVirtualPetFight:
                        GameDocument.Instance.ClientFightManager.EnterVirtualFight(MainlineStageId);
                        break;
                    case EnumGuideActionType.ACT_DisappearAllCampPet:
                        GameDocument.Instance.FightManager.PetsDisappearByCamp(CampType);
                        break;
                    case EnumGuideActionType.ACT_ExitFightScene:
                        GameDocument.Instance.FightManager.ExitFightScene(null);
                        break;
                    case EnumGuideActionType.ACT_DisappearPetByPetIndex:
                        GameDocument.Instance.FightManager.PetDisappear(FocusPet_PetIdx.ToString());
                        break;
                    case EnumGuideActionType.ACT_MistCameraOffset:
                        var initer = GameDocument.Instance.MistBattleManager.Initer;
                        if (initer != null)
                        {
                            ILDotween.To(
                                () => initer.CameraOffset.m_Offset,
                                (value) => initer.CameraOffset.m_Offset = value,
                                (Vector3)BattlelineOffset.ToVector2(),
                                duration
                                );

                            await duration;
                        }
                        break;
                    case EnumGuideActionType.ACT_WaitMistUnitRemoved:
                        bool invoked5 = false;
                        Action<MistUnit> action5 = (mistUnit) =>
                        {
                            if (mistUnit.UnitId == UnitId)
                                invoked5 = true;
                        };
                        MistBattleEnvironment.Instance.UnitSystem.OnRemoveUnitByServerCommand += action5;
                        await Awaiters.Until(() => invoked5);
                        MistBattleEnvironment.Instance.UnitSystem.OnRemoveUnitByServerCommand -= action5;
                        break;
                    case EnumGuideActionType.ACT_PlayEffectOnPet:
                        GameDocument.Instance.FightManager.PlayEffectOnPet(FocusPet_PetIdx.ToString(), PetEffectId);
                        break;
                    case EnumGuideActionType.ACT_NewbeeFinishBattle:
                        GameDocument.Instance.FightManager.NewBeeFinishBattle(battleResult);
                        break;
                    case EnumGuideActionType.ACT_SpotLightPet:
                        if (Focus_On_Off)
                        {
                            GameDocument.Instance.FightManager.DarkAllExcept(FocusPet_PetIdx.ToString());
                        }
                        else
                        {
                            GameDocument.Instance.FightManager.CancelDarkAll();
                        }
                        break;
                    case EnumGuideActionType.ACT_WaitPetCastSkill:
                        bool invoked6 = false;
                        Action<object, object> action6 = (petIndex_obj, skillEnum_obj) =>
                         {
                             if (petIndex_obj is string petIndex && skillEnum_obj is SkillKindEnum skillEnum)
                             {
                                 if (petIndex == FocusPet_PetIdx.ToString() && skillEnum == (SkillKindEnum)SkillKindType)
                                 {
                                     invoked6 = true;
                                 }
                             }
                         };
                        EventManager.Regist(EventId.PetCastSkill_NewBee, action6);
                        await Awaiters.Until(() => invoked6);
                        EventManager.UnRegist(EventId.PetCastSkill_NewBee, action6);
                        break;
                    case EnumGuideActionType.ACT_FocusPetPoint:
                        if (Focus_On_Off)
                        {
                            GameDocument.Instance.FightManager.SmoothFocusPos(PointerOffset.ToVector2(), Focus_Zoom, Focus_Interpolates);
                        }
                        else
                        {
                            GameDocument.Instance.FightManager.SmoothUnfocus(Focus_Zoom, Focus_Interpolates);
                        }
                        break;
                    case EnumGuideActionType.ACT_FightStartRun:
                        GameDocument.Instance.FightManager.CurFightStartRun();
                        break;
                    case EnumGuideActionType.ACT_ShowPetHud:
                        GameDocument.Instance.FightManager.NewbeeShowPetHud(Focus_On_Off);
                        break;
                    case EnumGuideActionType.ACT_EnterVirtualPetFightEditMode:
                        GameDocument.Instance.ClientFightManager.EnterEditVirtualFight(MainlineStageId);
                        break;
                    case EnumGuideActionType.ACT_PetMoveWithoutLogic:
                        GameDocument.Instance.FightManager.NewbeePetMoveWithoutLogic(FocusPet_PetIdx.ToString(), Focus_Zoom, PointerOffset.ToVector2());
                        break;
                    case EnumGuideActionType.ACT_AllPetsFightAI:
                        GameDocument.Instance.FightManager.EnableAllPetsAI(Focus_On_Off);
                        break;
                    case EnumGuideActionType.ACT_TimeScale:
                        Time.timeScale = Focus_Zoom;
                        break;
                    case EnumGuideActionType.ACT_ShowFightHud:
                        HudItemUtil.ShowFightHudRoot(Focus_On_Off);
                        break;
                    case EnumGuideActionType.ACT_MovePetToFirst_PrepareWarUI:
                        var war = await GetUIViewModel<PrepareWar>();
                        await Awaiters.Until(() => war.UIState == UIObject.EnumViewState.Shown);
                        war.SetPetFirstAtPetSelectUI(this.PetEffectId);
                        break;
                    case EnumGuideActionType.ACT_ShowIntroEffectView:
                        var introEffectView = GameDocument.Instance.UIManager.ShowUI<IntroEffectView>();
                        introEffectView.SetEffectPrefab(PetActionName, SpriteName);
                        break;
                    case EnumGuideActionType.ACT_AskToMistForest:
                        bool askHandled = false;
                        MessageBox.Invoke(GameDocument.Instance.StrLib[DragTip], GameDocument.Instance.StrLib[MonsterDeadwords], MessageBox.MessageBoxStyleFlag.BTN_CANCEL | MessageBox.MessageBoxStyleFlag.BTN_OK,
                            async (flag) =>
                            {
                                askHandled = true;
                                if (flag == MessageBox.MessageBoxStyleFlag.BTN_OK)
                                {
                                    await GameDocument.Instance.PrepareWarManager.SaveBestFightTeamInfoByMainLine(TeamNumEnum.TneMistForest1);
                                    GameDocument.Instance.MistBattleManager.BeginJoinMistForest(EnumMistRuleKind.EmrkCommon);
                                }
                                else
                                {
                                    EventManager.Dispatch(HotfixEventId.UserRefusedMistAskEnter);
                                }
                            });
                        await Awaiters.Until(() => askHandled);
                        break;
                    case EnumGuideActionType.ACT_WaitReadyFightViewEndlessSpireLayer:
                        bool readyFightViewOpen_EndlessSpireLayerPassed = false;
                        Action<object> readyFightOpenAction = null;
                        readyFightOpenAction = (currentLayer_obj) =>
                        {
                            if (currentLayer_obj is int currentLayer && currentLayer >= this.MainlineStageId)
                            {
                                EventManager.UnRegist(HotfixEventId.OnReadyFightViewOpen_EndlessLayer, readyFightOpenAction);
                                readyFightViewOpen_EndlessSpireLayerPassed = true;
                            }
                        };
                        EventManager.Regist(HotfixEventId.OnReadyFightViewOpen_EndlessLayer, readyFightOpenAction);

                        await Awaiters.Until(() => readyFightViewOpen_EndlessSpireLayerPassed);
                        break;
                    case EnumGuideActionType.ACT_WaitTheWarFunctionOpen:
                        await Awaiters.Until(() =>
                        {
                            if (GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.TheWar) == false)
                            {
                                if (GameDocument.Instance.TheWarManager.CurrentPlan.State == TheWarPlan.PlanStateEnum.Activity)
                                {
                                    return true;
                                }
                            }

                            return false;
                        });
                        break;
                    case EnumGuideActionType.ACT_MistUnitSayWords:
                        bool invokedend = false;
                        if (MistUnitId != 0)
                        {
                            var index = 0;
                            while (true)
                            {
                                MistUnit unit = MistBattleEnvironment.Instance.GetUnitById(MistUnitId);
                                if (unit != null)
                                {
                                    unit.ShowText(MistSayWords[index % MistSayWords.Count], MistWordDuration);
                                    await Awaiters.Seconds(MistWordDuration);
                                    index++;
                                    await Awaiters.Seconds(MistWordInterval);
                                }
                                else
                                {
                                    break;
                                }
                            }
                            invokedend = true;

                        }
                        else
                        {
                            invokedend = true;
                        }
                        await Awaiters.Until(() => invokedend);
                        break;
                    case EnumGuideActionType.ACT_CreatePetInBattle:
                        {
                            int camp = EnemyBaseEffectId;
                            int monsterId = DescribTxt;
                            int index = PointStyleIndex;
                            int level = GuideText;
                            int rarity = DragTip;
                            int evolution = DragCardIndex;
                            NewbeeVector2 pos = DragTipOffset;
                            GameDocument.Instance.FightManager.CreateMonstre(camp, monsterId, index, level, rarity, evolution, pos);
                        }

                        break;

                    case EnumGuideActionType.ACT_PlayComics:
                        if (GameDocument.Instance.PlayerManager.CloseMainlinePlot==false)
                        {
                            GameDocument.Instance.UIManager.ShowUI<MainLineBarrageView>().SetData(ComicsId, -1);
                        }
                        break;
                    case EnumGuideActionType.ACT_WaitMainCameraMovePonit:
                        await Awaiters.Until(() =>
                        {
                            var mainlineView = GameDocument.Instance.UIManager.GetUIViewModel<MainLineView>();
                            if (mainlineView == null || mainlineView.UIState != UIObject.EnumViewState.Shown) return false;
                            return mainlineView.MainCameraMove(MainLinePos);
                        });
                        break;
                    case EnumGuideActionType.ACT_DirectEnterMainLineFight:
                        {
                            GameDocument.Instance.MainLineManager.DirectEnterMainLineFight();
                        }
                        break;
                    case EnumGuideActionType.ACT_GuideUIEffect:
                        CreateNewbeeUI<NewbeeUI_Effect>("NewbeeUI_Effect").SetEffect(ShowUIName);
                        break;
                    case EnumGuideActionType.ACT_WaitTrainingViewCameraMovePonit:
                        GameDocument.Instance.UIManager.GetUIViewModel<TrainingView>().ScreenMoveToPoint(TrainingId, CameraMovetime);
                        break;
                    case EnumGuideActionType.ACT_EnemyCurHp:
                        {
                            string petIdx = FocusPet_PetIdx.ToString();
                            await Awaiters.Until(() =>
                            {
                                if (!GameDocument.Instance.FightManager.IsInBattle)
                                    return true;
                                var unitPet = GameDocument.Instance.FightManager.GetPetByPetIndex(petIdx);
                                if (unitPet != null && unitPet.LogicPet != null)
                                {
                                    return unitPet.LogicPet.CurHp / unitPet.LogicPet.MaxHp < Focus_Zoom;
                                }
                                return false;
                            });
                        }
                        break;
                    case EnumGuideActionType.ACT_WaitBattleResult:
                        {
                            bool invoked = false;
                            Action<object, object> action = (param1, param2) =>
                            {
                                if (param1 is int fightMakeId && param2 is FightResult result)
                                {
                                    if (fightMakeId == MainlineStageId && result == FightResult)
                                        invoked = true;
                                }
                            };
                            EventManager.Regist(HotfixEventId.NewbieBattleResult, action);
                            await Awaiters.Until(() => invoked);
                            EventManager.UnRegist(HotfixEventId.NewbieBattleResult, action);
                        }
                        break;
                    case EnumGuideActionType.ACT_WaitBattleSeconds:
                        {
                            await Awaiters.Until(() => GameDocument.Instance.FightManager.IsInBattle);
                            var startTime = GameDocument.Instance.FightManager.BattleTime;
                            await Awaiters.Until(() => GameDocument.Instance.FightManager.BattleTime - startTime > WaitSeconds);
                        }
                        break;
                }

            Executing = false;
            Executed = true;
        }

        private async ETTask WaitCoordination(Vector2 rectPos, Vector2 size, bool isEnter)
        {
            PlayerUnit localPlayer = null;
            Func<bool> findPlayer = () =>
            {
                if (MistBattleEnvironment.Instance != null)
                    localPlayer = MistBattleEnvironment.Instance.LocalPlayer;
                return localPlayer != null;
            };
            if (!findPlayer())
                await new WaitUntil(findPlayer);

            Rect rect = new Rect(rectPos, size);

            if (isEnter)
            {
                if (!rect.Contains(localPlayer.Position))
                    await new WaitUntil(() => rect.Contains(localPlayer.Position));
            }
            else
            {
                if (rect.Contains(localPlayer.Position))
                    await new WaitUntil(() => !rect.Contains(localPlayer.Position));
            }

        }

        async void ForceComplete(EnumNbGuideTriggerEvent completeEvent)
        {
            await NewbeeEventDispatcher.WaitEvent(completeEvent);
            m_hostGuide.ForceComplete();
        }

        async ETTask PlaySFX(int audioId, bool disableAutoKill)
        {
            var audioSource = AudioManager.PlaySound(AudioID);
            if (audioSource != null && !disableAutoKill)
                audioSourceList.Add(audioSource);

            Func<bool> checkAudioSourceNotPlay = () => audioSource == null || !audioSource.isPlaying;
            if (!checkAudioSourceNotPlay())
                await new WaitUntil(checkAudioSourceNotPlay);
        }

        T CreateNewbeeUI<T>(string assetName) where T : UIControllerBase, new()
        {
            var uiInstance = GameDocument.Instance.UIManager.ShowUI<NewbeeUI>().CreateController<T>(assetName);
            newbeeUIInstance.Add(uiInstance);
            return uiInstance;
        }

        public static async ETTask<GameObject> GetUITarget(string uiName, List<string> targetPath)
        {
            GameObject res = null;
            Func<bool> findTarget = () =>
            {
                if (res == null)
                    res = GameDocument.Instance.NewbeeGuideManager.GetUIObjectByPath(uiName, targetPath);

                if (res == null || !res.activeInHierarchy) return false;
                else return true;
            };
            if (!findTarget())
            {
                await new WaitUntil(findTarget);
            }
            if (res != null)
            {
                if (uiName.Equals("MainView") && res.GetComponent<FunctionType>() != null)
                {
                    var functionType = res.GetComponent<FunctionType>();
                    EventManager.Dispatch(HotfixEventId.NewbeeMainViewCenter, res);
                }
            }
            return res;
        }

        public static async ETTask<GameObject> GetLogicUITarget(EnumHeedCallTypeFlag callType)
        {
            GameObject res = null;
            Func<bool> findTarget = () =>
            {
                var heedCall = GameDocument.Instance.UIManager.Heedcall.HeedMyCall(callType);
                if (heedCall != null)
                {
                    if (heedCall.InterableUI is MonoBehaviour temp) res = temp.gameObject;
                    else res = heedCall.gameObject;
                }
                return res != null;
            };
            if (!findTarget())
                await new WaitUntil(findTarget);
            return res;
        }

        public static async ETTask<T> GetUIViewModel<T>() where T : UIViewModelBase, new()
        {
            T res = null;
            Func<bool> findTarget = () =>
            {
                res = GameDocument.Instance.UIManager.GetUIViewModel<T>();
                return res != null;
            };
            if (!findTarget())
                await new WaitUntil(findTarget);

            return res;
        }

        async ETTask WaitUIShown(string uiName)
        {
            UIViewModelBase res = null;
            Func<bool> checkUIShow = () =>
            {
                var temp = GameDocument.Instance.UIManager.GetUIViewModel(uiName);
                if (temp != null && temp.UIState == UIObject.EnumViewState.Shown)
                    res = temp;

                return res != null;
            };
            if (!checkUIShow())
                await new WaitUntil(checkUIShow);

            return;
        }

        async ETTask WaitUIHidden(string uiName)
        {
            UIViewModelBase res = null;
            Func<bool> checkUIHidden = () =>
             {
                 res = GameDocument.Instance.UIManager.GetUIViewModel(uiName);
                 return res == null || res.UIState == UIObject.EnumViewState.Hidden;
             };

            if (!checkUIHidden())
                await new WaitUntil(checkUIHidden);

            return;
        }

        public void Dispose()
        {
            foreach (var newbeeUi in newbeeUIInstance) newbeeUi.Dispose();
            newbeeUIInstance.Clear();
            foreach (var audio in audioSourceList) audio.Stop();
            audioSourceList.Clear();
        }

        public void Rest()
        {
            Executed = false;
            foreach (var newbeeUi in newbeeUIInstance) newbeeUi.Dispose();
            newbeeUIInstance.Clear();
            foreach (var audio in audioSourceList) audio.Stop();
            audioSourceList.Clear();
        }

        public override string ToString()
        {
            var res = Newtonsoft.Json.JsonConvert.SerializeObject(this);
            return res;
        }

        public static GuideStepBehaviour Parse(string jsonStr)
        {
            GuideStepBehaviour instance = null;
            try
            {
                instance = Newtonsoft.Json.JsonConvert.DeserializeObject<GuideStepBehaviour>(jsonStr);
                if (instance == null)
                {
                    instance = new GuideStepBehaviour();
                }
            }
            catch
            {
                instance = new GuideStepBehaviour();
            }

            return instance;
        }
    }

    /// <summary> 行为类型 </summary>
    public enum EnumGuideActionType
    {
        [EnumLabel("无")]
        ACT_NULL,
        [EnumLabel("打开界面")]
        ACT_SHOWUI,
        [EnumLabel("按钮点击指引")]
        ACT_GuideClick,
        [EnumLabel("屏幕文字提示")]
        ACT_GuideText,
        [EnumLabel("宠物战斗:暂停控制")]
        ACT_PetFightControl,
        [EnumLabel("宠物战斗:引导卡牌拖放")]
        ACT_PetFightDragCard,
        [EnumLabel("等待界面出现")]
        ACT_WaitUI,
        [EnumLabel("等待时间")]
        ACT_WaitSecends,
        [EnumLabel("等待事件")]
        ACT_WaitEvent,
        [EnumLabel("宠物战斗:显示或隐藏宠物战线")]
        ACT_ShowPetFightBattleLine,
        [EnumLabel("宠物战斗:引导玩家技能释放")]
        ACT_PetFightDragSkill,
        [EnumLabel("禁止玩家UI操作响应")]
        ACT_BlockUIOp,
        [EnumLabel("醒目标注迷雾森林单位")]
        ACT_FocusMistTarget,
        [EnumLabel("播放音效")]
        ACT_PlaySFX,
        [EnumLabel("显示对话框")]
        ACT_ShowDialog,
        [EnumLabel("拦截目标点击")]
        ACT_InterceptTargetClick,
        [EnumLabel("隐藏或显示UI")]
        ACT_ControllGameobjectActiveState,
        [EnumLabel("添加敌方单位死亡遗言")]
        ACT_MonsterDeadwords,
        [EnumLabel("进入迷雾森林新手地图")]
        ACT_EnterMistForestNewbeeMap,
        [EnumLabel("触发事件强制结束")]
        ACT_ForceCompleteEvent,
        [EnumLabel("主线关卡:打开一个可进入的主线关卡")]
        ACT_OpenEnterableStage,
        [EnumLabel("等待界面关闭")]
        ACT_WaitUIHide,
        [EnumLabel("添加敌方单位发言")]
        ACT_Monsterwords,
        [EnumLabel("宠物战斗：移动摄像机")]
        ACT_PetFightCameraMove,
        [EnumLabel("宠物战斗: 启用或禁用摄像机自动移动")]
        ACT_EnableOrDisableCameraAuotMove,
        [EnumLabel("宠物战斗: 启用或禁用摄像机拖拽")]
        ACT_LockOrUnlockFightCameraDrag,
        [EnumLabel("迷雾森林: 等待角色进入指定范围框")]
        ACT_WaitMistPlayerEnterRect,
        [EnumLabel("宠物战斗: 聚焦敌方基地")]
        ACT_FocuseEnemyBase,
        [EnumLabel("创建新手引导实例")]
        ACT_CreateNewbeeInstance,
        [EnumLabel("删除新手引导实例")]
        ACT_RemoveNewbeeInstance,
        [EnumLabel("判断等级大于等于指定数值")]
        ACT_CheckLevelUpper,
        [EnumLabel("进入主线")]
        ACT_EnterMainLine,
        [EnumLabel("关灯")]
        ACT_LightOff,
        [EnumLabel("开灯")]
        ACT_LightOn,
        [EnumLabel("取消迷雾森林移动转盘操作")]
        ACT_CancelMovePandDrag,
        [EnumLabel("UI震动")]
        ACT_ShakeUI,
        [EnumLabel("标记新手引导Tag")]
        ACT_SetNewbeeTag,
        [EnumLabel("等待主线剧情第一个战斗关卡开始")]
        ACT_WaitFirstMainlineBattleStart,
        [EnumLabel("等待主线剧情第二个战斗关卡开始")]
        ACT_WaitSecondMainlineBattleStart,
        [EnumLabel("兑现新手引导迷雾森林奖励(仅一次)")]
        ACT_ClaimNewbeeMistForestReward,
        [EnumLabel("显示图片展示UI并等待关闭")]
        ACT_ShowNewbeeIntroImageView,
        [EnumLabel("显示迷雾森林摇杆UI")]
        ACT_ShowMovePad,
        [EnumLabel("检查指定主线界面上的关卡UI元素的状态,直到为可挑战")]
        ACT_WaitMainStageUIEnableToFight,
        [EnumLabel("启用跳过按钮")]
        ACT_EnableSkipButton,
        [EnumLabel("禁止队伍下阵操作(本次备战界面)")]
        ACT_SetBlockPetDown,
        [EnumLabel("等待主线剧情第三个战斗关卡开始")]
        ACT_WaitThirdMainlineBattleStart,
        [EnumLabel("强制设置主线阵容")]
        ACT_SetCommTeamForm,
        [EnumLabel("等待主线剧情指定战斗关卡开始")]
        ACT_WaitMainlineBattleStart,
        [EnumLabel("打开当前界面的图片介绍界面")]
        ACT_OpenCurrentIntroView,
        [EnumLabel("进入单机战斗")]
        ACT_EnterFightOffline,
        [EnumLabel("开关摄像头聚焦宠物")]
        ACT_FocusPet,
        [EnumLabel("开关战斗AI")]
        ACT_FightAI,
        [EnumLabel("播放宠物动作")]
        ACT_PlayPetAction,
        [EnumLabel("指定宠物发言")]
        ACT_PetTalkPop,
        [EnumLabel("远征:高亮远征出生点周围格子")]
        ACT_HighLightPlayerSpawnCellBorders,
        [EnumLabel("远征:移动远征摄像机到指定位置")]
        ACT_MoveCameraToCellPos,
        [EnumLabel("远征:移动摄像机到玩家出生点位置")]
        ACT_MoveCameraToPlayerSpawn,
        [EnumLabel("宠物战斗:暂停/恢复 战斗逻辑")]
        ACT_PausePetFightLogic,
        [EnumLabel("宠物战斗:进入虚拟宠物战斗")]
        ACT_EnterVirtualPetFight,
        [EnumLabel("宠物战斗:移除指定阵营所有宠物")]
        ACT_DisappearAllCampPet,
        [EnumLabel("宠物战斗:退出战斗")]
        ACT_ExitFightScene,
        [EnumLabel("宠物战斗:移除指定宠物")]
        ACT_DisappearPetByPetIndex,
        [EnumLabel("设置迷雾森林摄像机偏移")]
        ACT_MistCameraOffset,
        [EnumLabel("等待迷雾森林指定单位消失")]
        ACT_WaitMistUnitRemoved,
        [EnumLabel("宠物战斗:添加特效")]
        ACT_PlayEffectOnPet,
        [EnumLabel("宠物战斗:新手战斗结算")]
        ACT_NewbeeFinishBattle,
        [EnumLabel("宠物战斗:宠物聚光")]
        ACT_SpotLightPet,
        [EnumLabel("宠物战斗:等待宠物释放技能")]
        ACT_WaitPetCastSkill,
        [EnumLabel("宠物战斗:聚焦某个点")]
        ACT_FocusPetPoint,
        [EnumLabel("宠物战斗:开始战斗逻辑驱动")]
        ACT_FightStartRun,
        [EnumLabel("宠物战斗:显示/隐藏场上宠物血条")]
        ACT_ShowPetHud,
        [EnumLabel("宠物战斗:进入虚拟宠物战斗编辑模式")]
        ACT_EnterVirtualPetFightEditMode,
        [EnumLabel("宠物战斗:宠物移动（不能影响战斗逻辑）")]
        ACT_PetMoveWithoutLogic,
        [EnumLabel("开关所有战斗单位AI")]
        ACT_AllPetsFightAI,
        [EnumLabel("全局时间缩放(慎用！)")]
        ACT_TimeScale,
        [EnumLabel("宠物战斗:战斗飘字显示、隐藏")]
        ACT_ShowFightHud,
        [EnumLabel("移动指定宠物到编队界面第一位")]
        ACT_MovePetToFirst_PrepareWarUI,
        [EnumLabel("显示特效介绍界面")]
        ACT_ShowIntroEffectView,
        [EnumLabel("询问并进入正式迷雾森林")]
        ACT_AskToMistForest,
        [EnumLabel("等待战前界面无尽尖塔楼层大于等于指定层数")]
        ACT_WaitReadyFightViewEndlessSpireLayer,
        [EnumLabel("等待远征开启")]
        ACT_WaitTheWarFunctionOpen,
        [EnumLabel("迷雾森林添加指定单位发言")]
        ACT_MistUnitSayWords,
        [EnumLabel("宠物战斗:添加魔灵")]
        ACT_CreatePetInBattle,
        [EnumLabel("播放指定Id的四格漫画")]
        ACT_PlayComics,
        [EnumLabel("等待主线移动到指定位置")]
        ACT_WaitMainCameraMovePonit,
        [EnumLabel("直接进入主线可战斗的关卡")]
        ACT_DirectEnterMainLineFight,
        [EnumLabel("显示UI特效")]
        ACT_GuideUIEffect,
        [EnumLabel("关闭UI")]
        ACT_CLOSEUI,
        [EnumLabel("等待训练营移动到指定位置")]
        ACT_WaitTrainingViewCameraMovePonit,
        [EnumLabel("敌方特定魔灵血量低于")]
        ACT_EnemyCurHp,
        [EnumLabel("等待指定关卡战斗结算结果")]
        ACT_WaitBattleResult,
        [EnumLabel("等待战斗时间")]
        ACT_WaitBattleSeconds,
    }

    [Serializable]
    public class DialogConfig
    {
        public bool Left;
        public string HeadRes;
        public int Name;
        public int DialogContent;
        public int AudioId;
    }
}