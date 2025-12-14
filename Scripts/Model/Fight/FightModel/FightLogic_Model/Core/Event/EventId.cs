namespace ETModel
{
    /// <summary>
    /// 非热更层事件ID(正数)
    /// </summary>
    public class EventId
    {
        //连接服务器出错
        public const int ConnectError = 0;
        //连接服务器成功
        public const int ConnectSucc = 1;
        //发送成对协议
        public const int PairProtoSending = 2;
        //所有成对协议收到返回
        public const int PairProtoRecievedAll = 3;


        //暂停战斗
        public const int PauseBattle = 100;
        //继续战斗
        public const int ResumeBattle = 101;
        //战斗速度
        public const int BattleSpeed = 102;
        //播放背景音乐
        public const int PlayBgm = 103;
        //停止背景音乐
        public const int PauseBgm = 104;
        //播放音效
        public const int PlaySound = 105;
        //迷雾森林宝箱数量变化
        public const int OnBoxNumberChanged = 106;
        public const int MistTeamIdChange = 107;
        public const int PauseBattleLogic = 108;
        public const int ResumeBattleLogic = 109;


        public const int PetFightViewShow = 200;
        public const int PetFightViewHide = 201;
        public const int PetFightViewShowEx = 202;

        #region 远征相关
        /// <summary> 本机玩家职位变化 </summary>
        public const int SelfPlayerJobtileLevelChanged = 300;
        /// <summary> 本机玩家远征货币变化 </summary>
        public const int SelfPlayerWarGoldChanged = 301;
        /// <summary> 本机玩家挂机每小时收益变化 </summary>
        public const int SelfPlayerIncomingPerhour = 302;
        /// <summary> 本机玩家装备变化时触发 </summary>
        public const int SelfPlayerEquipStateChanged = 303;
        /// <summary> 本机玩家开门资源变化时触发 </summary>
        public const int SelfPlayerDPAmountChanged = 304;
        /// <summary> 技能装备更新 </summary>
        public const int TheWarSkillUpdate = 305;
        /// <summary> 被服务器踢出远征 </summary>
        public const int TheWarKickout = 306;
        /// <summary> 当占领区域中添加格子时触发 </summary>
        public const int OnAddRegionCell = 307;
        /// <summary> 当占领区域中移除格子时触发 </summary>
        public const int OnRemoveRegionCell = 308;
        /// <summary> 更新队伍数据</summary>
        public const int TheWarTeamUpdate = 309;
        /// <summary> 远征宠物池子更新 </summary>
        public const int TheWarPetPoolUpdate = 310;
        /// <summary> 当宠物选择界面选择的宠物发生变化时触发 </summary>
        public const int OnPetSelectorChanged = 311;
        /// <summary> 当格子属性发生变化后触发 </summary>
        public const int OnCellPropertyChanged = 312;
        /// <summary> 当最后一次领取挂机资源时间发生变化时触发 </summary>
        public const int LastClaimAFKRewardTimeChanged = 313;
        /// <summary> 本机玩家占领格子数量变化时触发 </summary>
        public const int SelfPlayerOccCellChanged = 314;
        /// <summary> 本机玩家体力值变化时触发 </summary>
        public const int SelfPlayerStamiaChanged = 315;
        /// <summary> 玩家格子驻扎数据变化时触发 </summary>
        public const int StationTroopsInfoChanged = 316;
        /// <summary> 当远征阵营信息变化时触发 </summary>
        public const int OnTheWarCampInfoChanged = 317;
        /// <summary> 驻防选中改变</summary>
        public const int OnTheWarGarrisonSelectChanged = 318;
        /// <summary> 当有新的玩家加入远征房间时触发</summary>
        public const int OnTheWarNewPlayerJoin = 319;
        /// <summary> 当远征摄像机所见地图层发生变化时触发</summary>
        public const int OnCameraSeeMapLayerChanged = 320;
        /// <summary> 当战场额外奖励更新时触发 </summary>
        public const int OnExtraBattleRewardGet = 321;
        /// <summary> 远征格子区域发生变化 <summary>
        public const int OnRegionCellChanged = 322;
        #endregion

        #region 迷雾森林相关
        /// <summary> 迷雾森林战利品背包道具携带上限信息发生变化时触发 </summary>
        public const int OnMistLootPackCarryInfoChanged = 401;
        /// <summary> 迷雾森林战利品背包道具丢失时触发 </summary>
        public const int OnMistDropedItemInfo = 402;
        /// <summary> 迷雾森林本机玩家道具变化时触发 </summary>
        public const int OnMistLocalPlayerItemChanged = 403;
        /// <summary> 迷雾森林本机玩家Buff变化时触发 </summary>
        public const int OnMistLocalPlayerBuffChanged = 404;
        /// <summary> 迷雾森林本机玩家获得Boss钥匙时触发 </summary>
        public const int OnMistLocalPlayerLootBossKey = 405;
        /// <summary> 迷雾森林玩家在安全区状态变化触发 </summary>
        public const int OnMistUnitSafeRegionStateChanged = 406;
        /// <summary> 迷雾森林本机玩家攻击模式变化触发 </summary>
        public const int OnMistLocalPlayerAttackModeChanged = 407;
        /// <summary> 当Boss钥匙状态变化时触发 </summary>
        public const int OnBossKeyStateChanged = 408;
        /// <summary> 当本机玩家被召唤时触发 </summary>
        public const int OnMistLocalPlayerBeCalling = 409;
        /// <summary> 当玩家队伍信息发生变化时触发 </summary>
        public const int OnMistLocalPlayerTeamInfoChanged = 410;
        /// <summary> 当本机玩家位置变化时触发 </summary>
        public const int OnMistLocalPlayerPositionChanged = 411;
        /// <summary> 迷宫玩法层数变化时触发 </summary>
        public const int OnMistMazeLeveChanged = 412;
        /// <summary> 迷雾森林移动控制方式改变 </summary>
        public const int OnMistMoveControlTypeChanged = 413;
        /// <summary> 迷雾森林新增小地图可显示单位 </summary>
        public const int OnMistAddMiniMapUnit = 414;
        /// <summary> 迷雾森林移除小地图可显示单位 </summary>
        public const int OnMistRemoveMiniMapUnit = 415;
        /// <summary> 迷雾森林更新小地图可显示单位 </summary>
        public const int OnMistUpdateMiniMapUnit = 416;
        /// <summary> 迷雾森林Hud是否可见改变 </summary>
        public const int OnMistHudVisibleChange = 417;
        /// <summary> 迷雾森林打开区域宝箱 </summary>
        public const int OnMistOpenAreaBox = 418;
        /// <summary> 迷雾森林宝珠数量变化 </summary>
        //public const int OnMistJewelryCountChange = 419;
        /// <summary> 迷雾森林新手任务 </summary>
        public const int OnMistNewbieMission = 420;
        /// <summary> 迷雾森林活动boss阶段改变 </summary>
        public const int OnMistActivityBossStageChange = 421;
        /// <summary> 迷雾森林活动boss剩余血量改变 </summary>
        public const int OnMistActivityBossRemainHpChange = 422;
        /// <summary> 迷雾森林点击NPC按钮 </summary>
        public const int ClickNPC = 423;
        /// <summary> 迷雾森林显示/隐藏封印柱子按钮 </summary>
        public const int ShowSealColumnButton = 424;
        /// <summary> 饿狼警告特效状态改变 </summary>
        public const int WolfWarnEffectState = 425;
        /// <summary> 隐藏魔物id改变 </summary>
        public const int HiddenEvilIdChange = 426;
        /// <summary> 隐藏魔物过期时间改变 </summary>
        public const int HiddenEvilExpireTimeChange = 427;
        /// <summary> 碰撞山洞 </summary>
        public const int TouchCave = 428;
        /// <summary> 显示贪欲商人选择界面 </summary>
        public const int ShowBusinessManChooseView = 429;
        /// <summary> 显示贪欲商人开始弹窗 </summary>
        public const int ShowBusinessManStartMsgBox = 430;
        /// <summary> 显示贪欲商人胜利界面 </summary>
        public const int ShowBusinessManWinView = 431;
        /// <summary> 点击潘神迷宫石门开启按钮 </summary>
        public const int ClickMistMazeDoor = 432;
        /// <summary> 显示迷雾森林动态按钮 </summary>
        public const int OnMistShowDynamicBtn = 433;
        /// <summary> 迷雾森林动态按钮改变 </summary>
        public const int OnMistDynamicBtnChange = 434;
        /// <summary> 迷雾森林新手任务单位添加或删除 </summary>
        public const int OnMistNBTaskUnitAddOrRemove = 435;
        /// <summary> 迷雾森林新手任务状态 </summary>
        public const int OnMistNewBieTaskStateChanged = 436;
        /// <summary> 迷雾森林徽章合宝箱 </summary>
        public const int OnMistLavaBadgeCombine = 437;
        /// <summary> 迷雾森林玩家说话 </summary>
        public const int OnMistPlayerSayWord = 438;
        /// <summary> 迷雾森林贪欲商人死亡 </summary>
        public const int OnMistBusinessManDead = 439;
        /// <summary> 本机玩家开门序号改变 </summary>
        public const int LocalPlayerFateDoorIndexChange = 440;
        /// <summary> 创建本机玩家 </summary>
        public const int OnMistLocalPlayerCreate = 441;
        /// <summary> 本机玩家待死亡状态改变 </summary>
        public const int OnMistLocalPlayerWaitingDeadState = 442;
        /// <summary> 迷雾森林活动boss被移除 </summary>
        public const int OnMistActivityBossRemoved = 443;
        #endregion

        #region 服务器红点
        /// <summary>
        /// 更新服务器红点
        /// </summary>
        public const int OnServerRedPointUpdate = 500;
        #endregion

        #region 擂台赛特权更新
        public const int CrossArenaVipChange = 600;
        #endregion
        public const int TestBattleResult = 9999;












        #region 战斗(10100-10099)
        //=========================战斗(10100-10099)================================
        //拖拽卡片
        public const int FightDragCard = 10001;
        //开始拖拽卡片
        public const int FightBeginDragCard = 10002;
        //结束拖拽卡片
        public const int FightEndDragCard = 10003;
        //客户端发送战斗指令
        public const int FightClientCMDSend = 10004;
        //服务端发送战斗指令
        public const int FightServerCMDSend = 10005;
        //PVP发送战斗指令给服务端
        public const int PVPSyncCMDToServer = 10006;
        //PVE同步战斗指令给服务端
        public const int PVESyncCMDToServer = 10007;
        //PVE批量同步战斗指令给服务端（闪断重连时）
        public const int PVEBatchSyncCMDToServer = 10008;
        //PVP战斗双方都掉线了(观战者收到这个事件弹出退出提示框，避免卡死在观战界面）
        public const int BothOfflineInFight = 10009;
        //更新己方基地血量
        public const int UpdateSelfBasementHp = 10010;
        //更新敌方季度血量
        public const int UpdateEnemyBasementHp = 10011;
        //战线位置更新
        public const int UpdateBattleLinePos = 10012;

        //卡牌上阵
        public const int PetCardOnBattle = 10014;
        //添加卡牌池
        public const int PetCardsAdd = 10015;
        //卡牌改变状态(派发给UI的事件)
        public const int PetCardChangeStateForUI = 10018;
        //添加多个卡牌（派发给UI的事件)
        public const int PetCardsAddForUI = 10019;
        //宠物上场cd开始冷却
        public const int DropSelfPetCDBegin = 10021;
        //宠物上场cd结束冷却
        public const int DropSelfPetCDEnd = 10022;
        //请求使用好友助阵
        public const int RequestUseAssistance = 10023;
        //拖拽玩家技能
        public const int FightDragPlayerSkill = 10024;
        //开始拖拽玩家技能
        public const int FightBeginDragPlayerSkill = 10025;
        //结束拖拽玩家技能
        public const int FightEndDragPlayerSkill = 10026;
        //使用玩家技能（派发给UI的事件）
        public const int UsePlayerSkillForUI = 10027;
        //发送放置宠物命令
        public const int SendDropPetCMD = 10028;
        //发送使用玩家技能命令
        public const int SendUsePlayerSkillCMD = 10029;
        //宠物战斗三秒倒计时结束后
        public const int FightRun = 10030;
        //取消玩家技能拖拽
        public const int FightCancelDragPlayerSkill = 10031;
        //取消卡牌拖拽
        public const int FightCancelDragCard = 10032;
        //记录自动战斗时，因cd中未能手动拖放成功的宠物
        public const int FightRecordManualDropPet = 10033;
        //战斗逻辑开始
        public const int FightStart = 10034;
        //使用好友助阵
        public const int UseAssistance = 10040;
        //更新自动战斗状态
        public const int UpdateAutoFight = 10050;
        //改变自动战斗状态
        public const int ChangeAutoFight = 10051;
        //更新或新增一个战斗buff图标显示
        public const int UpdateOrAddBuffDisplay = 10052;
        //当进入战斗时触发
        public const int OnEnterBattle = 10053;
        //手动释放宠物必杀技
        public const int ManualUsePetUltimateSkill = 10054;
        //打印战斗校验参数
        public const int PrintCheckParam = 10055;
        //变暗，高亮其中一只宠物
        public const int DarkAllExcept = 10056;
        //取消变暗
        public const int CancelDarkAll = 10057;

        //结束拖拽卡片
        public const int FightClickCard = 10058;
        //宠物血量改变
        public const int PetHpChange = 10059;
        #endregion


        #region 战斗结果条件(10100-10199)
        //=========================战斗结果条件(10100-10199)================================
        //战斗时间到
        public const int BattleTimeOut = 10100;
        //基地被摧毁
        public const int BasementBroken = 10101;
        //杀死怪物
        public const int KillMonster = 10102;
        //杀死boss
        public const int KillBoss = 10103;
        #endregion


        #region 战斗结算(10200-10299)
        //==========================战斗结算(10200-10299)===================================
        //对boss造成伤害
        public const int FightDmgBoss = 10200;
        //提前记录对boss造成的伤害（避免boss被秒，立即结算时伤害还未记录）
        public const int FightDmgBossPreProcess = 10201;
        //战斗结算(前端)
        public const int BattleResult = 10202;
        //客户端判断战斗胜利
        public const int BattleWin = 10203;
        //统计伤害
        public const int StatisticDamage = 10210;
        //统计治疗
        public const int StatisticCure = 10211;
        //战斗结果指令
        public const int BattleResultCMD = 10212;
        //统计攻击次数
        public const int StatisticAttackTimes = 10213;
        //统计命中次数
        public const int StatisticHitTimes = 10214;
        #endregion


        #region 战斗单位事件（20000-29999）
        //==========================战斗单位事件（20000-29999）===============================
        //战斗单位死亡（包括基地）
        public const int LiveObjectDead = 20000;
        //创建战斗单位（不包括基地）
        public const int CreateFightObject = 20001;
        //敌方单位释放终结技
        public const int EnemyCastUltimateSkill = 20002;
        //活动boss被伤害量更新
        public const int ActivityBossDmgUpdate = 20003;
        //战斗单位属性改变
        public const int LiveObjectPropertyChange = 20004;
        //宠物上阵
        public const int PetOnBattle = 20005;
        //宠物技能插画展示触发
        public const int PetSkillShowTrigger = 20006;
        //宠物技能插画展示结束
        public const int PetSkillShowEnd = 20007;
        //宠物使用技能
        public const int PetCastSkill = 20008;
        //宠物创建
        public const int PetCreate = 20009;
        //宠物死亡
        public const int PetDead = 20010;
        //宠物出生
        public const int PetBorn = 20011;
        //宠物释放技能（新手引导用）
        public const int PetCastSkill_NewBee = 20012;
        #endregion


        #region Session连接（30000-31000）
        //==========================Session连接（30000-31000）========================================
        public const int SessionConnectSucc = 30000;
        public const int SessionConnectError = 30001;
        #endregion

        #region 新手引导（40000-49999）
        //显示迷雾森林新手NPC动态按钮
        public const int ShowMistNewbieNpcDynamicBtn = 40000;
        #endregion

    }

}
