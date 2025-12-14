namespace ETHotfix
{
    /// <summary>
    /// 热更层事件ID(负数)
    /// </summary>
    public static class HotfixEventId
    {
        //合成一次宠物
        public const int PetComposite = -1;
        //保存一次备战
        public const int TeamConfigSaved = -2;
        //主线关卡通关(UI表现上)
        public const int MainlineStageClearByUI = -3;
        //主线关卡通关(逻辑上)
        public const int MainlineStageClearLogic = -4;
        //主线关卡通关(逻辑上)
        public const int MainlineStageClearLogicWithStageId = -5;
        //主线关卡失败(逻辑上)
        public const int MainlineStageFailedLogic = -6;

        public const int NewbeeMainViewCenter = -7;

        //指定主线关卡通关
        public const int SpecifyMainlineStageClear = -10;
        public const int SpecifyMainlineStageEffect = -11;
        public const int SpecifyMainlineStageNoEffect = -12;


        #region 迷雾森林相关
        /// <summary> 迷雾森林活动发生变化时触发 </summary>
        public const int OnMistActivityChanged = -200;
        public const int OnDailyProgressChanged = -201;
        /// <summary> 当其他玩家拒绝了本机玩家发起的邀请入队请求时触发 </summary>
        public const int OnOtherPlayerRefuseJoinTeam = -202;
        /// <summary> 迷雾森林每日免费进入次数变化时触发 </summary>
        public const int MistDailyFreeEntryCountChanged = -203;
        /// <summary> 迷雾森林宝箱开启次数剩余变化 </summary>
        public const int MistTreasureBoxRemainOpenTimeChanged = -204;
        /// <summary> 迷雾森林规则加载 </summary>
        public const int MistRuleLoaded = -205;
        /// <summary> 迷雾森林规则卸载 </summary>
        public const int MistRuleUnLoaded = -206;
        /// <summary> 迷雾森林界面刷新 </summary>
        public const int MistUIRefresh = -207;
        /// <summary> 迷雾森林信息文本添加时触发 </summary>
        public const int MistInfoTextAdd = -208;
        /// <summary> 迷雾森林错误消息提示添加时触发 </summary>
        public const int MistErrorBroadcastTextAdd = -210;
        /// <summary> 当本机玩家迷雾森林积分发生变化时触发 </summary>
        public const int MistLocalPlayerScoreChanged = -211;
        /// <summary> 当需要显示BOSS钥匙位置时触发 </summary>
        public const int MistShowBossKeyPos = -212;
        /// <summary> 当迷雾森林添加队友按钮点击时触发 </summary>
        public const int MistAddTeammateBtnClicked = -212;
        /// <summary> 当迷迷宫路线改变时触发 </summary>
        public const int MistMazeTowardChanged = -213;
        /// <summary> 背包数据改变时触发 </summary>
        public const int MistLootPackChanged = -214;
        /// <summary> 商店限购次数数据改变时触发 </summary>
        public const int MistShopGoodsTimesChanged = -215;
        /// <summary> 迷宫采集数量改变时触发 </summary>
        public const int MistMazeItemCollectTimesChanged = -216;
        /// <summary> 迷宫任务 </summary>
        public const int MistMazeMissStateChanged = -217;
        /// <summary> 抓鬼房间状态改变时触发 </summary>
        public const int MistGhostBusterRoomStateChaned = -218;
        /// <summary> 抓鬼房间排行榜数据改变时触发 </summary>
        public const int MistGhostBusterRankDataStateChaned = -219;
        /// <summary> 抓鬼房间鬼怪数量变化时触发</summary>
        public const int MistGhostBusterCountStateChaned = -220;
        /// <summary> 抓鬼总积分变化时触发 </summary>
        public const int MistGhostBusterTotalScoreChaned = -221;
        /// <summary> 迷雾森林体力变化时触发 </summary>
        public const int MistLocalPlayerStaminaChanged = -222;
        /// <summary> 迷雾森林每层任务变化时触发 </summary>
        public const int UpdateMistSweepTask = -223;
        /// <summary> 迷雾森林扫荡变化时触发 </summary>
        public const int MistMapInfoSweepChanged = -224;
        /// <summary> 迷雾森林被通缉时触发 </summary>
        public const int MistMapWantedPlayerChanged = -225;
        /// <summary> 迷雾Boss排行榜 </summary>
        public const int MistBossRankChanged = -226;
        /// <summary> 迷雾Boss状态 </summary>
        public const int MistBossState = -227;
        /// <summary> 迷雾</summary>
        public const int MistShowPosEliteEffect = -228;
        /// <summary> NPC任务变化 </summary>
        public const int MistNpcTaskChanged = -229;
        /// <summary> 迷雾森林目标任务变化 </summary>
        public const int MistMapTargetMissionChanged = -230;
        /// <summary> 迷雾森林新手任务变化 </summary>
        public const int MistMapNewbieTaskChanged = -231;
        /// <summary> 完成任意迷雾森林新手任务 </summary>
        public const int FinishAnyMistNBTask = -232;
        /// <summary> 接收迷雾森林新手任务 </summary>
        public const int AcceptMistNBTask = -233;
        /// <summary> 主线获得神器碎片 </summary>
        public const int GetArtifactFragments = -234;
        /// <summary> 迷雾森林使用vip技能 </summary>
        public const int UseMistSkill = -235;
        /// <summary> 显示迷雾森林小地图数据 </summary>
        public const int MistUpdateMiniMapData = -236;
        /// <summary> 选择迷雾森林地图 </summary>
        public const int SelectMistMap = -237;
        #endregion

        #region 神器相关
        public const int OnArtifactStarLevelChanged = -300;
        #endregion

        #region 无尽成就相关
        public const int OnStepNodeStateChanged = -400;
        #endregion

        #region 备战技能变动
        public const int OnPrepareSkillIdChanged = -500;
        #endregion

        #region PetTreasure活动相关
        public const int OnRecordMessageUpdated = -600;

        public const int OnMissionUpdated = -601;

        public const int OnEffectUpdated = -602;

        #endregion

        #region 矿区
        /// <summary> 矿区每日产出变化时触发 </summary>
        public const int OnMineDailyProduValueChanged = -700;
        /// <summary> 矿区等级信息变化时触发 </summary>
        public const int OnMineGradeChanged = -701;
        #endregion

        #region 在线活动
        /// <summary>
        /// 在线活动有任务完成
        /// </summary>
        public const int OnlineActivityFinshAward = -800;


        //符文密藏
        /// <summary>
        /// 初始话符文密藏活动红点
        /// </summary>
        public const int RuneTreasureInitRedPoint = -810;
        /// <summary>
        /// 查看符文密藏活动红点
        /// </summary>
        public const int RuneTreasureLookRedPoint = -811;
        /// <summary>
        /// 符文密藏任务
        /// </summary>
        public const int RuneTreasureMissionRedPoint = -812;
        /// <summary>
        /// 符文密藏阶段奖励
        /// </summary>
        public const int RuneTreasureStateRewardRedPoint = -813;
        /// <summary> 首充状态变化 </summary>
        public const int OnFirstPayEnableChanged = -814;
        #endregion

        #region 远征
        /// <summary> 每张地图的第一次进入触发 </summary>
        public const int FirstEnterTheWarRoom = -900;
        /// <summary> 赢得一次远征战斗时触发 </summary>
        public const int BattleWinAtTheWar = -901;
        #endregion

        #region 登录相关
        public const int OnLoginExtraExcuted = -1000;
        public const int OnLoginSuccess = -1001;
        public const int OnExitLogin = -1002;
        #endregion

        #region 虚拟战斗
        /// <summary> 进入虚拟战斗 </summary>
        public const int EnterVirtualFight = -1100;
        #endregion

        #region 批量兑换界面
        public const int OnExchangeBatchViewChanged = -1200;
        #endregion

        #region 战前准备界面
        public const int OnReadyFightViewOpen_EndlessLayer = -1300;
        #endregion

        #region 新手引导
        public const int OnClickPointerUIInvalidRegion = -1400;
        public const int UserRefusedMistAskEnter = -1401;
        //新手引导战斗结算
        public const int NewbieBattleResult = -1402;
        public const int OnHookRewardViewUpdate = -1403;
        public const int OnComicsPlayComplet = -1404;
        #endregion

        #region 通用排行榜界面
        /// <summary> 当通用排行榜界面选择的排行对象发生变化时触发 </summary>
        public const int OnUniversalSelectRankInstanceChanged = -1500;
        /// <summary> 当通用排行榜界面Toggle控件选中时触发 </summary>
        public const int OnUniversalToggleClicked = -1501;
        #endregion

        #region 荣耀之路
        /// <summary> 当赔率发生变化时触发 </summary>
        public const int OnGloryRoadOddChanged = -1600;
        /// <summary> 当玩家下注时触发 </summary>
        public const int OnGloryRoadSupportPlayerChanged = -1601;
        /// <summary> 当竞猜数据变化时触发 </summary>
        public const int OnGloryRoadBettingDataChanged = -1602;
        /// <summary> 当竞猜弹幕飞出屏幕时触发 </summary>
        public const int OnGloryRoadBettingMsgFlyOut = -1603;
        /// <summary> 当收到弹幕消息时触发 </summary>
        public const int OnGloryRoadBettingMsgReceived = -1604;
        /// <summary> 当收到竞猜记录时触发 </summary>
        public const int OnGloryRoadBettingRecordReceived = -1605;
        /// <summary> 当是否能竞猜发生变化触发</summary>
        public const int OnGloryRoadBettingEnaleChange = -1606;
        /// <summary> 当初始化竞猜记录时触发</summary>
        public const int OnInitGloryRoadBettingRecord = -1607;
        /// <summary> 当初查看竞猜记录时触发</summary>
        public const int OnLookGloryRoadRecord = -1608;
        #endregion

        #region  大富翁
        /// <summary>
        /// 刷新主界面红点
        /// </summary>
        public const int RichManRefreshRedPoint = -1700;

        #endregion

        #region 活动阶段奖励

        public const int ActivityInitStageRewardInfo = -1800;
        public const int ActivityUpdateStageRewardInfo = -1801;

        #endregion

        #region 资源副本
        /// <summary>
        /// 刷新资源主界面红点
        /// </summary>
        public const int ResourceBattleRefreshRedPoint = -1900;
        #endregion

        #region 充值
        /// <summary>
        /// 完成充值
        /// </summary>
        public const int OnPurchaseCompleteAction = -2000;
        #endregion

        #region 兑换活动
        public const int ActivityExchangeUpdate = -2100;
        #endregion
        #region 宝石铭文
        /// <summary> 选择宝石后 </summary>
        public const int OnSelectInscriptionAction = -4000;
        #endregion

        #region 训练场

        /// <summary> 训练场开启 </summary>
        public const int TrainingOpenInfo = -2200;
        /// <summary> 训练场使用道具更新 </summary>
        public const int TrainingUsedItemRefresh = -2201;

        #endregion

        #region BuyTicketView
        public const int BuyTicketTimesChange = -2300;
        #endregion

        #region 弹幕
        /// <summary>
        /// 弹幕飞出消息
        /// </summary>
        public const int BarrageMsgFlyOut = -2400;
        /// <summary>
        /// 弹幕接受消息
        /// </summary>
        public const int BarrageMsgReceived = -2401;
        public const int BarrageExpressionMsgReceived = -2402;
        #endregion

        #region 疯狂对决
        public const int CrazyDuelTeamDataChanged = -2401;
        #endregion

        #region 组队
        /// <summary>
        /// 开始显示线的动画
        /// </summary>
        public const int CrossArenaCopyStartShowLine = -2600;
        /// <summary>
        /// 组队副本画完线
        /// </summary>
        public const int CrossArenaCopyEndLineEnd = -2601;
        /// <summary>
        ///  组队副本画完一段实线，只包含事件点，不包含虚的起始点
        /// </summary>
        public const int CrossArenaCopyDrawRealLineEnd = -2602;
        /// <summary>
        ///  动画播完后刷新点（注意该动画只是一段）
        /// </summary>
        public const int CrossArenaCopyRefreshPoint = -2603;
        /// <summary>
        /// 开始显示线的动画前需要先划线
        /// </summary>
        public const int PreCrossArenaCopyStartShowLine = -2604;
        #endregion
        #region 宠物相关
        /// <summary>
        /// 提示进阶的材料宠物
        /// </summary>
        public const int TipAdvanceMatrialsPet = -2700;
        /// <summary>
        /// 查看了符文红点
        /// </summary>
        public const int LookAllRuneRedPoint = -2701;
        #endregion

        #region 战斗结果

        /// <summary> 战斗结果推送 </summary>
        public const int FightResultByBattleSubType = -2800;


        #endregion
        #region 断线通用逻辑
        public const int OnModuleReconnect = -2900;
        #endregion

        #region 擂台

        /// <summary>
        /// 带参数ContestArenaPlayerData
        /// </summary>
        public const int ContestArenaAddOrUpdatePlayer = -3000;
        /// <summary>
        /// 带参数playerid
        /// </summary>
        public const int ContestArenaRemovePlayer = -3001;
        /// <summary>
        /// 玩家气泡
        /// </summary>
        public const int ContestArenaPlayerChat = -3002;
        /// <summary>
        /// 移除擂台id
        /// </summary>
        public const int ContestArenaRemoveTable = -3003;

        #endregion

        #region 星空宝藏

        public const int StarrySkyChooseUpdate = -4000;

        #endregion

        #region 主界面
        public const int MainViewUpdate = -5000;
        #endregion

        #region 服务器红点
        /// <summary>
        /// 查看服务器红点
        /// </summary>
        public const int ReadServerRedPoint = -6000;
        #endregion
    }
}
