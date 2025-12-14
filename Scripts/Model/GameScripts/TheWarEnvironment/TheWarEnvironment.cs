using ETModel;
using ETModel.Proto;
using Excel;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ETModel
{
    /// <summary>
    /// 远征逻辑层
    /// </summary>
    public class TheWarEnvironment
    {
        public static Action<string> EnterChatChannel;
        public static Action<string> ExitChatChannel;
        public static Func<DateTime> GetServerTime;
        public static Func<int> GetJobtileMaxLevel;
        public static Action UpdateRedNotice_Equip_CanLevelUp;
        public static Action UpdateRedNotice_Equip_CanMerge;
        public static Action UpdateRedNotice_PetLib_HasEmptySLot;
        public static Action UpdateRedNotice_JobTile_CanUpLevel;
        public static float REQUEST_CELL_PROPERTY_CD = 2f;

        /// <summary> 首次进入该地图副本 </summary>
        public bool IsFirstEnter { get; private set; }
        /// <summary> 地图名称 </summary>
        public string MapName { get; private set; }
        /// <summary> 房间ID </summary>
        public string RoomIdx { get; private set; }
        /// <summary> 区域数据,按阵营分组 </summary>
        public TheWarRegionSet RegionSet { get; private set; }
        /// <summary> 本机玩家信息 </summary>
        public TheWarPlayerInfo SelfInfo => PlayerInfoManager.SelfInfo;
        /// <summary> 本机玩家额外信息 </summary>
        public TheWarPlayerInfo.PlayerExtraInfo SelfExtraInfo => SelfInfo == null ? default : SelfInfo.ExtraInfo;
        /// <summary> 玩家数据管理器 </summary>
        public TheWarPlayerInfoManager PlayerInfoManager { get; private set; }
        /// <summary> 玩家道具库 </summary>
        public TheWarItemPool PlayerItemPool => SelfExtraInfo == null ? default : SelfExtraInfo.ItemPool;
        /// <summary> 玩家宠物库 </summary>
        public TheWarPetPool PlayerPetPool => SelfExtraInfo == null ? default : SelfExtraInfo.PetPool;
        /// <summary> 玩家职位管理 </summary>
        public TheWarJobTileManul PlayerJobTileManul => SelfExtraInfo == null ? default : SelfExtraInfo.JobTileManul;
        /// <summary> 玩家队伍管理 </summary>
        public TheWarTeamManager TeamManager => SelfExtraInfo == null ? default : SelfExtraInfo.TeamManager;
        /// <summary> 配置表 </summary>
        public ExcelLoader ExcelLoader { get; private set; }
        /// <summary> 远征常量配置表 </summary>
        public TheWarConstConfig ConstConfig { get; private set; }
        /// <summary> 远征地图配置表 </summary>
        public TheWarMapConfig MapConfig => ExcelLoader.GetExcelData<Excel.TheWarMapConfig>()["mapname"][MapName];
        /// <summary> 服务器时间 </summary>
        public DateTime ServerTime => GetServerTime();
        /// <summary> 最高职位等级 </summary>
        public int JobTileMaxLevel => GetJobtileMaxLevel();
        /// <summary> 本机玩家ID </summary>
        public long SelfPlayerID { get; private set; }
        /// <summary> 玩家最后操作的格子 </summary>
        public Vector2Int LastOpPos { get; set; }
        /// <summary> 存放所有逻辑格子对象 </summary>
        private Dictionary<Vector2Int, TheWarLogicCell> m_cellDict = new Dictionary<Vector2Int, TheWarLogicCell>();
        /// <summary> 按(配置组,品质)分组得格子配置表 </summary>
        private Dictionary<Vector2Int, TheWarGridStationConfig> m_gridStationConfigDict = new Dictionary<Vector2Int, TheWarGridStationConfig>();
        bool m_isInited;
        bool ReadyInit => m_isInited && TheWarMapController.Instance != null && TheWarMapController.Instance.LoadReady;
        /// <summary>
        /// 宠物数量
        /// </summary>
        public int StationSlotMaxCount => 10;


        public TheWarEnvironment()
        {
            _initMessageHandle();
            RegionSet = new TheWarRegionSet(this);
        }

        public void Init(string mapName, ExcelLoader excelLoader, Dictionary<Vector2Int, List<TheWarCell>> allCells, InitData initData, long selfPlayerID)
        {
            try
            {
                SelfPlayerID = selfPlayerID;
                ExcelLoader = excelLoader;
                ConstConfig = ExcelLoader.GetExcelData<Excel.TheWarConstConfig>().ToList()[0];
                MapName = mapName;
                if (PlayerInfoManager == null)
                    PlayerInfoManager = new TheWarPlayerInfoManager();

                PlayerInfoManager.Init(this, initData);

                LastOpPos = initData.LastOpPos;
                _initCellObject(allCells);
                _initRegion();
                SelfExtraInfo.UpdateIncoming();
                RoomIdx = initData.RoomIdx;
                IsFirstEnter = initData.FirstEntryRoom;
                EnterChatChannel(RoomIdx);
                _initStationConfig();
                m_isInited = true;
            }
            catch (Exception ex)
            {
                Debug.LogError(ex);
                throw ex;
            }
        }

        private void _initStationConfig()
        {
            m_gridStationConfigDict.Clear();

            foreach (TheWarGridStationConfig conf in ExcelLoader.GetExcelData<TheWarGridStationConfig>())
            {
                var key = new Vector2Int(conf.group, conf.quality);
                m_gridStationConfigDict[key] = conf;
            }
        }

        public TheWarGridStationConfig GetStationConfig(int groupId, int quality)
        {
            m_gridStationConfigDict.TryGetValue(new Vector2Int(groupId, quality), out TheWarGridStationConfig value);
            return value;
        }

        private void _initMessageHandle()
        {
            MessageDispatcher.AddListener(MessageId.SC_QueryWarGridList, OnReceivedCellPropertyMsg);
            MessageDispatcher.AddListener(MessageId.SC_UpdateWarGridProp, OnReceivedUpdateWarGridProp);
            MessageDispatcher.AddListener(MessageId.SC_UpdateNewItem, OnReceivedNewItemMsg);
            MessageDispatcher.AddListener(MessageId.SC_JobTileTaskData, OnReceivedJobTileTaskMsg);
            MessageDispatcher.AddListener(MessageId.SC_UpdateWarCurrency, OnReceivedWarCurrency);
            MessageDispatcher.AddListener(MessageId.SC_UpdateWarPetData, OnReceivedPetData);
            MessageDispatcher.AddListener(MessageId.SC_UpdateCampInfo, OnReceivedCampInfo);
            MessageDispatcher.AddListener(MessageId.SC_UpdatePlayerStamia, OnReceivedUpdatePlayerStamia);
            MessageDispatcher.AddListener(MessageId.SC_UpdatePetProp, OnReceivedUpdatePetProp);
        }

        async void OnReceivedUpdatePetProp(object obj)
        {
            if (!ReadyInit) await Awaiters.Until(() => ReadyInit);

            if (obj is SC_UpdatePetProp msg)
            {
                SelfExtraInfo.PetPool.UpdateProp(msg.PetProp);
            }
        }

        async void OnReceivedUpdatePlayerStamia(object obj)
        {
            if (!ReadyInit) await Awaiters.Until(() => ReadyInit);

            if (obj is SC_UpdatePlayerStamia msg)
            {
                if (SelfExtraInfo != null)
                    SelfExtraInfo.Stamia = msg.NewValue;
            }
        }

        async void OnReceivedCampInfo(object obj)
        {
            if (!ReadyInit) await Awaiters.Until(() => ReadyInit);

            if (obj is SC_UpdateCampInfo msg)
            {
                PlayerInfoManager.UpdateCampInfo(msg);
            }
        }

        async void OnReceivedPetData(object obj)
        {
            if (!ReadyInit) await Awaiters.Until(() => ReadyInit);

            if (obj is SC_UpdateWarPetData msg)
            {
                PlayerPetPool.UpdatePetData(msg.PetList);
            }
        }

        async void OnReceivedWarCurrency(object obj)
        {
            if (!ReadyInit) await Awaiters.Until(() => ReadyInit);

            if (obj is SC_UpdateWarCurrency msg)
            {
                SelfExtraInfo.WarDP_Amount = msg.DoorOpenResource;
                SelfExtraInfo.WarGold_Amount = msg.WarGold;
            }
        }

        async void OnReceivedJobTileTaskMsg(object obj)
        {
            if (!ReadyInit) await Awaiters.Until(() => ReadyInit);

            if (obj is SC_JobTileTaskData msg)
            {
                foreach (var taskData in msg.JobTileTask.TargetGroup)
                {
                    PlayerJobTileManul.SetMissionStep(taskData.CfgId, taskData.Progress, taskData.Finished);
                }
            }
        }

        async void OnReceivedNewItemMsg(object obj)
        {
            if (!ReadyInit) await Awaiters.Until(() => ReadyInit);

            if (obj is SC_UpdateNewItem msg)
            {
                foreach (var newItemData in msg.ItemData)
                {
                    PlayerItemPool.AddNewItem(new TheWarItem(newItemData, PlayerItemPool));
                }
            }

            PlayerItemPool.UpdateRedNoticeState_CanMerge();
        }

        async void OnReceivedUpdateWarGridProp(object obj)
        {
            if (!ReadyInit) await Awaiters.Until(() => ReadyInit);

            if (obj is SC_UpdateWarGridProp msg)
            {
                foreach (var cellInfo in msg.WarGridsInfo)
                {
                    var pos = new Vector2Int(cellInfo.Pos.X, cellInfo.Pos.Y);
                    var cell = GetLogicCell(pos);

                    if (cell != null && cell.LastUpdateTimeStamp <= msg.UpdateTime)
                    {
                        for (int i = 0; i < cellInfo.Props.Keys.Count; i++)
                        {
                            var pType = cellInfo.Props.Keys[i];
                            var pValue = cellInfo.Props.Values[i];
                            cell.ChangeProperty(new WarTileProperty { PropertyType = pType, RawValue = pValue });
                        }
                        cell.LastUpdateTimeStamp = msg.UpdateTime;
                    }
                }
            }
        }

        async void OnReceivedCellPropertyMsg(object obj_msg)
        {
            if (!ReadyInit) await Awaiters.Until(() => ReadyInit);

            if (obj_msg is SC_QueryWarGridList msg)
            {
                List<WarTileProperty> temp = new List<WarTileProperty>();

                foreach (var cellInfo in msg.WarGridsInfo)
                {
                    temp.Clear();
                    var pos = new Vector2Int(cellInfo.Pos.X, cellInfo.Pos.Y);
                    var cell = GetLogicCell(pos);
                    if (cell != null && cell.LastUpdateTimeStamp <= msg.RetTime)
                    {
                        for (int i = 0; i < cellInfo.Props.Keys.Count; i++)
                        {
                            var pType = cellInfo.Props.Keys[i];
                            var pValue = cellInfo.Props.Values[i];
                            temp.Add(new WarTileProperty { PropertyType = pType, RawValue = pValue });
                        }
                        cell.OverrideProperty(temp);
                        cell.LastUpdateTimeStamp = msg.RetTime;
                    }
                }
            }
        }

        float m_lastUpdateTime;
        public void UpdateLogic()
        {
            if (!ReadyInit) return;

            if (RegionSet.IsDirty)
                RegionSet.RaiseRegionCellChanged();

            if (Time.time - m_lastUpdateTime > REQUEST_CELL_PROPERTY_CD && m_needUpdateCellObjs.Count > 0)
            {
                RequestCellObjProperty(m_needUpdateCellObjs);
                m_lastUpdateTime = Time.time;
            }
        }

        private void RequestCellObjProperty(Stack<TheWarLogicCell> cells)
        {
            if (TheWarMapController.Instance == null) return;
            var handleCount = TheWarMapController.Instance.GetShowPosCount();
            CS_QueryWarGridList msg = new CS_QueryWarGridList();
            for (int i = 0; i < handleCount; i++)
            {
                if (cells.Count == 0) break;

                var cell = cells.Pop();
                msg.QueryWarGrids.Add(new Position { X = cell.Position.x, Y = cell.Position.y });
            }
            MessageSendHelper.Send(msg);
        }

        public void UpdateNewPlayerJoin(IList<TheWarPlayerInfo> newPlayers)
        {
            if (!ReadyInit) return;

            PlayerInfoManager.AddNewPlayerInfo(newPlayers);
        }

        /// <summary> 获取当前地图中存在的WarTile实例(动态加载的范围内) </summary>
        public WarTile GetTileObjectInstanceByPos(Vector2Int position, int tileIndex)
        {
            if (TheWarMapController.Instance != null)
            {
                var tile = TheWarMapController.Instance.GetTilemapByIndex(tileIndex);
                if (tile != null)
                {
                    return tile.GetTile((Vector3Int)position) as WarTile;
                }
            }

            return null;
        }

        /// <summary> 获取格子逻辑对象(逻辑层) </summary>
        public TheWarLogicCell GetLogicCell(Vector2Int pos)
        {
            if (m_cellDict.TryGetValue(pos, out TheWarLogicCell targetCell))
            {
                if (targetCell is LogicCell_SlaveCell slave)
                {
                    targetCell = slave.MasterCell;
                    if (targetCell == null)
                    {
                        Debug.LogError($"<color=#00ff00>{slave.TileAssetName}</color>的<color=#232311>[MasterCell]</color>属性指向的格子为空");
                        return default;
                    }
                }
                if (targetCell.NeedUpdateProperty)
                {
                    targetCell.UpdateProperty();
                }

            }
            return targetCell;
        }

        public bool CheckIsSlaveCell(Vector2Int pos)
        {
            if (m_cellDict.TryGetValue(pos, out TheWarLogicCell targetCell))
            {
                if (targetCell is LogicCell_SlaveCell slave) return true;
            }

            return false;
        }

        public void Dispose()
        {
            m_cellDict.Clear();
            RegionSet.Dispose();
            m_needUpdateCellObjs.Clear();

            ExitChatChannel(RoomIdx);
            MessageDispatcher.RemoveListener(MessageId.SC_QueryWarGridList, OnReceivedCellPropertyMsg);
            MessageDispatcher.RemoveListener(MessageId.SC_UpdateWarGridProp, OnReceivedUpdateWarGridProp);
            MessageDispatcher.RemoveListener(MessageId.SC_UpdateNewItem, OnReceivedNewItemMsg);
            MessageDispatcher.RemoveListener(MessageId.SC_JobTileTaskData, OnReceivedJobTileTaskMsg);
            MessageDispatcher.RemoveListener(MessageId.SC_UpdateWarCurrency, OnReceivedWarCurrency);
            MessageDispatcher.RemoveListener(MessageId.SC_UpdateWarPetData, OnReceivedPetData);
            MessageDispatcher.RemoveListener(MessageId.SC_UpdateCampInfo, OnReceivedCampInfo);
            MessageDispatcher.RemoveListener(MessageId.SC_UpdatePlayerStamia, OnReceivedUpdatePlayerStamia);
            MessageDispatcher.RemoveListener(MessageId.SC_UpdatePetProp, OnReceivedUpdatePetProp);
        }

        private void _initCellObject(Dictionary<Vector2Int, List<TheWarCell>> allCells)
        {
            if (m_cellDict.Count > 0)
            {
                foreach (var item in allCells)
                {
                    if (m_cellDict.ContainsKey(item.Key))
                    {
                        var cell = m_cellDict[item.Key];
                        cell.TilePropertyDict.Clear();
                        cell.NeedUpdateProperty = true;
                    }
                }
            }
            else
            {
                List<LogicCell_SlaveCell> slaveCells = new List<LogicCell_SlaveCell>();
                List<LogicCell_CrystalTower> crystalTowers = new List<LogicCell_CrystalTower>();
                List<LogicCell_BossFootHold> bossFootHold = new List<LogicCell_BossFootHold>();

                foreach (var item in allCells)
                {
                    if (item.Value == null || item.Value.Count == 0) continue;

                    var cellInfo = item.Value[item.Value.Count - 1];//由于逻辑对象在最上层及最后一个，所以这里只取了最后一个
                    var newCellObj = TheWarLogicCell.CreateCell(cellInfo, this);
                    if (newCellObj == null) continue;
                    if (newCellObj is LogicCell_SlaveCell slaveCell) slaveCells.Add(slaveCell);
                    if (newCellObj is LogicCell_CrystalTower crystal)
                    {
                        crystalTowers.Add(crystal);
                        SelfExtraInfo.DefaultMarkPos.Add(newCellObj.Position);
                    }
                    if (newCellObj is LogicCell_BossFootHold bossFh)
                    {
                        bossFootHold.Add(bossFh);
                        SelfExtraInfo.DefaultMarkPos.Add(newCellObj.Position);
                    }
                    m_cellDict[item.Key] = newCellObj;
                    PlayerInfoManager.AddOccCellToPlayerInfo(newCellObj);
                }

                //建立slave-master cell关系
                foreach (var slaveCell in slaveCells)
                {
                    slaveCell.ConnectMaster();
                }
                //建立水晶塔和传送门关系
                foreach (var cryTower in crystalTowers)
                {
                    if (cryTower.HostPortal == null) continue;
                    cryTower.HostPortal.LinkedCrystalTower.Add(cryTower);
                }
                //建立BOSS格子和Block格子的关系
                foreach (var bossCell in bossFootHold)
                {
                    if (bossCell.GetProperty(TheWarCellPropertyEnum.TwcpBossUnlockTargetPosFlag).ToBool())
                    {
                        var targetPos = bossCell.GetProperty(TheWarCellPropertyEnum.TwcpBossUnlockTargetPos).ToVector2Int();
                        if (m_cellDict[targetPos] is LogicCell_FootHold targetCell)
                        {
                            targetCell.SourceBossCell = bossCell;
                        }
                    }
                }
            }


        }

        private void _initRegion()
        {
            RegionSet.Clear();

            foreach (var cell in m_cellDict.Values)
            {
                if (cell is LogicCell_FootHold footHoldCell)
                {
                    if (footHoldCell.OccupierPlayerId != 0)
                    {
                        int hostGroupId = PlayerInfoManager.GetPlayerGroup(footHoldCell.OccupierPlayerId);
                        RegionSet.AddCellToRegion(hostGroupId, cell);
                    }
                }
            }
        }

        private Stack<TheWarLogicCell> m_needUpdateCellObjs = new Stack<TheWarLogicCell>();
        /// <summary> 从服务器拉取格子属性 </summary>
        /// <param name="theWarLogicCell"></param>
        /// <returns></returns>
        public void UpdateCellProperty(TheWarLogicCell theWarLogicCell)
        {
            m_needUpdateCellObjs.Push(theWarLogicCell);
        }

        public struct InitData
        {
            public string RoomIdx;
            public List<Vector2Int> CollectionPos;
            public List<TheWarPlayerInfo> RoomMembers;
            public List<TheWarGridData> OwnedGrids;
            public TheWarPlayerDetailInfo ExtraInfo;
            public Vector2Int LastOpPos;
            public IList<TheWarCampInfo> CampInfoList;
            public int BuyBackTime;
            public int BuyStamiaTime;
            public bool FirstEntryRoom;
        }
    }
}
