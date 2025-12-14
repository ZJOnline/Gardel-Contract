using ETModel;
using ETModel.Proto;
using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using GPCommon;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI;
using static GameClass.MistAStarPathFinding;
using static MistWolfSystem;

namespace GameClass
{
    public class MistBattleEnvironment
    {
        #region Const
        public const float SNAPSHOT_SEND_INTERVAL = 0.3f;
        public const float LOGIC_UPDATE_TIME_REMAIN = 6f;

        /// <summary> 迷雾森林障碍物层 </summary>
        public static readonly int OBSTRUCT_LAYER = LayerMask.NameToLayer("MistObstruct");
        /// <summary> 迷雾森林安全区域层 </summary>
        public static readonly int SAFEREGION_LAYER = LayerMask.NameToLayer("MistSafeRegion");
        /// <summary> 迷雾森林安全区域囚笼 </summary>
        public static readonly int SAFEREGION_CAGE_LAYER = LayerMask.NameToLayer("MistSafeRegionCage");
        /// <summary> 迷雾森林资源袋层 </summary>
        public static readonly int LAYER_MIST_BAG = LayerMask.NameToLayer("MistBag");
        /// <summary> 迷雾森林Actor层 </summary>
        public static readonly int LAYER_MIST_ACTOR = LayerMask.NameToLayer("MistActor");
        #endregion

        #region Event
        public static Func<object, string> GetLevelString;
        public static Func<int, Color> GetQualityColor;
        public static Func<int, string> GetQualityColorStr;
        /// <summary> TileMap </summary>
        public static Tilemap MistTilemap;
        public static ExcelLoader ExcelGetter;
        public static Func<DateTime> ServerTimeGetter;
        public static Func<long, BattlePlayerInfo> PlayerInfoGetter;
        public static Func<int, GameObject> BuffEffectGetter;
        public static Func<int, GameObject> BuffShowEffectGetter;
        public static Func<string, GameObject> MistEffectGetter;
        public static Func<int, string> LocalStringGetter;
        public static Action<GameObject> EffectReleaser;
        public static Func<long, string> GetPlayerName;
        public static Action<List<int>> ShowDisplayRewardUI;
        public static Func<string, GameObject> MistSpineGetter;
        public static Action<GameObject> MistSpineReleaser;
        public static Func<int, bool> CheckItemLimited;
        public static Func<string, Transform, GameObject> UIEffectGetter;
        public static Action<GameObject> UIEffectReleaser;
        /// <summary> 设置Sprite方法委托 </summary>
        public static Action<SpriteRenderer, string> SetSpriteRender { get; set; }
        public static Action<Image, string, bool> SetSprite;
        /// <summary> 当收到广播消息时触发 </summary>
        public event Action<EnumMistTipsType, IList<MistTipsParma>> OnBroadCastTip;
        /// <summary> 错误操作发生时触发 </summary>
        public event Action<EnumErrorOp, int[]> OnErrorOp;
        /// <summary> 当服务器发起命令切换层数时触发 </summary>
        public event Action<int> OnSwitchMap;
        public event Action OnRemainUpdateLogicStateChanged;
        /// <summary> 当爆的掉落被创建时触发 </summary>
        public event Action<BattleCMD_ExplodeReward> OnExplodeRewards;
        public Func<bool> CanShowNbNpcDynamicBtn;
        #endregion


        #region Field
        /// <summary> 迷雾森林摄像头 </summary>
        public static Camera MistCamera;
        /// <summary> UI摄像头 </summary>
        public static Camera UICamera;
        /// <summary> 迷雾森林视野范围参数 </summary>
        public static float MistLightRange;
        public readonly BattleCommandExecuter CmdExecuter;
        readonly EventInvoker m_eventInvoker;
        readonly GPCommon.Timer m_snapShotTimer;

        private Dictionary<Vector2Int, List<MistTileBase>> m_tilesDict = new Dictionary<Vector2Int, List<MistTileBase>>();

        //格子数据
        private Dictionary<Vector2Int, HashSet<CellObject>> m_celldict = new Dictionary<Vector2Int, HashSet<CellObject>>(new IntPositionCompare());
        private List<CellObject> m_allcells = new List<CellObject>();
        private Dictionary<int, MistBagConfig> m_bagConfigDict = new Dictionary<int, MistBagConfig>();
        private Dictionary<int, int> boxCountDataDict = new Dictionary<int, int>();

        //A*寻路
        private MistAStarPathFinding m_pathFinding;
        #endregion


        #region Property
        /// <summary> 事件触发器 </summary>
        public EventInvoker EventInvoker => m_eventInvoker;
        public MistUnitSystem UnitSystem { get; private set; }
        /// <summary> 组队 </summary>
        public MistTeamSystem TeamSystem { get; private set; }
        //<summary> 饿狼警告特效逻辑 </summary>
        public MistWolfSystem WolfSystem { get; private set; }
        /// <summary> 动态按钮 </summary>
        public MistDynamicBtnSystem DynamicBtnSystem { get; private set; }
        public float GameDurationTime { get; private set; }
        /// <summary> 是否连接虚拟服务器(单机) </summary>
        public bool ConnectVirtualServer => VirtualServer != null;
        /// <summary> 虚拟服务器 </summary>
        public MistBattleVirtualServer VirtualServer { get; private set; }
        public int MapId { get; private set; }
        public int MapLevel => ExcelGetter.GetExcelData<MistWorldMapConfig>()["mapid"][MapId].level;
        public EnumMistRuleKind MapRule => (EnumMistRuleKind)ExcelGetter.GetExcelData<MistWorldMapConfig>()["mapid"][MapId].maprule;
        /// <summary> 当前解锁层数 </summary>
        public int CurrentUnlockedLevel { get; private set; }
        public Vector2Int MapSize { get; private set; }
        public string TilemapPrefab { get; set; }
        public List<Vector2Int> SafeRegion { get; set; }
        public int LocalPlayerStamina { get; set; }
        public WolfWarnEffectState CurWolfWarnEffectState => WolfSystem.CurState;
        #endregion


        #region Singleton
        public static MistBattleEnvironment Instance { get; private set; }
        #endregion

        public MistBattleEnvironment()
        {
            Instance = this;

            foreach (MistBagConfig config in ExcelGetter.GetExcelData<MistBagConfig>())
                m_bagConfigDict.Add(config.bagid, config);

            CmdExecuter = new BattleCommandExecuter(this);
            m_eventInvoker = new EventInvoker(this);
            m_snapShotTimer = GPCommon.Timer.EndlessRepeat(SNAPSHOT_SEND_INTERVAL, OnSnapShotSend);

            UnitSystem = new MistUnitSystem(this);
            TeamSystem = new MistTeamSystem(this);
            WolfSystem = new MistWolfSystem(this);
            DynamicBtnSystem = new MistDynamicBtnSystem(this);
            m_pathFinding = new MistAStarPathFinding();

            MessageDispatcher.AddListener(MessageId.SC_UpdateBoxRemainCount, OnReceivedBoxRemainCountMsg);
        }

        public void Dispse()
        {
            MessageDispatcher.RemoveListener(MessageId.SC_UpdateBoxRemainCount, OnReceivedBoxRemainCountMsg);

            m_snapShotTimer.TryKill();
            OnExplodeRewards = null;
            OnBroadCastTip = null;
            Instance = null;
            m_celldict?.Clear();
            m_allcells?.Clear();
            LocalPlayerViewer = null;
            VirtualServer?.Dispose();
            m_pathFinding?.Dispose();
            m_pathFinding = null;

            UnitSystem.Dispose();
            UnitSystem = null;
            TeamSystem.Dispose();
            TeamSystem = null;
            WolfSystem.Dispose();
            WolfSystem = null;
            DynamicBtnSystem.Dispose();
            DynamicBtnSystem = null;
        }

        public void SetInitData(long localPlayerId,
            List<UnitMetadata> unitList,
            int showBossTime,
            int bossKeyState,
            bool bossTimePaused,
            int[] mistItemSlotInfo,
            List<MistBriefTeamInfo> teamListInfo,
            int mapId,
            MistTeamInfo myTeamInfo,
            List<CellObject> cells,
            Vector2Int mapSize,
            string tileMapPrefabName,
            List<Vector2Int> safeRegion,
            bool connectVirtualServer,
            Dictionary<int, int> boxCountData
            )
        {
            MapId = mapId;
            Debug.Log("填充层数");
            MapSize = mapSize;
            Debug.Log("填充地图尺寸");
            SafeRegion = safeRegion;
            Debug.Log("填充安全区域");
            TilemapPrefab = tileMapPrefabName;
            Debug.Log("填充迷雾森林地图名称");
            m_celldict.Clear();
            Debug.Log("重制m_celldict");
            m_allcells.Clear();
            Debug.Log("重制m_allcells");
            GameDurationTime = 0;
            Debug.Log("重制GameDurationTime");
            boxCountDataDict = boxCountData;
            Debug.Log("填充boxCountDataDict");

            //设置可移动单位的移动范围
            MistUnit.HalfMapSize = new Vector2(mapSize.x, mapSize.y) * 0.5f;
            MistUnit.LimitXMin = MistUnit.HalfGridSize;
            MistUnit.LimitXMax = mapSize.x - MistUnit.HalfGridSize;
            MistUnit.LimitYMin = MistUnit.HalfGridSize;
            MistUnit.LimitYMax = mapSize.y - MistUnit.HalfGridSize;

            if (connectVirtualServer)
            {
                VirtualServer = new MistBattleVirtualServer(this);
                VirtualServer.SetUnitMetadata(unitList);
            }
            else VirtualServer = null;
            List<Vector2Int> obstacleList = new List<Vector2Int>();
            foreach (var cell in cells)
            {
                if (cell == null) continue;
                if (cell is ExtendCell extendCell)
                {
                    foreach (var pos in extendCell.ExtendPositions)
                    {
                        if (!m_celldict.ContainsKey(pos))
                            m_celldict.Add(pos, new HashSet<CellObject>());
                        if (!m_celldict[pos].Contains(extendCell))
                            m_celldict[pos].Add(extendCell);
                    }
                }
                else
                {
                    if (!m_celldict.ContainsKey(cell.Position))
                        m_celldict.Add(cell.Position, new HashSet<CellObject>());
                    if (!m_celldict[cell.Position].Contains(cell))
                        m_celldict[cell.Position].Add(cell);
                }
                m_allcells.Add(cell);
                if (cell.IsBlock)
                    obstacleList.Add(cell.Position);
            }

            UnitSystem.Reactive();
            DynamicBtnSystem.Reactive();

            m_pathFinding.InitMapData(mapSize.x, mapSize.y);
            m_pathFinding.AddObstacles(obstacleList);

            Debug.Log("LocalPlayer = unitDict_PlayerId[localPlayerId];");
            LocalPlayerId = localPlayerId;
            Debug.Log("填充m_celldict");
            UnitSystem.FillUnitDict(unitList);
            Debug.Log("FillUnitDict");
            UpdateVisionTargets();
            Debug.Log("UpdateVisionTargets");

            BossKeyReleativeTime = showBossTime / 1000f;
            BossKeyState = bossKeyState;
            BossTimePaused = bossTimePaused;
            //初始化角色背包
            if (LocalPlayer != null)
            {
                for (int i = 0; i < mistItemSlotInfo.Length; i++)
                    LocalPlayer.ItemBag.ChangeItem(i, mistItemSlotInfo[i], false);
            }
            Debug.Log("初始化角色背包");
            TeamListInfo.Clear();
            Debug.Log("TeamListInfo");
            TeamSystem.UpdateTeamListInfo(teamListInfo);
            Debug.Log("UpdateTeamListInfo");
            TeamSystem.UpdateMyTeamInfo(myTeamInfo);
            Debug.Log("UpdateMyTeamInfo");

            LogicUpdateRemain = LOGIC_UPDATE_TIME_REMAIN;
            Debug.Log("LogicUpdateRemain");
        }

        private int needFixUpdateCount;
        public void UpdateLogic()
        {
            GameDurationTime += Time.deltaTime;

            if (!ConnectVirtualServer)
            {
                if (LogicUpdateRemain > 0)
                {
                    LogicUpdateRemain -= Time.deltaTime;
                }

                if (LogicUpdateRemain <= 0)
                {
                    needFixUpdateCount++;
                    return;
                }
            }

            if (needFixUpdateCount > 0)
            {
                for (int i = 0; i < needFixUpdateCount; i++) _updateLogic();
                needFixUpdateCount = 0;
            }

            _updateLogic();
        }

        private void _updateLogic()
        {
            if (PauseUpdate) return;

            if (BossKeyReleativeTime >= 0 && !BossTimePaused)
            {
                BossKeyReleativeTime -= Time.unscaledDeltaTime;
                BossKeyReleativeTime = Mathf.Clamp(BossKeyReleativeTime, 0, float.MaxValue);
            }

            UnitSystem.Update();
            WolfSystem.Update();

            if (ConnectVirtualServer)
            {
                VirtualServer.Update();
            }
        }


        /// <summary>
        /// 向环境中注册Tile对象
        /// </summary>
        /// <param name="blockTile"></param>
        public void RegistTile(Vector3Int pos, MistTileBase tileObj)
        {
            var logicPos = new Vector2Int(pos.x + MapSize.x / 2, pos.y + MapSize.y / 2);
            if (!m_tilesDict.ContainsKey(logicPos))
                m_tilesDict.Add(logicPos, new List<MistTileBase>());

            m_tilesDict[logicPos].Add(tileObj);
        }

        public int GetBoxNumberById(int boxId)
        {
            boxCountDataDict.TryGetValue(boxId, out int value);
            return value;
        }

        public T GetTileObjByPos<T>(Vector2Int position) where T : MistTileBase
        {
            m_tilesDict.TryGetValue(position, out List<MistTileBase> tiles);
            if (tiles == null) return null;

            foreach (var tile in tiles)
            {
                if (tile is T target)
                    return target;
            }

            return null;
        }

        private const string PlayerPrefs_MistMoveControlEnum = "MistMoveControlEnum";
        private static MistMoveControlEnum _moveControlType;
        public static MistMoveControlEnum MoveControlType
        {
            get
            {
                if (_moveControlType == MistMoveControlEnum.None)
                {
                    _moveControlType = (MistMoveControlEnum)PlayerPrefs.GetInt(PlayerPrefs_MistMoveControlEnum, (int)MistMoveControlEnum.MovePad);
                }
                return _moveControlType;
            }
            set
            {
                if (_moveControlType != value)
                {
                    _moveControlType = value;
                    EventManager.Dispatch(EventId.OnMistMoveControlTypeChanged);
                    PlayerPrefs.SetInt(PlayerPrefs_MistMoveControlEnum, (int)value);
                }
            }
        }

        /// <summary> 指示BOSS钥匙时间是否暂停 </summary>
        public bool BossTimePaused { get; set; }
        private float m_bosskeyReleativeTime;
        /// <summary> boss钥匙状态倒计时(秒，根据状态代表不同的意义) </summary>
        public float BossKeyReleativeTime
        {
            get { return m_bosskeyReleativeTime; }
            set
            {
                m_bosskeyReleativeTime = value;
            }
        }


        private int m_bosskeyState;
        /// <summary>
        /// boss钥匙状态（0：未出现 1：已出现，未拾取 2：被拾取）
        /// </summary>
        public int BossKeyState
        {
            get { return m_bosskeyState; }
            set
            {
                if (m_bosskeyState == value) return;
                m_bosskeyState = value;
                EventManager.Dispatch(EventId.OnBossKeyStateChanged);
            }
        }

        /// <summary> 所有带有视野的单位的UnitId </summary>
        public long[] VisionTarget { get; private set; }


        float m_logicUpdateRemain;
        public float LogicUpdateRemain
        {
            get { return m_logicUpdateRemain; }
            set
            {
                bool needDispatch = (m_logicUpdateRemain > 0 && value <= 0) || (m_logicUpdateRemain <= 0 && value > 0);
                m_logicUpdateRemain = value;

                if (needDispatch && OnRemainUpdateLogicStateChanged != null)
                    OnRemainUpdateLogicStateChanged.Invoke();
            }
        }

        /// <summary> 暂停逻辑更新周期 </summary>
        public bool PauseUpdate { get; set; }

        private void OnReceivedBoxRemainCountMsg(object obj)
        {
            if (obj is SC_UpdateBoxRemainCount msg)
            {
                boxCountDataDict.Clear();
                for (int i = 0; i < msg.BoxCountData.Quality.Count; i++)
                {
                    var boxId = msg.BoxCountData.Quality[i];
                    var count = msg.BoxCountData.Count[i];

                    boxCountDataDict[boxId] = count;
                }

                EventManager.Dispatch(EventId.OnBoxNumberChanged);
            }
        }

        public MistBagConfig GetBagConfig(int bagId)
        {
            m_bagConfigDict.TryGetValue(bagId, out MistBagConfig config);
            return config;
        }

        public void RaiseErrorOp(EnumErrorOp error, params int[] paramArray)
        {
            OnErrorOp?.Invoke(error, paramArray);
        }

        public void RaiseSwitchMap(int mapId)
        {
            LocalPlayer.IsWaitingComfirmSwitchMap = true;
            OnSwitchMap?.Invoke(mapId);
        }

        public GameObject GetEffect(int effectId)
        {
            var conf = ExcelGetter.GetExcelData<Excel.MistTriggerEffect>()["effectid"][effectId];
            if (conf != null)
            {
                return MistEffectGetter?.Invoke(conf.effectres);
            }

            return default;
        }

        public GameObject GetBuffEffect(Buff buff)
        {
            return BuffEffectGetter?.Invoke(buff.BuffId);
        }

        public GameObject GetBuffShowEffect(Buff buff)
        {
            return BuffShowEffectGetter?.Invoke(buff.BuffId);
        }

        public void ReleaseEffect(GameObject Effect)
        {
            EffectReleaser?.Invoke(Effect);
        }

        public long GetProperty(UnitMetadata metaData, MistUnitPropTypeEnum propType)
        {
            int index = metaData.Properties.Keys.IndexOf(propType);
            if (index >= 0)
            {
                return metaData.Properties.Values[index];
            }
            return 0;
        }

        public void UpdateVisionTargets()
        {
            if (!IsInTeam)
                VisionTarget = new long[1] { LocalPlayer.PlayerId };
            else
            {
                VisionTarget = new long[TeamMember.Count];
                for (int i = 0; i < TeamMember.Count; i++)
                {
                    VisionTarget[i] = TeamMember[i];
                }
            }
        }

        /// <summary> 发起广播 </summary>
        /// <param name="tipsType"></param>
        /// <param name="tipsParams"></param>
        public void BroacastTip(EnumMistTipsType tipsType, IList<MistTipsParma> tipsParams)
        {
            OnBroadCastTip?.Invoke(tipsType, tipsParams);
        }

        public List<CellObject> GetAllCells()
        {
            return m_allcells;
        }

        public HashSet<CellObject> GetCellByPos(Vector2Int pos)
        {
            m_celldict.TryGetValue(pos, out HashSet<CellObject> cellSet);
            return cellSet;
        }

        public void OnSnapShotSend()
        {
            if (LocalPlayer != null)
            {
                var snapShot = LocalPlayer.GetSnapShot();
                if (snapShot != null)
                {
                    m_eventInvoker.SendSnapShot(snapShot);
                }
            }
        }


        public void ExplodeRewards(BattleCMD_ExplodeReward cmd)
        {
            OnExplodeRewards?.Invoke(cmd);
        }


        #region 迷雾森林单位
        public long LocalPlayerId { get; private set; }
        /// <summary> 本机玩家对象 </summary>
        public PlayerUnit LocalPlayer => UnitSystem.LocalPlayer;
        public PlayerViewer LocalPlayerViewer;
        public ActivityBossUnit ActivityBossUnit => UnitSystem.ActivityBossUnit;
        public MistUnit EliteMonsterUnit => UnitSystem.EliteMonsterUnit;

        public MistUnit GetUnitById(long unitId)
        {
            return UnitSystem.GetUnitById(unitId);
        }

        public MistUnit GetUnitByCollider(Collider2D collider)
        {
            return UnitSystem.GetUnitByCollider(collider);
        }

        public UnitViewer GetViewerByUnit(MistUnit unit)
        {
            return UnitSystem.GetViewerByUnit(unit);
        }
        #endregion


        #region 队伍
        /// <summary> 队伍ID(如果不在队伍中,返回0) </summary>
        public int TeamId => TeamSystem.TeamId;
        public bool IsInTeam => TeamSystem.IsInTeam;
        /// <summary> 指示本机玩家是否是队长 </summary>
        public bool IsSelfLeader => TeamSystem.IsSelfLeader;
        /// <summary> 队伍成员 </summary>
        public List<long> TeamMember => TeamSystem.TeamMember;
        public Dictionary<int, MistBriefTeamInfo> TeamListInfo => TeamSystem.TeamListInfo;
        /// <summary> 收到的申请加入队伍请求 </summary>
        public Queue<SC_ApplyToMistTeamRet> ReceivedJoinTeamRequest => TeamSystem.ReceivedJoinTeamRequest;
        /// <summary> 收到的入队邀请 </summary>
        public Queue<SC_InviteJoinMistTeamRet> ReceivedJoinTeamInvition => TeamSystem.ReceivedJoinTeamInvition;
        #endregion


        #region 寻路
        public void AddObstacles(List<Vector2Int> list)
        {
            m_pathFinding.AddObstacles(list);
        }

        public void RemoveObstacles(List<Vector2Int> list)
        {
            m_pathFinding.RemoveObstacles(list);
        }

        public void AddObstacle(Vector2Int pos)
        {
            m_pathFinding.AddObstacle(pos);
        }

        public void RemoveObstacle(Vector2Int pos)
        {
            m_pathFinding.RemoveObstacle(pos);
        }

        public FindingResult FindPath(Vector2Int srcGridPos, Vector2 tarUnitPos, out List<Vector2Int> path)
        {
            Vector2Int endGridPos = MistUnit.UnityPos2GridPos(tarUnitPos);
            return FindPath(srcGridPos, endGridPos, out path);
        }

        public FindingResult FindPath(Vector2Int srcGridPos, Vector2Int tarGridPos, out List<Vector2Int> path)
        {
            return m_pathFinding.FindPath(srcGridPos, tarGridPos, out path);
        }

        public bool IsUnityPosWalkable(Vector2 unityPos)
        {
            var gridPos = MistUnit.UnityPos2GridPos(unityPos);
            return IsNodeWalkable(gridPos);
        }

        public bool IsNodeWalkable(Vector2Int gridPos)
        {
            return m_pathFinding.IsNodeWalkable(gridPos.x, gridPos.y);
        }

        public bool IsNeighbourNodeWalkable(Vector2Int centerPos, Vector2Int neighbourPos)
        {
            return m_pathFinding.IsNeighbourNodeWalkable(centerPos, neighbourPos);
        }


        public List<Vector2Int> GetNoObstacleNeighbours(Vector2Int gridPos)
        {
            List<Vector2Int> list = new List<Vector2Int>();
            for (var i = -1; i <= 1; i++)
            {
                for (var j = -1; j <= 1; j++)
                {
                    if (i == 0 || j == 0)
                        continue;
                    var neighbourNode = new Vector2Int(gridPos.x + i, gridPos.y + j);
                    if (IsNodeWalkable(neighbourNode))
                    {
                        list.Add(neighbourNode);
                    }
                }
            }
            return list;
        }
        #endregion


        #region static method
        private static int GetUnitImageCfgId(MistUnitTypeEnum unitType, int imageId)
        {
            return (int)unitType * 10000 + imageId;
        }

        public static MistUnitImageConfig GetUnitImageConfig(MistUnitTypeEnum unitType, int imageCfgId)
        {
            int cfgId = GetUnitImageCfgId(unitType, imageCfgId);
            return LogicConfigManager.Instance.GetExcelData<MistUnitImageConfig>()["key"][cfgId];
        }

        public static string GetUnitName(MistUnitTypeEnum unitType, int imageCfgId)
        {
            var imgCfg = GetUnitImageConfig(unitType, imageCfgId);
            if (imgCfg != null && imgCfg.name > 0)
                return LocalStringGetter(imgCfg.name);
            var unitTypeCfg = LogicConfigManager.Instance.GetExcelData<MistUnitTypeConfig>()["unittype"][(int)unitType];
            if(unitTypeCfg != null && unitTypeCfg.unitname > 0)
                return LocalStringGetter(unitTypeCfg.unitname);
            return string.Empty;
        }
        #endregion
    }
}
