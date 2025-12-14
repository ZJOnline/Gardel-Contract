using ETHotfix.Proto;
using ETModel;
using ETModel.Proto;
using Excel;
using FightLogic_Hotfix.Scripts.Battle;
using FightLogic_Hotfix.Scripts.Battle.BattleDriver;
using FightLogic_Hotfix.Scripts.Data;
using GameClass;
using Google.Protobuf.Collections;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace ETHotfix.GameManager
{
    public partial class FightManager : GameDocManagerBase
    {
        private FightLogic _fightLogic;
        private FightConfigManager _fightConfigManager;
        public event Action<int> OnReceiveEnemyQuickChat;
        private bool _isInitFightViewer;
        private bool _isFightLoading;


        private CS_EnterFight CacheEnterRequest;
        public SC_EnterFight CacheEnterResponse { private set; get; }
        public SC_BattleResult CacheResultResponse { private set; get; }


        public Dictionary<EnumFunction, SC_MonsterDifficulty> MonsterDifficultyDic = new Dictionary<EnumFunction, SC_MonsterDifficulty>();

        protected override void OnInit()
        {
            base.OnInit();
            _fightLogic = new FightLogic();
            _fightConfigManager = GameDocument.Instance.FightConfigManager;
        }

        public override void Reset()
        {
            MonsterDifficultyDic.Clear();
            CacheEnterRequest = null;
            CacheEnterResponse = null;
            CacheResultResponse = null;
            _cacheStatisticData = null;
            FightLogicEnd();
            FightViewerEnd();
        }

        #region 协议收发
        /// <summary>
        /// 发送弹幕talkType：1 文字 2 表情
        /// </summary>
        /// <param name="talkType">1 文字 2 表情</param>
        /// <param name="talkFixedId"></param>
        /// <param name="msg"></param>
        public async void SendBattleBulletCha(int talkType, int talkFixedId, string msg = null)
        {
            var response = await ETHotfix.Proto.MessageSendHelper.CsBattlebulletcha(new CS_BattleBulletCha()
            {
                TalkType = talkType,
                BattleId = BattleId,
                TalkFixedId = talkFixedId,
                TalkFree = string.IsNullOrEmpty(msg) ? string.Empty : msg
            });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }
        public void SendQuickChatCode(int chatCode)
        {
            if (BattleType != C_BattleTypeEnum.PVP) return; //PVE战斗不发送快捷聊天

            ETHotfix.Proto.MessageSendHelper.Send(new CS_BattleChat { QuickChatId = chatCode });
        }

        [MessageHandler(ETHotfix.Proto.MessageId.SC_BattleChatData)]
        private void ReceiveEnemyQuickChat(SC_BattleChatData msg)
        {
            OnReceiveEnemyQuickChat?.Invoke(msg.QuickChatId);
        }

        /// <summary>
        /// 请求进入战斗
        /// </summary>
        /// <param name="battleSubType"></param>
        /// <param name="skipBattle">是否直接跳过战斗</param>
        /// <param name="paramList"></param>
        public async ETTask<SC_EnterFight> TosFightEnter(BattleSubTypeEnum battleSubType, bool skipBattle, params string[] paramList)
        {
            RepeatedField<string> paramField = new RepeatedField<string>();
            if (paramList != null)
            {
                paramField.AddRange(paramList);
            }
            CS_EnterFight tos = new CS_EnterFight() { Type = battleSubType, ParamList = paramField, SkipBattle = skipBattle };
            return await TosFightEnter(tos);
        }

        private async ETTask<SC_EnterFight> TosFightEnter(CS_EnterFight tos)
        {
            CacheEnterRequest = tos;
            ReportLogManager.Instance.ReportRecording(FeaturesEnum.EnterFight);
            return await ETHotfix.Proto.MessageSendHelper.CsEnterfight(tos, 1, true);
        }


        [MessageHandler(ETHotfix.Proto.MessageId.SC_EnterFight)]
        private void TocFightStart(SC_EnterFight enterFightData)
        {
            ReportLogManager.Instance.ReportRecordEnd(FeaturesEnum.EnterFight);
            FightStart(enterFightData);
        }

        [MessageHandler(ETHotfix.Proto.MessageId.SC_BattleRevertData)]
        private void TocBattleRevert(SC_BattleRevertData revertData)
        {
            GameDocument.Instance.ReconnectManager.OnBattleRevert(revertData);
        }



        /// <summary>
        /// 发送战斗结果
        /// </summary>
        /// <param name="battleId"></param>
        /// <param name="winCamp"></param>
        /// <param name="paramList"></param>
        /// <param name="keyFrameList"></param>
        /// <param name="remainPetList"></param>
        public void TosFightResult(long battleId, int winCamp, bool isGMEnd = false)
        {
            CS_BattleResult tos = FightDataUtil.GetBattleResult(BattleLogic);
            tos.BattleId = battleId;
            tos.WinnerCamp = winCamp;
            tos.IsGMEnd = isGMEnd;
            TosFightResult(tos);
        }

        /// <summary>
        /// 发送当前战斗结果
        /// </summary>
        public void TosFightResult()
        {
            CS_BattleResult tos = FightDataUtil.GetBattleResult(BattleLogic);
            TosFightResult(tos);
        }

        public void TosFightResult(CS_BattleResult tos)
        {
            if (!GameDocument.Instance.IsLoginFlowOver)
                return;
            if (tos.WinnerCamp == (int)BattleLogic.SelfCamp)
            {
                EventManager.Dispatch(ETModel.EventId.BattleWin);
            }
            ReportLogManager.Instance.ReportRecording(FeaturesEnum.BattleResult);
            ETHotfix.Proto.MessageSendHelper.Send(tos);
            GameDocument.Instance.FightCheckManager.PrintCheckParam();
        }

        [MessageHandler(ETHotfix.Proto.MessageId.SC_BattleResult)]
        public async void TocFightResult(SC_BattleResult battleResult)
        {
            ReportLogManager.Instance.ReportRecordEnd(FeaturesEnum.BattleResult);
            if (battleResult.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                CacheResultResponse = battleResult;
                ProcessFightResultBySubType(battleResult);
                if (IsCurBattle(battleResult.BattleId))
                {
                    if (SceneSwitcher.IsLoading)
                    {
                        await Awaiters.Until(() => !SceneSwitcher.IsLoading);
                    }
                    //非正常结束（gm命令、投降）
                    if (!BattleLogic.IsFinish)
                    {
                        BattleLogic.ForceFinish(battleResult.WinnerCamp);
                    }
                    //正常结束
                    else
                    {
                        if (FightViewer.BattleView != null && !FightViewer.BattleView.IsFinish && !FightViewer.BattleView.IsSkip)
                        {
                            await Awaiters.Until(() => FightViewer.BattleView == null || FightViewer.BattleView.IsFinish);
                        }
                    }
                }
                OnBattleResultFromServer(battleResult);
            }
            else
            {
                TipsView.ShowTipsView(battleResult.RetCode.RetCode_, battleResult.RetCode.Params);
            }
        }

        public void TosLoadFinished(long battleId)
        {
            if (IsCurBattle(battleId))
            {
                ETHotfix.Proto.MessageSendHelper.SendById(ETHotfix.Proto.MessageId.CS_LoadFinished);
            }
        }

        [MessageHandler(ETHotfix.Proto.MessageId.SC_BattleStart)]
        private void TocBattleStart(SC_BattleStart data)
        {
            FightStartRun(data.BattleId);
        }

        public void TosFrameData(BattleOperation operation, int frameIndex)
        {
            CS_FrameData frameData = (CS_FrameData)MessagePool.Instance.Fetch<CS_FrameData>();
            frameData.FrameIndex = frameIndex;
            frameData.Operation = operation;
            TosFrameData(frameData);
            MessagePool.Instance.Recycle(frameData);
        }

        public void TosFrameData(CS_FrameData frameData)
        {
            if (BattleLogic != null
                 && !BattleLogic.IsFinish
                 && !BattleLogic.FightStartData.isClientBattle)
            {
                ETModel.Proto.MessageSendHelper.Send(frameData);
            }
        }

        [MessageHandler(ETModel.Proto.MessageId.SC_FrameData)]
        private void TocFrameData(SC_FrameData frameData)
        {
            EventManager.Dispatch(EventId.FightServerCMDSend, frameData);
        }

        public void TosBattlePveRevertData(CS_BattlePveRevertData data)
        {
            ETHotfix.Proto.MessageSendHelper.Send(data);
        }

        public void TosEnterRemainBattle()
        {
            ETHotfix.Proto.MessageSendHelper.SendById(ETHotfix.Proto.MessageId.CS_EnterNextBattle);
        }

        public void TosMonsterDifficulty(EnumFunction enumFunction)
        {
            ETHotfix.Proto.MessageSendHelper.Send(new CS_MonsterDifficulty() { Function = enumFunction });
        }

        [MessageHandler(ETHotfix.Proto.MessageId.SC_MonsterDifficulty)]
        public void TocMonsterDifficulty(SC_MonsterDifficulty monsterDifficulty)
        {
            if (!MonsterDifficultyDic.ContainsKey(monsterDifficulty.Function))
            {
                MonsterDifficultyDic.Add(monsterDifficulty.Function, monsterDifficulty);
            }
            else
            {
                MonsterDifficultyDic[monsterDifficulty.Function] = monsterDifficulty;
            }

        }
        #endregion



        public async void ExitFightScene(Action backMainSceneAction, bool needSwitchScene = true)
        {
            if (!_isFightLoading)
            {
                bool isInFightScene = FightViewer.IsInFightScene;
                BattleSubTypeEnum battleSubType = BattleSubType;
                FightLogicEnd();
                FightViewerEnd();
                EffectAssetManager.Instance.DisposeAllCachAssets();
                AvatarAssetsManager.Instance.DisposeAllCachAssets();
                EffectAssetManager.Instance.CacheLimitCount = 10;
                GameDoc.UIManager.SetUiInstanceCacheLimitDefault();

                if (!needSwitchScene) return;

                var mistBattleManager = GameDocument.Instance.MistBattleManager;
                if (battleSubType == BattleSubTypeEnum.BsteVirtualFight)
                {
                    GameDoc.ClientFightManager.ExitVirtualFight();
                }
                else
                {
                    if (mistBattleManager.MistEnv != null && mistBattleManager.MistEnv.ConnectVirtualServer)
                    {
                        await mistBattleManager.SwitchToMistBattleSence();
                    }
                    else if (CacheResultResponse != null && CacheResultResponse.IsInMistForest)
                    {
                        await mistBattleManager.SwitchToMistBattleSence();
                    }
                    else if (GameDoc.TheWarManager.Environment != null)
                    {
                        var theWarView = GameDoc.UIManager.GetUIViewModel<TheWarView>();
                        bool isWarShown = theWarView != null && theWarView.UIState == UIObject.EnumViewState.Shown;
                        if (!isWarShown)
                        {
                            bool res = await GameDoc.TheWarManager.RequestEnter(true);
                            if (!res)
                            {
                                await SwitchToMainSceneFromFight(isInFightScene);
                            }
                            else
                            {
                                await Awaiters.Until(() =>
                                {
                                    var warView = GameDoc.UIManager.GetUIViewModel<TheWarView>();
                                    return warView != null && warView.UIState == UIObject.EnumViewState.Shown;
                                });
                            }
                        }
                    }
                    else
                    {
                        await SwitchToMainSceneFromFight(isInFightScene);
                    }
                    backMainSceneAction?.Invoke();
                }
            }
            else
            {
                FightViewerEnd();
            }
        }

        private async ETTask SwitchToMainSceneFromFight(bool isInFightScene)
        {
            if (isInFightScene)
            {
                await SceneSwitcher.BeginSwitchPageback("MainScene", LoadingView.ViewStyle.Cloud);
            }
        }

        public void OnBattleResult(WinCampEnum winCampEnum, bool isGm)
        {
#if FIGHT_CHECK
            GameDocument.Instance.FightCheckManager.OnBattleResult();
#else
            int winCamp = (int)winCampEnum;
            BattleResultEnum resultEnum = WinCampToResult(winCampEnum);
            long battleId = BattleId;
            if (BattleDataConverter.IsVirtualFight((int)BattleSubType))
            {
                return;
            }
            else if (BattleLogic != null && BattleLogic.PlayMode == BattlePlayMode.Watch)
            {
                return;
            }
            else if (BattleLogic != null && BattleLogic.IsClientBattle)
            {
                var resultResponse = new SC_BattleResult();
                resultResponse.RetCode = new RetCode();
                resultResponse.RetCode.RetCode_ = RetCodeEnum.RceSuccess;
                resultResponse.BattleId = battleId;
                resultResponse.WinnerCamp = winCamp;
                if (resultEnum == BattleResultEnum.Win)
                {
                    resultResponse.RewardList = GameDoc.FightConfigManager.GetWinRewards2(BattleLogic.FightMakeConfig.id);
                }
                TocFightResult(resultResponse);
            }
            else if (IsPlayback)
            {
                TocFightResult(CacheResultResponse);
            }
            else
            {
                TosFightResult(battleId, winCamp, isGm);
            }
#endif
        }

        public void FightStart(SC_EnterFight enterFightData, RepeatedField<SC_FrameData> revertFrameData = null, int revertFrameIndex = 0, BattlePlayMode playMode = BattlePlayMode.None)
        {
            if (enterFightData.RetCode == null || enterFightData.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                FightMake fightMakeConfig = _fightConfigManager.GetFightMakeConfig(enterFightData.FightMakeId);
                if (fightMakeConfig == null)
                {
                    Log.Error("关卡配置FightMake不存在此Id：" + enterFightData.FightMakeId);
                    TosFightResult(enterFightData.BattleId, 2);
                }
                else
                {
                    CacheEnterResponse = enterFightData;
                    FightStartData fightStartData = FightDataUtil.WrapFightStartData(enterFightData, playMode);
                    EnterFight(fightStartData, revertFrameData, revertFrameIndex);
                }
            }
            else
            {
                if (enterFightData.RetCode.RetCode_ == RetCodeEnum.RceBattleUsedTeamNotHavePet)
                {
                    switch (enterFightData.SubType)
                    {
                        case BattleSubTypeEnum.BsteTraining:
                        case BattleSubTypeEnum.BstePatrol:
                            GameDocument.Instance.UIManager.ShowUI<PatrolPrepareWarView>().SetData(enterFightData.SubType);
                            break;
                        default:
                            var teamType = GameDoc.PrepareWarManager.GetTeamTypeByBattleSubType(enterFightData.SubType);
                            GameDoc.UIManager.ShowUI<PrepareWar>().SetEnterType(enterFightData.SubType, teamType);
                            break;
                    }
                }
                else if (enterFightData.RetCode.RetCode_ == RetCodeEnum.RceBattleEnemyPetIsEmpty)
                {
                    ReadyFightNewView view = GameDocument.Instance.UIManager.GetUIViewModel<ReadyFightNewView>();
                    if (view != null && view.UIState == UIObject.EnumViewState.Shown)
                    {
                        view.Hide();
                    }
                }
                else
                {
                    TipsView.ShowTipsView(enterFightData.RetCode.RetCode_, enterFightData.RetCode.Params);
                }
            }
        }

        public void EnterFight(FightStartData fightStartData, RepeatedField<SC_FrameData> revertFrameData = null, int revertFrameIndex = 0)
        {
            switch (fightStartData.playMode)
            {
                case BattlePlayMode.PureLogic:
                    fightStartData.openExternalAuto = true;
                    FightLogicBegin(fightStartData);
                    FightStartRun(fightStartData.battleId);
                    break;
                case BattlePlayMode.Check:
                    fightStartData.openExternalAuto = false;
                    FightLogicBegin(fightStartData);
                    break;
                case BattlePlayMode.ClientPlayback:
                case BattlePlayMode.ServerPlayback:
                case BattlePlayMode.Watch:
                    fightStartData.openExternalAuto = false;
                    FightLogicBegin(fightStartData);
                    SwitchToFightScene(fightStartData, revertFrameData, revertFrameIndex).Coroutine();
                    break;
                default:
                    CacheResultResponse = null;
                    fightStartData.openExternalAuto = IsBattleAutoFight(fightStartData.battleSubType);
                    FightViewerEnd();
                    FightLogicBegin(fightStartData);
                    SwitchToFightScene(fightStartData, revertFrameData, revertFrameIndex).Coroutine();
                    //TestSwitchToFightScene(fightStartData);
                    break;
            }
        }

        private void TestSwitchToFightScene(FightStartData fightStartData)
        {
            GameDocument.Instance.UIManager.DisposeAllUI();
            FightViewerBegin();
            GameDocument.Instance.UIManager.ShowUI<PetFightView>();
            FightStartRun(fightStartData.battleId);
        }

        private async ETVoid SwitchToFightScene(FightStartData fightStartData, RepeatedField<SC_FrameData> revertFrameData = null, int revertFrameIndex = 0)
        {
            _isFightLoading = true;
            GameDoc.UIManager.GetUIViewModel<MinecraftTipView>()?.Hide();

            LoadingView.ViewStyle style = LoadingView.ViewStyle.PetFight;
            var playerInfoList = fightStartData.playerInfoList;
            if (playerInfoList.Count > 1 && playerInfoList[0].petList.Count > 0 && playerInfoList[1].petList.Count > 0 && !fightStartData.isClientBattle)
            {
                style = LoadingView.ViewStyle.Arena;
            }
            await SceneSwitcher.BeginSwitch<PetFightView>(SceneSwitcher.FightScene, style, LoadingView.ViewSubStyle.None,
            async (setProgress) =>
            {
                try
                {
                    EffectAssetManager.Instance.DisposeAllCachAssets();
                    AvatarAssetsManager.Instance.DisposeAllCachAssets();
                    EffectAssetManager.Instance.CacheLimitCount = int.MaxValue;
                    GameDoc.UIManager.SetUIIsntanceCacheLimitForFight();

                    if (GameDoc.MistBattleManager.MistEnv != null && !GameDoc.MistBattleManager.MistEnv.ConnectVirtualServer)
                        GameDoc.MistBattleManager.ExitMistBattleNotSwitchScene();
                    //清空ui特效缓存
                    GameDoc.UIManager.UIEffect.Reset();
                    //清空ui中展示的宠物
                    UnitManager.Instance.RemoveAllUnits();
                    setProgress(0.1f);
                    await Awaiters.NextFrame;

                    //断线重连追帧
                    if (revertFrameData != null)
                    {
                        _battleDriver.RevertCMD(revertFrameIndex, revertFrameData);
                        setProgress(0.2f);
                        await Awaiters.NextFrame;
                    }
                    //资源预加载
                    GameDocument.Instance.FightPreloadManager.StartPreload(fightStartData).Coroutine();
                    while (GameDocument.Instance.FightPreloadManager.GetPreloadProgress() < 1)
                    {
                        setProgress(0.2f + 0.75f * GameDocument.Instance.FightPreloadManager.GetPreloadProgress());
                        await Awaiters.NextFrame;
                    }
                    //战斗显示层
                    FightViewerBegin();
                    //上报pvp加载完成
                    if (fightStartData.playMode == BattlePlayMode.Normal
                    && fightStartData.battleType == C_BattleTypeEnum.PVP
                    && (revertFrameData == null || revertFrameIndex <= 0))
                    {
                        TosLoadFinished(fightStartData.battleId);
                    }
                    //战斗开始
                    else if (!BattleDataConverter.IsVirtualFight(fightStartData.battleSubType))
                    {
                        FightStartRun(fightStartData.battleId);
                    }

                    setProgress(1);
                    await Awaiters.NextFrame;
                }
                catch (Exception e)
                {
                    Log.Error(e.ToString());
                }
            });
            _isFightLoading = false;

            //检测是否战斗已结束
            if (BattleLogic == null || BattleLogic.IsFinish)
            {
                if (CacheResultResponse != null && CacheResultResponse.BattleId == BattleId)
                {
                    OnBattleResultFromServer(CacheResultResponse);
                }
                else
                {
                    ExitFightScene(null);
                }
            }
        }


        //开始战斗逻辑层
        public BattleLogic FightLogicBegin(FightStartData fightStartData)
        {
            var battleLogic = _fightLogic.FightBegin(fightStartData, EventManager.Dispatch);
            FightDriverInit();
            SetFightPlaySpeed(FightSpeed);
            GameDocument.Instance.FightCheckManager.PrintCheckParam();
            return battleLogic;
        }

        //结束战斗逻辑层
        public void FightLogicEnd(bool ignorDriver = false)
        {
            if (!ignorDriver)
            {
                FightDriverDispose();
            }
            _fightLogic.FightEnd();
        }

        //战斗真正开始
        public void FightStartRun(long battleId)
        {
            if (IsCurBattle(battleId))
            {
                CurFightStartRun();
            }
        }

        public void CurFightStartRun()
        {
            BattleLogic.IsStart = true;
            FightDriverStart();
        }

        //开始战斗显示层
        public void FightViewerBegin()
        {
            InitFightViewer();
            FightViewer.FightBegin(BattleLogic, PlayTimeSpace);
            GameDocument.Instance.FightAudioManager.SetTimeSpace(PlayTimeSpace);
        }

        //结束战斗显示层
        public void FightViewerEnd()
        {
            FightViewer.FightEnd();
            GameDocument.Instance.FightAudioManager.Clear();
        }

        public void FightViewerSkip()
        {
            FightViewer.FightSkip();
        }


        private BaseBattleDriver _battleDriver;
        private void FightDriverInit()
        {
            FightDriverDispose();
            var battleLogic = BattleLogic;
            _battleDriver = GetDriver(battleLogic.FightStartData.playMode, battleLogic.FightStartData.battleType);
            _battleDriver.Init(battleLogic);
        }
        private void FightDriverStart()
        {
            _battleDriver?.Start();
        }

        private void FightDriverDispose()
        {
            if (_battleDriver != null)
            {
                _battleDriver.Dispose();
                _battleDriver = null;
            }
        }

        public void RevertCMDDuringBattle(long battleId, int lastFrameIndex, RepeatedField<SC_FrameData> dataList)
        {
            if (_battleDriver != null)
            {
                if (_battleDriver is ServerBattleDriver)
                {
                    if (!_battleDriver.IsRunning)
                    {
                        if (lastFrameIndex <= 0)
                        {
                            TosLoadFinished(battleId);
                        }
                        else
                        {
                            FightStartRun(battleId);
                        }
                    }
                }
                _battleDriver.RevertCMDDuringBattle(lastFrameIndex, dataList);
            }
        }

        private BaseBattleDriver GetDriver(BattlePlayMode playMode, C_BattleTypeEnum battleType)
        {
            switch (playMode)
            {
                case BattlePlayMode.PureLogic:
                    return new PureLogicBattleDriver();
                case BattlePlayMode.Check:
                    return new CheckBattleDriver();
                case BattlePlayMode.ClientPlayback:
                case BattlePlayMode.ServerPlayback:
                    return new PlaybackBattleDriver();
                case BattlePlayMode.Watch:
                    return new ServerBattleDriver();
                default:
                    switch (battleType)
                    {
                        case C_BattleTypeEnum.PVE:
                            return new ClientBattleDriver();
                        case C_BattleTypeEnum.PVP:
                            return new ServerBattleDriver();
                    }
                    Log.Error("unkown battle model:" + battleType);
                    break;
            }
            return null;
        }


        private void InitFightViewer()
        {
            if (!_isInitFightViewer)
            {
                _isInitFightViewer = true;
                FightViewer.SetHasFightUIFuc(HasFightUI);
                FightViewer.SetUICamera(GameObject.Find("Global/UICamera").GetComponent<Camera>());
                FightViewer.SetUIRoot(GameDocument.Instance.UIManager.UIRootCanvas.gameObject);
                FightViewer.SetLoadSpriteAction(UISpriteLoader.SetSprite);
            }
        }

        private bool HasFightUI()
        {
            return GameDocument.Instance.UIManager.GetUIViewModel<PetFightView>() != null;
        }


        #region 派发战斗事件
        public void Dispatch(int eventIdx, params object[] param)
        {
            if (BattleLogic == null)
            {
                EventManager.Dispatch(eventIdx, param);
            }
            else
            {
                BattleLogic.EventComponent.Dispatch(eventIdx, param);
            }
        }
        #endregion


        #region 再次挑战
        /// <summary>
        /// 失败界面是否显示再次挑战按钮
        /// </summary>
        /// <returns></returns>
        public bool EnableTryAgain
        {
            get
            {
                if (CacheEnterRequest == null)
                    return false;
                if (BattleLogic == null)
                    return false;
                if (BattleLogic.PlayMode == BattlePlayMode.ServerPlayback || BattleLogic.PlayMode == BattlePlayMode.Watch)
                    return false;
                BattleSubTypeEnum subType = (BattleSubTypeEnum)BattleLogic.BattleSubType;
                BattleSubTypeConfig config = GameDocument.Instance.ExcelLoader.GetExcelData<BattleSubTypeConfig>()["id"][BattleLogic.BattleSubType];
                return config.enabletryagain;
            }
        }
        /// <summary>
        /// 再次进入战斗
        /// </summary>
        public void ReEnterFight()
        {
            CacheEnterRequest.SkipBattle = false;//失败后不能跳过战斗
            TosFightEnter(CacheEnterRequest);
        }
        #endregion

        #region 战斗内跳过
        public bool IsShowSkipBtn
        {
            get
            {
                if (BattleLogic == null)
                    return false;
                BattlePlayMode playMode = BattleLogic.PlayMode;
                if (playMode == BattlePlayMode.Normal)
                {
                    BattleSubTypeEnum subType = (BattleSubTypeEnum)BattleLogic.BattleSubType;
                    switch (subType)
                    {
                        case BattleSubTypeEnum.BsteArena:
                            return true;
                        default:
                            return false;
                    }
                }
                else
                {
                    return false;
                }
            }
        }

        /// <summary>
        /// 战斗内跳过战斗，直接出结果
        /// </summary>
        public void SkipInBattle()
        {
            if (!IsShowSkipBtn)
                return;
            if (BattleLogic == null || BattleLogic.IsFinish)
                return;
            if (_battleDriver is ClientBattleDriver clientDriver)
            {
                FightViewerSkip();
                clientDriver.SkipBattle();
            }
        }
        #endregion


        #region 下一场战斗
        public bool EnableEnterNext
        {
            get
            {
                if (BattleLogic == null)
                    return false;
                BattleSubTypeEnum subType = (BattleSubTypeEnum)BattleLogic.BattleSubType;
                switch (subType)
                {
                    case BattleSubTypeEnum.BsteEndlessSpire:
                        return GameDocument.Instance.EndlessSpireManager.CanChallengeNextLvl();
                    case BattleSubTypeEnum.BsteBossTower:
                        if (GetStarNum() > 0)//达到扫荡条件后，不可进入下一场
                            return false;
                        var info = GameDocument.Instance.BossTowerManager.GetBossTowerInfoByFightMakeId(BattleLogic.FightMakeConfig.id);
                        if (info != null && GameDocument.Instance.BossTowerManager.TodayRemainingTime > 0)
                        {
                            return info.passLimit + GameDocument.Instance.PlayerManager.VipAddition.plusboostowertimes - info.passCount > 0;
                        }
                        return false;
                    case BattleSubTypeEnum.BsteNewForeignInvasion:
                        {
                            if (GameDocument.Instance.ForeignInvasionManager.CurStatusEnum == NewForeignInvasionStatusEnum.NfiseOpen && GameDocument.Instance.ForeignInvasionManager.BuildInfoDic.ContainsKey(GameDocument.Instance.ForeignInvasionManager.CurAttckBuildId))
                            {
                                var buildInfo = GameDocument.Instance.ForeignInvasionManager.BuildInfoDic[GameDocument.Instance.ForeignInvasionManager.CurAttckBuildId];
                                return buildInfo.remainWave > 0;
                            }
                            return false;
                        }
                    case BattleSubTypeEnum.BsteMainLineCheckPoint:
                        {
                            return GameDoc.MainLineManager.CheckNextBattle();
                        }
                    default:
                        return false;
                }
            }
        }

        public async void EnterNext()
        {
            if (BattleLogic == null)
                ExitFightScene(null);
            BattleSubTypeEnum subType = (BattleSubTypeEnum)BattleLogic.BattleSubType;
            bool skipBattle = CacheEnterResponse == null ? false : CacheEnterResponse.SkipBattle;
            skipBattle &= !FightViewer.IsInFightScene;
            switch (subType)
            {
                case BattleSubTypeEnum.BsteEndlessSpire:
                    TosFightEnter(BattleSubTypeEnum.BsteEndlessSpire, skipBattle, (GameDocument.Instance.EndlessSpireManager.SaveSpireLv + 1).ToString());
                    return;
                case BattleSubTypeEnum.BsteBossTower:
                    var info = GameDocument.Instance.BossTowerManager.GetBossTowerInfoByFightMakeId(BattleLogic.FightMakeConfig.id);
                    if (info != null)
                    {
                        TosFightEnter(BattleSubTypeEnum.BsteBossTower, skipBattle, info.id.ToString(), info.fightMakeId.ToString());
                        return;
                    }
                    break;
                case BattleSubTypeEnum.BsteNewForeignInvasion:
                    if (GameDocument.Instance.ForeignInvasionManager.BuildInfoDic.ContainsKey(GameDocument.Instance.ForeignInvasionManager.CurAttckBuildId))
                    {
                        TosFightEnter(BattleSubTypeEnum.BsteNewForeignInvasion, skipBattle, GameDocument.Instance.ForeignInvasionManager.CurAttckBuildId.ToString());

                    }
                    break;
                case BattleSubTypeEnum.BsteMainLineCheckPoint:
                    {
                        var ret = await GameDoc.MainLineManager.EnterNextBattle(skipBattle);
                        if (ret)
                        {
                            return;
                        }
                    }
                    break;
            }
            ExitFightScene(null);
        }
        #endregion

        //投降
        public void OnSurrender()
        {
            EventManager.Dispatch(EventId.BattleResultCMD, WinCampEnum.Surrender, false);
        }

        private void ProcessFightResultBySubType(SC_BattleResult battleResult)
        {
            GameDoc.PrepareWarManager.SaveBattleWin(battleResult.BattleSubType, battleResult.WinnerCamp == 1);
            switch(battleResult.BattleSubType)
            {
                //通知新手引导主线关卡胜利
                case BattleSubTypeEnum.BsteMainLineCheckPoint:
                    if (BattleLogic == null)
                        return;
                    if ((int)BattleLogic.SelfCamp == battleResult.WinnerCamp)
                    {
                        EventManager.Dispatch(HotfixEventId.MainlineStageClearLogic);
                    }
                    else
                    {
                        EventManager.Dispatch(HotfixEventId.MainlineStageFailedLogic);
                    }
                    break;
                //清除迷雾森林奖励缓存
                case BattleSubTypeEnum.BsteMistForest:
                    MistLootPack.CachedFightTreasure = null;
                    break;
            }
        }

        public void OnBattleResultFromServer(SC_BattleResult battleResult)
        {
            if (IsNewbeeFight(battleResult.FightMakeId) && !IsInBattle)
                return;
            if (IsInBattle && BattleId != battleResult.BattleId)
                return;
            CampEnum selfCamp = CampEnum.Blue;
            if (BattleLogic != null)
            {
                selfCamp = BattleLogic.SelfCamp;
            }
            else if (CacheEnterResponse != null)
            {
                selfCamp = (CampEnum)CacheEnterResponse.Camp;
            }
            CampEnum winCampEnum = (CampEnum)battleResult.WinnerCamp;
            PetFightSettleView.FightResult result;
            if (winCampEnum == CampEnum.None)
            {
                result = PetFightSettleView.FightResult.Draw;
            }
            else if (winCampEnum == selfCamp)
            {
                if (FightDataUtil.IsBattleCanWin(BattleLogic))
                {
                    result = PetFightSettleView.FightResult.Win;
                }
                else
                {
                    result = PetFightSettleView.FightResult.End;
                }
            }
            else
            {
                result = PetFightSettleView.FightResult.Lose;
            }
            EventManager.Dispatch(HotfixEventId.NewbieBattleResult, battleResult.FightMakeId, result);
            ShowPetFightSettleView(result, battleResult, BattleSubType);
        }

        //弹出结算界面
        private void ShowPetFightSettleView(PetFightSettleView.FightResult result, SC_BattleResult battleResult, BattleSubTypeEnum battleSubType)
        {
            EventManager.Dispatch(HotfixEventId.FightResultByBattleSubType, BattleSubType, result);
            GameDoc.UIManager.ShowUI<PetFightSettleView>().SetResult(result, battleResult, battleSubType);
        }

        //自动战斗
        public bool AutoFight
        {
            get
            {
                return IsBattleAutoFight(BattleLogic.BattleSubType);
            }
            set
            {
                SetBattleAutoFightSwitch(BattleLogic.BattleSubType, value);
                Dispatch(ETModel.EventId.UpdateAutoFight, AutoFight);
            }
        }

        public bool IsBattleAutoFight(int battleSubType)
        {
            return GetBattleAutoFightSwitch(battleSubType) && IsAutoFightUnlock();
        }

        private void SetBattleAutoFightSwitch(int battleSubType, bool isAutoFight)
        {
            string key = GetBattleAutoFightSwitchPrefsKey(battleSubType);
            PlayerPrefsUtils.SetInt(key, isAutoFight ? 1 : 0);
        }

        private bool GetBattleAutoFightSwitch(int battleSubType)
        {
            string key = GetBattleAutoFightSwitchPrefsKey(battleSubType);
            int result = PlayerPrefsUtils.GetInt(key);
            if (result >= 0)
            {
                return result == 1 ? true : false;
            }
            else
            {
                var config = GameDocument.Instance.ExcelLoader.GetExcelData<BattleSubTypeConfig>()["id"][battleSubType];
                bool isDefaultAutoFight = config.autofightswitchgroup > 0;
                PlayerPrefsUtils.SetInt(key, isDefaultAutoFight ? 1 : 0);
                return isDefaultAutoFight;
            }
        }

        private string GetBattleAutoFightSwitchPrefsKey(int battleSubType)
        {
            var config = GameDocument.Instance.ExcelLoader.GetExcelData<BattleSubTypeConfig>()["id"][battleSubType];
            return PlayerPrefsUtils.AutoFightSwitch + config.autofightswitchgroup;
        }

        public bool IsAutoFightUnlock()
        {
            return GameDocument.Instance.MainLineManager.MainLineHookCheckNode >= GameDocument.Instance.GameConfig.unlockautofight;
        }

        public string GetPlayerName(C_PlayerBaseInfo cPlayerBaseInfo)
        {
            if (cPlayerBaseInfo.playerNameId > 0)
            {
                return GameDocument.Instance.StrLib[cPlayerBaseInfo.playerNameId];
            }
            else
            {
                return cPlayerBaseInfo.playerName;
            }
        }
    }
}
