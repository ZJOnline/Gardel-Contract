using System;
using System.Collections.Generic;
using UnityEngine;

namespace ETModel
{
    /// <summary> 若干格子逻辑坐标集合,表示一个占领区域 </summary>
    public class TheWarRegion
    {
        /// <summary> 区域所属阵营 </summary>
        public int RegionHostGroup { get; private set; }

        /// <summary> 区域包含的格子集合 </summary>
        private HashSet<Vector2Int> m_cells = new HashSet<Vector2Int>();

        /// <summary> 环境对象 </summary>
        private TheWarEnvironment m_env;

        public TheWarRegion(TheWarEnvironment env, HashSet<Vector2Int> rawCells = null)
        {
            m_env = env;
            if (rawCells != null) m_cells.UnionWith(rawCells);
        }

        /// <summary> 检查该区域是否包含玩家占领的格子 </summary>
        /// <returns></returns>
        public bool CheckSelfPlayerCellInside()
        {
            return m_cells.Overlaps(m_env.PlayerInfoManager.SelfInfo.OwnedCells);
        }

        /// <summary> 添加格子测试，当指定位置格子可以被添加到该区域，返回true </summary>
        /// <param name="position"></param>
        /// <returns></returns>
        public bool AddTest(TheWarLogicCell cell)
        {
            if (m_cells.Count == 0) return true;

            foreach (var nearCell in cell.BorderCells)
            {
                if (nearCell == null) continue;

                if (m_cells.Contains(nearCell.Position))
                    return true;
            }

            return false;
        }

        /// <summary> 合并给定格子的数据 </summary>
        /// <param name="other"></param>
        public bool MergeRegion(TheWarRegion other)
        {
            if (m_cells.Overlaps(other.m_cells))
            {
                m_cells.UnionWith(other.m_cells);
                return true;
            }

            return false;
        }

        public HashSet<Vector2Int> GetAllCells()
        {
            return m_cells;
        }

        /// <summary> 向区域中添加一个坐标点 </summary>
        /// <param name="position"></param>
        public void AddPosition(Vector2Int position, HashSet<Vector2Int> extraPos)
        {
            m_cells.Add(position);

            m_cells.UnionWith(extraPos);

            EventManager.Dispatch(EventId.OnAddRegionCell, position, extraPos);
        }

        /// <summary> 从区域中移除一个格子对象,如果移除坐标导致该区域被分割,返回分割后的N个区域对象 </summary>
        public void RemoveCell(TheWarLogicCell cell, out List<TheWarRegion> splitRegions)
        {
            splitRegions = null;
            if (m_cells.Contains(cell.Position))
            {
                m_cells.Remove(cell.Position);
                m_cells.ExceptWith(cell.SlaveCells);

                HashSet<Vector2Int> findoutTotal = new HashSet<Vector2Int>();
                List<HashSet<Vector2Int>> findOutCells = new List<HashSet<Vector2Int>>();

                HashSet<Vector2Int> nearPosInRegion = new HashSet<Vector2Int>();
                foreach (var nearCell in cell.BorderCells)
                {
                    if (nearCell == null) continue;
                    if (!m_cells.Contains(nearCell.Position)) continue;

                    nearPosInRegion.Add(nearCell.Position);
                    nearPosInRegion.UnionWith(nearCell.SlaveCells);
                }

                foreach (var near in nearPosInRegion)
                {
                    HashSet<Vector2Int> result = new HashSet<Vector2Int>();
                    FindCellInSameRegion(near, m_cells, ref findoutTotal, ref result);
                    if (result.Count > 0)
                    {
                        findOutCells.Add(result);
                    }
                }

                if (findOutCells.Count > 1)
                {
                    splitRegions = new List<TheWarRegion>();
                    foreach (var splitCells in findOutCells)
                    {
                        splitRegions.Add(new TheWarRegion(m_env, splitCells));
                    }
                }

                EventManager.Dispatch(EventId.OnRemoveRegionCell, cell.Position, cell.SlaveCells);
            }
        }

        public void FindCellInSameRegion(Vector2Int currentPos, HashSet<Vector2Int> regionCells, ref HashSet<Vector2Int> findoutCellsTotal, ref HashSet<Vector2Int> findOutOneTime)
        {
            if (findoutCellsTotal.Contains(currentPos)) return;

            if (findOutOneTime.Contains(currentPos)) return;

            findOutOneTime.Add(currentPos);
            findoutCellsTotal.Add(currentPos);

            foreach (var nearPos in TheWarLogicCell.GetNearCells(currentPos))
            {
                if (regionCells.Contains(nearPos))
                {
                    FindCellInSameRegion(nearPos, regionCells, ref findoutCellsTotal, ref findOutOneTime);
                }
            }
        }

        public bool HasPosition(Vector2Int pos)
        {
            return m_cells.Contains(pos);
        }
    }

    /// <summary> 区域合集 </summary>
    public class TheWarRegionSet
    {
        /// <summary> 区域数据,按阵营分组 </summary>
        private Dictionary<int, List<TheWarRegion>> m_regions = new Dictionary<int, List<TheWarRegion>>();
        /// <summary> 环境对象 </summary>
        private TheWarEnvironment m_env;

        public bool IsDirty { get; private set; }


        public TheWarRegionSet(TheWarEnvironment env)
        {
            m_env = env;
        }

        public IEnumerable<int> GetAllGroups()
        {
            return m_regions.Keys;
        }
        /// <summary>
        /// 增加区块以及合并区域
        /// </summary>
        /// <param name="hostGroupId"></param>
        /// <param name="logicCell"></param>
        public void AddCellToRegion(int hostGroupId, TheWarLogicCell logicCell)
        {
            if (!m_regions.ContainsKey(hostGroupId)) m_regions.Add(hostGroupId, new List<TheWarRegion>());

            var list = m_regions[hostGroupId];

            TheWarRegion hitedRegion = null;
            for (int i = 0; i < list.Count; i++)
            {
                var currentRegion = list[i];
                if (currentRegion.AddTest(logicCell))
                {
                    currentRegion.AddPosition(logicCell.Position, logicCell.SlaveCells);
                    if (hitedRegion == null)
                    {
                        hitedRegion = currentRegion;
                    }
                    else
                    {
                        hitedRegion.MergeRegion(currentRegion);
                        list.Remove(currentRegion);
                        i--;
                    }
                }
            }

            if (hitedRegion == null)
            {
                var cells = new HashSet<Vector2Int> { logicCell.Position };
                cells.UnionWith(logicCell.SlaveCells);
                list.Add(new TheWarRegion(m_env, cells));
            }

            IsDirty = true;
        }

        public void RemoveCellFromRegion(int hostGroupId, TheWarLogicCell cell)
        {
            if (m_regions == null) return;

            if (m_regions.TryGetValue(hostGroupId, out List<TheWarRegion> regions))
            {
                for (int i = 0; i < regions.Count; i++)
                {
                    var region = regions[i];
                    if (region.HasPosition(cell.Position))
                    {
                        region.RemoveCell(cell, out List<TheWarRegion> splitRegions);
                        if (splitRegions != null && splitRegions.Count > 1)
                        {
                            regions.Remove(region);
                            regions.AddRange(splitRegions);
                            break;
                        }
                    }
                }
            }

            IsDirty = true;
        }

        public void RaiseRegionCellChanged()
        {
            IsDirty = false;
            EventManager.Dispatch(ETModel.EventId.OnRegionCellChanged);
        }

        public int GetGroup(Vector2Int pos)
        {
            if (m_regions == null) return -1;

            foreach (var item in m_regions)
            {
                foreach (var region in item.Value)
                {
                    if (region.HasPosition(pos))
                    {
                        return item.Key;
                    }
                }
            }

            return -1;
        }

        public int GetRegionIndexOfGroup(Vector2Int pos)
        {
            if (m_regions == null) return -1;

            foreach (var item in m_regions)
            {
                foreach (var region in item.Value)
                {
                    if (region.HasPosition(pos))
                    {
                        return item.Value.IndexOf(region);
                    }
                }
            }

            return -1;
        }

        public TheWarRegion GetRegion(Vector2Int pos)
        {
            if (m_regions == null) return null;

            foreach (var item in m_regions)
            {
                foreach (var region in item.Value)
                {
                    if (region.HasPosition(pos))
                    {
                        return region;
                    }
                }
            }

            return null;
        }

        public List<TheWarRegion> GetAllRegion()
        {
            var res = new List<TheWarRegion>();
            if (m_regions != null)
            {
                foreach (var warRegions in m_regions.Values)
                    res.AddRange(warRegions);
            }
            return res;
        }

        public void Dispose()
        {
            m_regions = null;
        }

        internal void Clear()
        {
            m_regions.Clear();
        }
    }
}
