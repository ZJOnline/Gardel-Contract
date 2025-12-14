using ETModel.Proto;
using System;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

namespace ETModel
{
    /// <summary>
    /// 逻辑格子基类
    /// </summary>
    public abstract class TheWarLogicCell
    {
        private static readonly Vector2Int[] NearCellOffset2 = new Vector2Int[6]
        {
            new Vector2Int(-1,1),//upleft
            new Vector2Int(0,1),//upright
            new Vector2Int(1,0),//right
            new Vector2Int(0,-1),//downright
            new Vector2Int(-1,-1),//downleft
            new Vector2Int(-1,0),//left
        };
        private static readonly Vector2Int[] NearCellOffset1 = new Vector2Int[6]
        {
            new Vector2Int(0,1),//upleft
            new Vector2Int(1,1),//upright
            new Vector2Int(1,0),//right
            new Vector2Int(1,-1),//downright
            new Vector2Int(0,-1),//downleft
            new Vector2Int(-1,0),//left
        };

        private int m_tileIndex;
        public TheWarEnvironment m_env { get; private set; }
        private WarTile m_sourceTileObj;

        public int CellLevel => GetProperty(TheWarCellPropertyEnum.TwcpLevel).ToInt();
        public bool IsBlock => GetProperty(TheWarCellPropertyEnum.TwcpIsBlock).ToBool();
        /// <summary> 连接的传送门处于可操作状态时,此格子同时处于可操作状态 </summary>
        public LogicCell_Portal SourcePortal => m_env.GetLogicCell(GetProperty(TheWarCellPropertyEnum.TwcpPortalSourcePos).ToVector2Int()) as LogicCell_Portal;
        /// <summary> 格子本地化名称 </summary>
        public int TileNameLocal => m_sourceTileObj.TileName;
        /// <summary> 格子本地化描述 </summary>
        public int TileDesLocal => m_sourceTileObj.TileDes;
        /// <summary> 子格子坐标 </summary>
        public HashSet<Vector2Int> SlaveCells { get; private set; } = new HashSet<Vector2Int>();
        /// <summary> 获取对应的WarTile对象,如果没有出现在屏幕区域内,返回null </summary>
        public WarTile TileRunetimeObj => m_env.GetTileObjectInstanceByPos(Position, m_tileIndex);
        /// <summary> 指示该对象的逻辑坐标 </summary>
        public Vector2Int Position { get; private set; }
        /// <summary> 指示该对象的格子类型 </summary>
        public TheWarCellTypeEnum CellType { get; private set; }
        /// <summary> 获取该类是否显示在屏幕范围内 </summary>
        public bool IsShownInScreen => TileRunetimeObj != null;
        /// <summary> Tile资源名称 </summary>
        public string TileAssetName { get; private set; }
        /// <summary> 存储相对于初始属性的变化值 </summary>
        public WarTile.PropertyDict TilePropertyDict { get; private set; }
        /// <summary> 表示是否需要更新属性数据 </summary>
        public bool NeedUpdateProperty { get; set; }

        private long m_lastUpdateTimeStamp;
        /// <summary> 上次数据更新的时间戳 </summary>
        public long LastUpdateTimeStamp
        {
            get => m_lastUpdateTimeStamp;
            set
            {
                m_lastUpdateTimeStamp = value;
                EventManager.Dispatch(EventId.OnCellPropertyChanged, Position);
            }
        }
        private HashSet<TheWarLogicCell> m_borderCells;
        /// <summary> 获取周围接壤的格子对象(由于格子对象占据格子>=1,这里返回的对象并非有固定数量) </summary>
        public HashSet<TheWarLogicCell> BorderCells
        {
            get
            {
                if (m_borderCells == null)
                    UpdateBorderCells();

                return m_borderCells;
            }
        }

        public void RegistSlaveCell(LogicCell_SlaveCell cell)
        {
            if (cell == this) return;

            if (this is LogicCell_SlaveCell) return;

            var masterCell = cell.MasterCell;
            if (masterCell == this)
            {
                SlaveCells.Add(cell.Position);
            }
        }

        /// <summary> 判断该位置是否和玩家接触 </summary>
        /// <returns></returns>
        public bool CheckBeTouchWithSelfPlayer()
        {
            if (SourcePortal != null && SourcePortal.Enable && SourcePortal.CheckBeTouchWithSelfPlayer())
            {
                return true;
            }

            foreach (var borderCell in BorderCells)
            {
                if (borderCell == null) continue;
                var region = m_env.RegionSet.GetRegion(borderCell.Position);
                if (region != null && region.CheckSelfPlayerCellInside())
                {
                    return true;
                }
            }

            return false;
        }

        void UpdateBorderCells()
        {
            if (m_borderCells == null) m_borderCells = new HashSet<TheWarLogicCell>();
            else m_borderCells.Clear();

            foreach (var slavePos in SlaveCells)
            {
                foreach (var nearPos in GetNearCells(slavePos))
                {
                    var target = m_env.GetLogicCell(nearPos);
                    if (target == this) continue;

                    m_borderCells.Add(target);
                }
            }
            foreach (var nearPos in GetNearCells(Position))
            {
                var target = m_env.GetLogicCell(nearPos);
                if (target == this) continue;

                m_borderCells.Add(target);
            }
        }

        public TheWarLogicCell(TheWarCell cellInfo, TheWarEnvironment env, WarTile tileAsset)
        {
            m_env = env;
            CellType = tileAsset.TileType;
            Position = new Vector2Int(cellInfo.Pos.X, cellInfo.Pos.Y);
            m_tileIndex = cellInfo.TileMapIndex;
            TilePropertyDict = new WarTile.PropertyDict();
            m_sourceTileObj = tileAsset;
            TileAssetName = cellInfo.Name;
            NeedUpdateProperty = true;
        }

        /// <summary> 如果格子数据需要更新,将更新任务添加到环境类中,等待统一更新 </summary>
        public void UpdateProperty()
        {
            if (NeedUpdateProperty)
            {
                NeedUpdateProperty = false;
                m_env.UpdateCellProperty(this);
            }
            else
            {
                RefreshTile();
            }
        }

        /// <summary> 以当前格子属性刷新瓦片材质 </summary>
        public void RefreshTile()
        {
            if (TileRunetimeObj != null)
            {
                TileRunetimeObj.ModifyPropertyByDict(TilePropertyDict);
                TileRunetimeObj.TriggerManager.UpdateToFinalState();
            }
        }

        /// <summary>
        /// 获取可操作类型
        /// </summary>
        /// <returns></returns>
        public OperationEnum GetOptionsFlag()
        {
            OperationEnum options = OperationEnum.Null;

            if (!m_env.PlayerInfoManager.SelfInfo.ExtraInfo.HasMarked(Position))
                options |= OperationEnum.Mark;
            else
                options |= OperationEnum.UnMark;

            options |= OperationEnum.Inspect;

            GetSubOptions(ref options);

            return options;
        }

        public long GetProperty(TheWarCellPropertyEnum propType)
        {
            if (TilePropertyDict.TryGetValue(propType, out WarTileProperty value))
            {
                return value.RawValue;
            }
            else
            {
                return m_sourceTileObj.GetValue(propType);
            }
        }

        protected abstract void GetSubOptions(ref OperationEnum opFlag);

        /// <summary> 改变格子属性 </summary>
        /// <param name="syncTileProperty">这个参数会影响Tile资源的触发器是否触发对应的效果</param>
        public void ChangeProperty(WarTileProperty newProperty, bool syncTileProperty = true)
        {
            var oldValue = GetProperty(newProperty.PropertyType);
            var newValue = newProperty.RawValue;

            TilePropertyDict[newProperty.PropertyType] = newProperty;

            if (syncTileProperty && TileRunetimeObj != null)
            {
                TileRunetimeObj.SetValue(newProperty.PropertyType, newProperty.RawValue);
            }

            OnPropertyChanged(oldValue, newValue, newProperty.PropertyType);
        }

        /// <summary> 覆盖格子的所有属性,并且刷新对应Tile的效果,没有传入的属性值,使用默认配置属性 </summary>
        /// <param name="properties"></param>
        public void OverrideProperty(List<WarTileProperty> properties)
        {
            foreach (var key in TilePropertyDict.Keys.ToList())
            {
                var oldValue = TilePropertyDict[key].RawValue;
                m_sourceTileObj.thePropertyDict.TryGetValue(key, out WarTileProperty sourceValue);
                var newValue = sourceValue.RawValue;

                OnPropertyChanged(oldValue, newValue, key);
            }
            TilePropertyDict.Clear();

            if (properties != null && properties.Count > 0)
            {
                foreach (var newProperty in properties)
                {
                    ChangeProperty(newProperty, false);
                }
            }

            RefreshTile();
        }

        protected virtual void OnPropertyChanged(long oldValue, long newValue, TheWarCellPropertyEnum propType) { }

        /// <summary> 根据配置生成对应的格子对象 </summary>
        /// <param name="cellInfo"></param>
        /// <param name="env"></param>
        /// <returns></returns>
        public static TheWarLogicCell CreateCell(TheWarCell cellInfo, TheWarEnvironment env)
        {
            Debug.Assert(TheWarMapController.Instance != null);

            var TileAsset = TheWarMapController.Instance.GetSourceTileAsset(cellInfo.Name);
            Debug.Assert(TileAsset != null);

            if (TileAsset.StaticTile) return default;

            switch (TileAsset.TileType)
            {
                case TheWarCellTypeEnum.TwctFootHold: return new LogicCell_FootHold(cellInfo, env, TileAsset);
                case TheWarCellTypeEnum.TwctCrystalTower: return new LogicCell_CrystalTower(cellInfo, env, TileAsset);
                case TheWarCellTypeEnum.TwctPortal: return new LogicCell_Portal(cellInfo, env, TileAsset);
                case TheWarCellTypeEnum.TwctBossFootHold: return new LogicCell_BossFootHold(cellInfo, env, TileAsset);
                case TheWarCellTypeEnum.TwctNull: return new LogicCell_SlaveCell(cellInfo, env, TileAsset);
                default: return default;
            }
        }

        /// <summary> 获取一个坐标周围六个格子坐标 </summary>
        /// <param name="centerCell"></param>
        /// <returns></returns>
        public static HashSet<Vector2Int> GetNearCells(Vector2Int centerCell)
        {
            var res = new HashSet<Vector2Int>();
            var nearPosList = centerCell.y % 2 == 0 ? NearCellOffset2 : NearCellOffset1;
            foreach (var nearPosOffset in nearPosList)
            {
                var nearPos = centerCell + nearPosOffset;
                res.Add(nearPos);
            }

            return res;
        }

        /// <summary> 获取一个坐标周围六个格子坐标(以左上角坐标开始，顺时针) </summary>
        public static List<Vector2Int> GetNearCellsWithOrder(Vector2Int centerCell)
        {
            var res = new List<Vector2Int>();
            var nearPosList = centerCell.y % 2 == 0 ? NearCellOffset2 : NearCellOffset1;
            foreach (var nearPosOffset in nearPosList)
            {
                var nearPos = centerCell + nearPosOffset;
                res.Add(nearPos);
            }

            return res;
        }

        [Flags]
        public enum OperationEnum
        {
            /// <summary> 无 </summary>
            Null = 0,
            /// <summary> 标记 </summary>
            Mark = 1,
            /// <summary> 查看 </summary>
            Inspect = 2,
            /// <summary> 传送 </summary>
            Transfer = 4,
            /// <summary> 清除占领 </summary>
            GiveOcc = 8,
            /// <summary> 攻打 </summary>
            Attack = 16,
            /// <summary> 贡献 </summary>
            Devote = 32,
            /// <summary> 取消收藏 </summary>
            UnMark = 64,
            /// <summary> 驻防 </summary>
            Station = 128,
        }
    }
}
