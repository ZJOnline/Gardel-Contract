using ETHotfix.GameManager.MistRule;
using ETModel;
using ETModel.Proto;
using Excel;
using ExcelModelBase;
using GameClass;
using GPCommon;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ETHotfix.GameManager
{
    public class MistBattleManager : GameDocManagerBase, IUpdatableManager
    {
        public MistBattleEnvironment MistEnv { get; private set; }
        public MistForestIniter Initer { get; private set; }
        public int MapId => MistEnv != null ? MistEnv.MapId : default;
        public EnumMistRuleKind CurrentMapRule
        {
            get
            {
                var mapConf = MistWorldMapConfig["mapid"][MapId];
                if (mapConf != null)
                    return (EnumMistRuleKind)mapConf.maprule;
                else
                    return EnumMistRuleKind.EmrkNull;
            }
        }



        public List<string> CurrentMapRuleUIList
        {
            get
            {
                var mapConf = MistWorldMapConfig["mapid"][MapId];
                if (mapConf != null)
                {
                    var ruleUiConfig = MistRuleUIConfig["id"][mapConf.mistruleid];
                    if (ruleUiConfig != null)
                    {
                        return ruleUiConfig.prefablist;
                    }
                    else
                    {
                        return new List<string>();
                    }
                }
                else
                    return new List<string>();
            }
        }

        private MultiKeyDictionary<MistWorldMapConfig> MistWorldMapConfig => GameDocument.Instance.ExcelLoader.GetExcelData<MistWorldMapConfig>();
        private MultiKeyDictionary<MistRuleUIConfig> MistRuleUIConfig => GameDocument.Instance.ExcelLoader.GetExcelData<MistRuleUIConfig>();

        /// <summary> 规则加载器 </summary>
        public RuleLoader RuleLoader { get; private set; } = new RuleLoader();
        /// <summary> 迷雾森林商店 </summary>
        public MistItemShop ItemShop { get; private set; }

        /// <summary>// 点金台未领取的奖励信息 </summary>
        public List<MistAlchemyData> MistAlchemyDatas { get; private set; }

        /// <summary> 本机玩家信息 </summary>
        public BattlePlayerInfo LocalPlayerInfo
        {
            get
            {
                if (MistEnv != null && MistEnv.ConnectVirtualServer)
                {
                    var playerInfo = GetPlayerInfo(GameDocument.Instance.PlayerManager.PlayerId);
                    playerInfo.AvatorId = GameDoc.PlayerManager.AvatarId;
                    playerInfo.BattleValue = GameDoc.PlayerManager.TotalAbility;
                    playerInfo.IsValid = true;
                    playerInfo.Level = GameDoc.PlayerManager.PlayerLv;
                    playerInfo.PlayerId = GameDoc.PlayerManager.PlayerIdInLong;
                    playerInfo.PlayerName = GameDoc.PlayerManager.PlayerName;
                    return playerInfo;
                }
                else
                {
                    return GetPlayerInfo(GameDocument.Instance.PlayerManager.PlayerId);
                }
            }
        }
        public bool BackToSafeRegion { get; set; }

        private Dictionary<int, int> m_treasureBoxOpenTimeRemaiDict = new Dictionary<int, int>();
        /// <summary> 获取每日宝箱可开启次数剩余 </summary>
        public int GetTreasureBoxOpenTimeRemain(int specialType)
        {
            m_treasureBoxOpenTimeRemaiDict.TryGetValue(specialType, out int remainTime);
            return remainTime;
        }
        public void SetTreasureBoxOpenTimeRemain(int specialType, int value)
        {
            m_treasureBoxOpenTimeRemaiDict[specialType] = value;
            EventManager.Dispatch(HotfixEventId.MistTreasureBoxRemainOpenTimeChanged);
        }

        public string MistChatChannle = string.Empty;

        /// <summary> 当队伍信息发生变化时触发 </summary>
        public event Action OnTeamInfoChanged;
        /// <summary> 当缓存玩家信息发生变化时触发 </summary>
        public event Action OnCachePlayerInfoChanged;
        /// <summary> 当房间中玩家发生变化时触发 </summary>
        public event Action OnPlayerListInRoomChanged;
        /// <summary> 当有新单位创建时触发 </summary>
        public event Action<MistUnit> OnNewUnitAdd;
        /// <summary> 当有单位移除时触发 </summary>
        public event Action<MistUnit> OnUnitRemoved;
        /// <summary> 当收到服务器广播时触发 </summary>
        public event Action<EnumMistTipsType, IList<MistTipsParma>> OnBroadCastTip;
        /// <summary> 当迷雾森林中获得奖励物品时触发 </summary>
        public event Action<List<Proto.Reward>> OnRewardPeeked;

        private Dictionary<long, BattlePlayerInfo> m_playerInfoCache = new Dictionary<long, BattlePlayerInfo>();
        private MistBattleEffector m_effecter;
        public int EliteMonsterRewardTimes { private set; get; }

        private bool _isExitingMistBattle;

        private int _selectMapId;
        public int SelectMapId
        {
            get { return _selectMapId; }
            set
            {
                _selectMapId = value;
                EventManager.Dispatch(HotfixEventId.SelectMistMap);
            }
        }

        protected override void OnInit()
        {
            MistBattleEnvironment.ExcelGetter = GameDocument.Instance.ExcelLoader;
            MistBattleEnvironment.SetSpriteRender = (sp, spriteName) => UISpriteLoader.SetSprite(sp, spriteName);
            MistBattleEnvironment.SetSprite = (img, spriteName, setPerfect) => img.SetSprite(spriteName, setPerfect);
            MistBattleEnvironment.BuffEffectGetter = BuffEffectGetter;
            MistBattleEnvironment.BuffShowEffectGetter = BuffShowEffectGetter;
            MistBattleEnvironment.MistEffectGetter = MistEffectGetter;
            MistBattleEnvironment.EffectReleaser = EffectRelease;
            MistBattleEnvironment.LocalStringGetter = LocalStringGetter;
            MistBattleEnvironment.MistLightRange = GameDocument.Instance.GameConfig.mistlightrange;
            MistBattleEnvironment.PlayerInfoGetter = GameDoc.MistBattleManager.GetPlayerInfo;
            MistBattleEnvironment.ServerTimeGetter = () => CommonTools.ServerTime;
            MistBattleEnvironment.MistSpineGetter = MistSpineGetter;
            MistBattleEnvironment.MistSpineReleaser = ReleaseSpine;
            MistBattleEnvironment.UIEffectGetter = GameDocument.Instance.UIManager.UIEffect.GetUIEffect;
            MistBattleEnvironment.UIEffectReleaser = GameDocument.Instance.UIManager.UIEffect.ReleaseUIEffect;
            MistBattleEnvironment.CheckItemLimited = (carryId) =>
            {
                var lootPack = GetCurrentMistLootPack();
                if (lootPack != null) return lootPack.CheckLimited(carryId);
                else return false;
            };
            MistBattleEnvironment.GetPlayerName = (playerId) =>
            {
                return GameDocument.Instance.MistBattleManager.GetPlayerInfo(playerId).PlayerName;
            };
            MistBattleEnvironment.ShowDisplayRewardUI = (rawRewardData) =>
            {
                Proto.SC_DisplayRewards fakeMsg = new Proto.SC_DisplayRewards
                {
                    RewardSource = Proto.RewardSourceEnum.RseMistForest,
                    RewardList = new Google.Protobuf.Collections.RepeatedField<ETHotfix.Proto.Reward>
                     {
                          new Proto.Reward{   RewardType =  (Proto.RewardTypeEnum)rawRewardData[0],Id = rawRewardData[1],Count = rawRewardData[2]}
                     }
                };
                GameDoc.PlayerManager.DisplayRewards(fakeMsg);
            };

            MistBattleVirtualServer.EnterFightAction = GameDoc.ClientFightManager.EnterFight;

            RuleLoader.Init();

            ItemShop = new MistItemShop(this);
            MistAlchemyDatas = new List<MistAlchemyData>();
            EventManager.Regist(EventId.OnMistLocalPlayerTeamInfoChanged, OnMistEnv_TeamInfoChanged);
        }

        /// <summary>
        /// 获取迷雾森林修正等级
        /// </summary>
        /// <returns></returns>
        public int GetMistFixLevel()
        {
            var playerLv = GameDocument.Instance.PlayerManager.PlayerLv;

            var config = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.MistCommonConfig>()["mistlevel"][RuleLoader.CommonRule.CurEnterMistMapId];

            return config != null ? config.reviselevel : 1;
            //foreach (MistCommonConfig conf in GameDocument.Instance.ExcelLoader.GetExcelData<MistCommonConfig>())
            //{
            //    var min = conf.entrancelevelsection[0];
            //    var max = conf.entrancelevelsection[1];
            //    if (playerLv >= min && playerLv < max)
            //    {
            //        return conf.reviselevel;
            //    }
            //}

            //return 1;
        }


        MistLootPack GetMistLootPack(EnumMistRuleKind rule)
        {
            return RuleLoader.GetRuleInstance<MistRule.MistRule>(rule)?.LootPack;
        }

        public MistLootPack GetCurrentMistLootPack()
        {
            if (MistEnv == null) return default;
            return RuleLoader.GetRuleInstance<MistRule.MistRule>(CurrentMapRule)?.LootPack;
        }

        public MistRule.MistRule GetCurrentMistRule()
        {
            return RuleLoader.GetRuleInstance<MistRule.MistRule>(CurrentMapRule);
        }

        private string LocalStringGetter(int strId)
        {
            return GameDoc.StrLib[strId];
        }

        private GameObject BuffShowEffectGetter(int buffId)
        {
            return m_effecter?.GetBuffShowEffect(buffId);
        }

        private void EffectRelease(GameObject effectGo)
        {
            m_effecter?.ReleaseEffect(effectGo);
        }

        private GameObject BuffEffectGetter(int buffId)
        {
            return m_effecter?.GetBuffEffect(buffId);
        }

        private GameObject MistEffectGetter(string effectName)
        {
            return m_effecter?.GetEffect(effectName);
        }

        public GameObject MistSpineGetter(string spineName)
        {
            return m_effecter?.GetSpine(spineName);
        }

        public void ReleaseSpine(GameObject spineGo)
        {
            m_effecter?.ReleaseSpine(spineGo);
        }

        public void UpdateMistLevel()
        {
            MessageSendHelper.SendById(MessageId.CS_RequestMistBaseInfo);
        }

        public BattlePlayerInfo GetPlayerInfo(string strPlayerId)
        {
            if (long.TryParse(strPlayerId, out long playerId))
            {
                return GetPlayerInfo(playerId);
            }

            return default;
        }

        public List<BattlePlayerInfo> GetPlayerInfoInRoom()
        {
            return m_playerInfoCache.Values.ToList();
        }

        public BattlePlayerInfo GetPlayerInfo(PlayerUnit unit)
        {
            if (unit != null)
                return GetPlayerInfo(unit.PlayerId);
            else
                return default;
        }

        /// <summary> 获得当前战场中的玩家信息 </summary>
        /// <param name="playerId"></param>
        /// <returns></returns>
        public BattlePlayerInfo GetPlayerInfo(long playerId)
        {
            //if (playerId == 0) return null;

            if (!m_playerInfoCache.ContainsKey(playerId))
            {
                QueryPlayerInfoFromServer(playerId);
                m_playerInfoCache.Add(playerId, new BattlePlayerInfo());
                OnCachePlayerInfoChanged?.Invoke();
            }

            return m_playerInfoCache[playerId];
        }

        public void BeginJoinMistForest(EnumMistRuleKind ruleKind)
        {
            ReportLogManager.Instance.ReportRecording(FeaturesEnum.JoinMistForest);
            MessageSendHelper.Send(new CS_JoinMistForest() { MistRule = ruleKind });
        }

        [MessageHandler(MessageId.SC_JoinMistForest)]
        private void BeginJoinMistForestResponse(SC_JoinMistForest response)
        {
            if (response.RetCode != MistRetCode.MrcSuccess)
            {
                TipsView.ShowTipsView(response.RetCode);

                if (response.RetCode == MistRetCode.MrcNoPetTeam)
                {
                    GameDoc.UIManager.ShowUI<PrepareWar>().SetEnterType(Proto.BattleSubTypeEnum.BsteMistForest, Proto.TeamTypeEnum.TteMistForest);
                }
            }
            else
            {

                SwitchToMistBattleSence();
            }
        }

        public void BegionJoinMistForestOffline(int mapId)
        {
            if (MistEnv != null) return;

            MistForestRoomInfo roomInfo = MistBattleVirtualServer.CreateOfflineEnvironmentRoomInfo(mapId, GameDoc.PlayerManager.PlayerId);
            RefreshBattleEnvironmentByRoominfo(roomInfo, true);

            SwitchToMistBattleSence();
        }

        void RefreshBattleEnvironmentByRoominfo(MistForestRoomInfo roomInfo, bool virtualServer = false)
        {
            MistChatChannle = $"MistBattle{roomInfo.RoomId}";
            GameDoc.ChatManager.JoinChannelChatServices(MistChatChannle, "迷雾森林房间");
            EliteMonsterRewardTimes = roomInfo.EliteMonsterRewardTimes;
            m_playerInfoCache.Clear();
            if (roomInfo.TeamInfo != null)
            {
                //提前填充队友信息到缓存中
                FillPlayerInfoCache(roomInfo.TeamInfo.TeamMember);
            }
            //填充房间内玩家列表信息
            FillPlayerInfoCache(roomInfo.PlayerInfoList);
            //构造初始化数据
            var initData = new MistBattleInitInfo(roomInfo, GameDoc.PlayerManager.PlayerId);
            initData.VirtualServer = virtualServer;
            //初始化战斗逻辑
            InitBattle(initData);
            MistAlchemyDatas = roomInfo.AlchemyData.ToList();
            RuleLoader.CommonRule.SetVipData(roomInfo);
        }

        void QueryPlayerInfoFromServer(params long[] playerIds)
        {
            if (MistEnv == null || MistEnv.ConnectVirtualServer) return;

            var request = new CS_MistForestPlayerInfo();
            request.PlayerId.AddRange(playerIds.Select(p => p.ToString()));
            MessageSendHelper.Send(request);
        }

        [MessageHandler(MessageId.SC_MistForestPlayerInfo)]
        void OnReceivePlayerInfo(SC_MistForestPlayerInfo msg)
        {
            foreach (var playerInfo in msg.PlayerInfo)
            {
                if (long.TryParse(playerInfo.Id, out long playerId))
                {
                    GetPlayerInfo(playerId).Parse(playerInfo);
                }
            }
        }

        [MessageHandler(MessageId.SC_ReplyInviteJoinTeamRet)]
        void ReplyInviteJoinTeam(SC_ReplyInviteJoinTeamRet msg)
        {
            if (msg.RetCode != MistRetCode.MrcSuccess)
            {
                EventManager.Dispatch(HotfixEventId.OnOtherPlayerRefuseJoinTeam, msg.TargetId);
                TipsView.ShowTipsView(msg.RetCode);
            }
        }

        [MessageHandler(MessageId.SC_ReplyApplyToMistTeamRet)]
        void ReplyApplyToMistTeam(SC_ReplyApplyToMistTeamRet msg)
        {
            if (msg.RetCode != MistRetCode.MrcSuccess)
            {
                TipsView.ShowTipsView(msg.RetCode);
            }
        }

        [MessageHandler(MessageId.SC_MistForestRoomInfo)]
        void OnReceiveRoomInfo(SC_MistForestRoomInfo msg)
        {
            ReportLogManager.Instance.ReportRecordEnd(FeaturesEnum.JoinMistForest);
            RefreshBattleEnvironmentByRoominfo(msg.RoomInfo);
            if (msg.IsRevert)
            {
                var battleui = GameDoc.UIManager.GetUIViewModel<MistForestBattleUI>();
                if (battleui != null)
                    battleui.RefreshUI();
            }
            else
            {
                RuleLoader.ReceiveRoomInfoPostHandler();
            }
        }

        public void GhostBusterRuleRoomInfo(MistForestRoomInfo roomInfo)
        {
            ReportLogManager.Instance.ReportRecordEnd(FeaturesEnum.JoinMistForest);
            RefreshBattleEnvironmentByRoominfo(roomInfo);
            SwitchToMistBattleSence();
            GameDoc.MistBattleManager.RuleLoader.GhostBusterRule.CSLoadGhostBusterFinish();
        }


        [MessageHandler(MessageId.SC_ExchangeMistForest)]
        async void OnReceiveSwitchLevelMessage(SC_ExchangeMistForest switchMsg)
        {
            if (switchMsg.RoomInfo == null)
            {
                ExitMistBattle();
                return;
            }

            Initer = null;
            RefreshBattleEnvironmentByRoominfo(switchMsg.RoomInfo);
            await SwitchToMistBattleSence();

            await Awaiters.NextFrame;
            AudioManager.PlaySound(61);
        }

        //缓存战斗指令队列,在初始化战斗逻辑类后,执行所有缓存的指令并清除
        private List<SC_BattleCmd> cacheCmdList = new List<SC_BattleCmd>();

        [MessageHandler(MessageId.SC_BattleCmd)]
        void OnReceiveBattleCmd(SC_BattleCmd msg)
        {
            if (MistEnv != null)
            {
                MistEnv.CmdExecuter.OnReceivedBattleCommand(msg);
            }
            else
            {
                cacheCmdList.Add(msg);
            }
        }

        [MessageHandler(MessageId.SC_KickOutFromMistForest)]
        async void OnReceiveBattleCmd(SC_KickOutFromMistForest msg)
        {
            List<List<int>> temp = new List<List<int>>();
            var lootPack = GetCurrentMistLootPack();
            if (lootPack != null)
            {
                //显示迷雾森林战利品背包中的奖励
                foreach (var item in lootPack.GetAllItems())
                {
                    var conf = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.MistLootPackCarryConfig>()["id"][item.RewardId];
                    if (conf != null && conf.onlyuseinmist == false)
                    {
                        temp.Add(new List<int> { item.RewardType, item.RewardId, item.Amount });
                    }
                }
            }
            if (GameDocument.Instance.FightManager.CacheResultResponse != null)
            {
                GameDocument.Instance.FightManager.CacheResultResponse.IsInMistForest = false;
            }
            await ExitMistBattle();

            if (temp.Count > 0)
                CommGetView.Invoke(temp);
        }

        [MessageHandler(MessageId.SC_MistEnterPlayerInfo)]
        void OnReceiveEnterPlayerInfo(SC_MistEnterPlayerInfo msg)
        {
            FillPlayerInfoCache(msg.PlayerInfo);

            OnPlayerListInRoomChanged?.Invoke();
        }

        [MessageHandler(MessageId.SC_MistExitPlayerInfo)]
        void OnReceiveMistExitPlayerInfo(SC_MistExitPlayerInfo msg)
        {
            foreach (var playerId in msg.PlayerId)
                m_playerInfoCache.Remove(long.Parse(playerId));

            OnPlayerListInRoomChanged?.Invoke();
        }

        public void TosLeaveMistForest()
        {
            MessageSendHelper.SendById(MessageId.CS_LeaveMistForest);
        }
        [MessageHandler(MessageId.SC_LeaveMistForest)]
        private async void TocLeaveMistForest(SC_LeaveMistForest response)
        {
            List<List<int>> temp = new List<List<int>>();
            var lootPack = GetCurrentMistLootPack();
            if (lootPack != null)
            {
                //显示迷雾森林战利品背包中的奖励
                foreach (var item in lootPack.GetAllItems())
                {
                    var conf = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.MistLootPackCarryConfig>()["id"][item.RewardId];
                    if (conf != null && conf.onlyuseinmist == false)
                    {
                        temp.Add(new List<int> { item.RewardType, item.RewardId, item.Amount });
                    }
                }
            }
            if (response.RetCode == MistRetCode.MrcSuccess || response.RetCode == MistRetCode.MrcNotInMistForest || response.RetCode == MistRetCode.MrcTargetNotFound)
            {
                await ExitMistBattle();

                if (temp.Count > 0)
                    CommGetView.Invoke(temp);
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode);
            }
        }

        [MessageHandler(MessageId.SC_UpdateEliteMonsterRewardTimes)]
        private void SC_UpdateEliteMonsterRewardTimes(SC_UpdateEliteMonsterRewardTimes toc)
        {
            EliteMonsterRewardTimes = toc.RewardTimes;
        }

        void InitBattle(MistBattleInitInfo initInfo)
        {
            if (MistEnv == null)
            {
                MistEnv = new MistBattleEnvironment();
                MistEnv.UnitSystem.OnUnitAdd += OnUnitAdd;
                MistEnv.UnitSystem.OnRemoveUnit += OnUnitRemove;
                MistEnv.OnExplodeRewards += OnExplodeRewards;
                MistEnv.OnBroadCastTip += MistEnv_OnBroadCastTip;
                MistEnv.CanShowNbNpcDynamicBtn += RuleLoader.CommonRule.CanShowNbNpcDynamicBtn;
                MistEnv.LocalPlayerStamina = RuleLoader.CommonRule.PlayerStamina;
            }

            if (initInfo != null)
            {
                Debug.Log($"[*]初始化迷雾森林:单位数量:{initInfo.MistUnitList.Count}");
                try
                {
                    MistEnv.SetInitData(
                        initInfo.LocalPlayerId,
                        initInfo.MistUnitList,
                        initInfo.ShowBossTime,
                        initInfo.BossKeyState,
                        initInfo.BossTimePaused,
                        initInfo.MistItemSlotInfo,
                        initInfo.TeamListInfo,
                        initInfo.MapId,
                        initInfo.MyTeamInfo,
                        initInfo.CellInfo,
                        initInfo.MapSize,
                        initInfo.TilemapPrefabName,
                        initInfo.SafeRegion,
                        initInfo.VirtualServer,
                        initInfo.BoxCountData
                        );

                    RuleLoader.RefreshRuleLoad(initInfo.MapId);
                }
                catch (Exception ex)
                {
                    Debug.LogError(ex);
                    throw ex;
                }
            }

            //单机时填充本机玩家信息
            var localPlayerInfo = LocalPlayerInfo;

            foreach (var cmd in cacheCmdList)
            {
                Debug.Log("[*]执行迷雾森林缓存指令");
                MistEnv.CmdExecuter.OnReceivedBattleCommand(cmd);
            }
            cacheCmdList.Clear();
        }

        private void DisposeMistEnvironment()
        {
            if (m_effecter != null)
            {
                m_effecter.Dispose();
                m_effecter = null;
            }
            if (MistEnv != null)
            {
                MistEnv.UnitSystem.OnUnitAdd -= OnUnitAdd;
                MistEnv.UnitSystem.OnRemoveUnit -= OnUnitRemove;
                MistEnv.OnExplodeRewards -= OnExplodeRewards;
                MistEnv.OnBroadCastTip -= MistEnv_OnBroadCastTip;
                MistEnv.CanShowNbNpcDynamicBtn -= RuleLoader.CommonRule.CanShowNbNpcDynamicBtn;
                MistEnv.Dispse();
            }
            MistEnv = null;
            Initer = null;
            GameDoc.ChatManager.ExitChannelChatServices(MistChatChannle);
            MistChatChannle = string.Empty;
            if (m_bundleLoaded)
            {
                GameDoc.UIManager.ResourcesComponent.UnloadBundle(ProjectStringConfig.BUNDLE_NAME_MIST_MAP);
                m_bundleLoaded = false;
            }
        }

        public async ETTask ExitMistBattle()
        {
            if (SceneManager.GetActiveScene().name != SceneSwitcher.MistForestScene)
            {
                ExitMistBattleNotSwitchScene();
            }
            else
            {
                RuleLoader.UnloadAllRule();
                if (MistEnv != null)
                    MistEnv.PauseUpdate = true;
                if (!_isExitingMistBattle)
                {
                    _isExitingMistBattle = true;
                    await SceneSwitcher.BeginSwitchPageback("MainScene", LoadingView.ViewStyle.Normal, LoadingView.ViewSubStyle.None,
                        async (setProgress) =>
                        {
                            setProgress(0.5f);
                            DisposeMistEnvironment();
                            await new WaitForEndOfFrame();
                            setProgress(1f);
                            await new WaitForEndOfFrame();
                        }
                    );
                    _isExitingMistBattle = false;
                }
            }
        }

        public void ExitMistBattleNotSwitchScene()
        {
            RuleLoader.UnloadAllRule();
            DisposeMistEnvironment();
        }

        private bool m_bundleLoaded;

        public async ETTask SwitchToMistBattleSence()
        {
            await Awaiters.Until(() => MistEnv != null);
            await SceneSwitcher.BeginSwitch<MistForestBattleUI>("MistForest", LoadingView.ViewStyle.MistForest, LoadingView.ViewSubStyle.None,
            async (setProgress) =>
            {
                GameDoc.UIManager.GetUIViewModel<MinecraftTipView>()?.Hide();

                var mapSize = MistEnv.MapSize;
                var rc = GameDoc.ResourcesManager;

                var initer = GameObject.FindObjectOfType<MistForestIniter>();
                UnitViewer.WatchCamera = initer.Camera;
                UnitViewer.VirtualCamera = initer.VirtualCamera;
                MistBattleEnvironment.MistCamera = initer.Camera;

                setProgress(0.1f);
                if (!m_bundleLoaded)
                {
                    await rc.LoadBundleAsync(ProjectStringConfig.BUNDLE_NAME_MIST_MAP);
                    m_bundleLoaded = true;
                }

                UnitViewer.BattlingFlagTemplate =
                    GameDoc.ResourcesManager.GetAsset(ProjectStringConfig.BUNDLE_NAME_MIST_MAP, "BattlingFlag") as GameObject;
                if (Defines.DEBUG_MISTBATTLE)
                {
                    UnitViewer.DebugMovePositionTemplate =
                        GameDoc.ResourcesManager.GetAsset(ProjectStringConfig.BUNDLE_NAME_MIST_MAP, "debugMovePath") as GameObject;
                }
                //创建Buff特效对象池
                m_effecter = new MistBattleEffector();
                m_effecter.Init(initer.transform);
                setProgress(0.3f);

                var mapPrefab = rc.GetAsset(ProjectStringConfig.BUNDLE_NAME_MIST_MAP, "MapTemplate") as GameObject;
                setProgress(0.4f);
                await new WaitForEndOfFrame();

                setProgress(0.5f);
                await new WaitForEndOfFrame();

                initer.SetMap(
                    mapPrefab,
                    MistEnv.MapSize,
                    MistEnv.TilemapPrefab,
                    MistEnv.SafeRegion
                    );
                setProgress(0.6f);
                await new WaitForEndOfFrame();

                var cells = MistEnv.GetAllCells();
                var step = 0.3f / cells.Count;
                for (int i = 0; i < cells.Count; i++)
                {
                    var cellObj = cells[i];
                    if (!string.IsNullOrEmpty(cellObj.PrefabName))
                    {
                        initer.AddCellViewer(cellObj, rc.GetAsset(ProjectStringConfig.BUNDLE_NAME_MIST_MAP, cellObj.PrefabName) as GameObject);
                    }

                }

                await Awaiters.NextFrame;
                MistEnv.UnitSystem.UnitViewDictRef = initer.UnitViewDic;
                Initer = initer;
                foreach (var unit in MistEnv.UnitSystem.GetAllUnit())
                {
                    OnUnitAdd(unit);
                }
                setProgress(1f);
                await new WaitForEndOfFrame();
            });
        }

        private void MistEnv_OnBroadCastTip(EnumMistTipsType tipType, IList<MistTipsParma> tipParams)
        {
            OnBroadCastTip?.Invoke(tipType, tipParams);
        }

        private void OnMistEnv_TeamInfoChanged(object myTeamInfo_obj)
        {
            if (myTeamInfo_obj is MistTeamInfo myTeamInfo)
            {
                //提前填充队友信息到缓存中
                FillPlayerInfoCache(myTeamInfo.TeamMember);

                OnTeamInfoChanged?.Invoke();
            }
        }

        private void FillPlayerInfoCache(IEnumerable<MistPlayerInfo> playerInfoList)
        {
            foreach (var playerInfo in playerInfoList)
            {
                if (long.TryParse(playerInfo.Id, out long playerId))
                {
                    GetPlayerInfo(playerId).Parse(playerInfo);
                }
            }
        }

        private void OnUnitRemove(MistUnit obj)
        {
            Initer?.RemoveUnitViewer(obj);
            OnUnitRemoved?.Invoke(obj);
        }

        private void OnUnitAdd(MistUnit newUnit)
        {
            if (Initer != null)
            {
                var pView = Initer.AddUnitViewer(newUnit, GetPrefabAsset(newUnit, GameDoc.ResourcesManager)) as PlayerViewer;
                if (pView != null)
                {
                    pView.PlayerInfo = GetPlayerInfo(newUnit as PlayerUnit);
                    if (pView.PlayerDataContext.PlayerId == MistEnv.LocalPlayerId)
                    {
                        MistEnv.LocalPlayerViewer = pView;
                    }
                }
                OnNewUnitAdd?.Invoke(newUnit);
            }
        }

        private void OnExplodeRewards(BattleCMD_ExplodeReward cmd)
        {
            Initer?.OnExplodeRewards(cmd);
        }


        public void RaiseDisplayReward(List<Proto.Reward> list)
        {
            OnRewardPeeked?.Invoke(list);
        }

        GameObject GetPrefabAsset(MistUnit unit, ResourcesComponent rc)
        {
            switch (unit.UnitType)
            {
                case MistUnitTypeEnum.MutPosObj:
                case MistUnitTypeEnum.MutChaoticGrid:
                    return null;
                case MistUnitTypeEnum.MutPlayer:
                    return rc.GetAsset(ProjectStringConfig.BUNDLE_NAME_MIST_MAP, "Player") as GameObject;
                case MistUnitTypeEnum.MutBuilding:
                    return rc.GetAsset(ProjectStringConfig.BUNDLE_NAME_MIST_MAP, "Building") as GameObject;
                case MistUnitTypeEnum.MutItem:
                    return rc.GetAsset(ProjectStringConfig.BUNDLE_NAME_MIST_MAP, "Item") as GameObject;
                case MistUnitTypeEnum.MutKey:
                    return rc.GetAsset(ProjectStringConfig.BUNDLE_NAME_MIST_MAP, "Key") as GameObject;
                case MistUnitTypeEnum.MutTreasureBox:
                    return rc.GetAsset(ProjectStringConfig.BUNDLE_NAME_MIST_MAP, "TreasureBox") as GameObject;
                case MistUnitTypeEnum.MutTreasureBag:
                    return rc.GetAsset(ProjectStringConfig.BUNDLE_NAME_MIST_MAP, "TreasureBag") as GameObject;
                case MistUnitTypeEnum.MutMagicGuard:
                    return rc.GetAsset(ProjectStringConfig.BUNDLE_NAME_MIST_MAP, "MagicGuard") as GameObject;
                case MistUnitTypeEnum.MutGuardMonster:
                    return rc.GetAsset(ProjectStringConfig.BUNDLE_NAME_MIST_MAP, "GuardMonster") as GameObject;
                case MistUnitTypeEnum.MutTrap:
                    return rc.GetAsset(ProjectStringConfig.BUNDLE_NAME_MIST_MAP, "Trap") as GameObject;
                case MistUnitTypeEnum.MutCage:
                    return rc.GetAsset(ProjectStringConfig.BUNDLE_NAME_MIST_MAP, "MagicCage") as GameObject;
                case MistUnitTypeEnum.MutTransGrid:
                    return rc.GetAsset(ProjectStringConfig.BUNDLE_NAME_MIST_MAP, "TransGrid") as GameObject;
                case MistUnitTypeEnum.MutBlockGrid:
                    return rc.GetAsset(ProjectStringConfig.BUNDLE_NAME_MIST_MAP, "BlockGrid") as GameObject;
                case MistUnitTypeEnum.MutTreatGrid:
                    return rc.GetAsset(ProjectStringConfig.BUNDLE_NAME_MIST_MAP, "TreatGrid") as GameObject;
                case MistUnitTypeEnum.MutBlinkGrid:
                    return rc.GetAsset(ProjectStringConfig.BUNDLE_NAME_MIST_MAP, "BlinkGrid") as GameObject;
                case MistUnitTypeEnum.MutLavaLord:
                    return rc.GetAsset(ProjectStringConfig.BUNDLE_NAME_MIST_MAP, "LavaLordViewer") as GameObject;
                case MistUnitTypeEnum.MutSelfChooseBox:
                case MistUnitTypeEnum.MutSealBox:
                case MistUnitTypeEnum.MutDecipheringBox:
                case MistUnitTypeEnum.MutMagicBox:
                case MistUnitTypeEnum.MutCrystalBox:
                case MistUnitTypeEnum.MutMagicCycleBox:
                    return rc.GetAsset(ProjectStringConfig.BUNDLE_NAME_MIST_MAP, "CommonBoxViewer") as GameObject;
                case MistUnitTypeEnum.MutCave:
                    return rc.GetAsset(ProjectStringConfig.BUNDLE_NAME_MIST_MAP, "CaveViewer") as GameObject;
                case MistUnitTypeEnum.MutDriftSand:
                    return rc.GetAsset(ProjectStringConfig.BUNDLE_NAME_MIST_MAP, "DriftSandViewer") as GameObject;
                case MistUnitTypeEnum.MutWindSand:
                    return rc.GetAsset(ProjectStringConfig.BUNDLE_NAME_MIST_MAP, "WindSandViewer") as GameObject;
                case MistUnitTypeEnum.MutSealColumn:
                    return rc.GetAsset(ProjectStringConfig.BUNDLE_NAME_MIST_MAP, "SealColumnViewer") as GameObject;
                case MistUnitTypeEnum.MutDecipheringColumn:
                    return rc.GetAsset(ProjectStringConfig.BUNDLE_NAME_MIST_MAP, "DecipheringColumnViewer") as GameObject;
                case MistUnitTypeEnum.MutMagicCycle:
                    return rc.GetAsset(ProjectStringConfig.BUNDLE_NAME_MIST_MAP, "MagicCircleViewer") as GameObject;
                case MistUnitTypeEnum.MutMazeDoor:
                    return rc.GetAsset(ProjectStringConfig.BUNDLE_NAME_MIST_MAP, "MazeDoorViewer") as GameObject;
                case MistUnitTypeEnum.MutFateDoor:
                    return rc.GetAsset(ProjectStringConfig.BUNDLE_NAME_MIST_MAP, "FateDoorViewer") as GameObject;
                default:
                    return rc.GetAsset(ProjectStringConfig.BUNDLE_NAME_MIST_MAP, "MistCommonViewer") as GameObject;
            }
        }

        public string GetMistSpineBundleName(string assetName)
        {
            return ProjectStringConfig.PRE_SUFFIX_MIST_SPINE + assetName;
        }

        public MistWorldMapConfig GetMistWorldMapConfig(int mapId)
        {
            return MistWorldMapConfig["mapid"][mapId];
        }
        public void OnUpdate()
        {
            if (MistEnv != null)
            {
                MistEnv.UpdateLogic();
                if (MistEnv.LocalPlayer != null)
                {
                    var playerInfo = GetPlayerInfo(MistEnv.LocalPlayer);
                }
            }
        }

        public override void Reset()
        {
            ExitMistBattleNotSwitchScene();
            Initer = null;
            m_playerInfoCache.Clear();
            m_treasureBoxOpenTimeRemaiDict.Clear();
            RuleLoader.Reset();
            BackToSafeRegion = default;
            MistChatChannle = string.Empty;
            //清除命令缓存
            cacheCmdList.Clear();
            _selectMapId = 0;
        }
    }
}
