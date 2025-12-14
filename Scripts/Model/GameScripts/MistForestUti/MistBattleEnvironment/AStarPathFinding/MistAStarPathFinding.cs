using ETModel;
using System.Collections.Generic;
using UnityEngine;

namespace GameClass
{
    public class MistAStarPathFinding
    {
        public enum FindingResult
        {
            Succ,
            Fail,
        }

        private const int MAX_SEARCH_TIMES = 100;
        private int _searchTimes = 0;
        private HashSet<MistAStarPathNode> _openList;
        private HashSet<MistAStarPathNode> _closeList;
        private List<MistAStarPathNode> _neighbourList;
        private Dictionary<MistAStarPathNode, MistAStarPathNode> _linkDic = new Dictionary<MistAStarPathNode, MistAStarPathNode>();

        private MistAStarPathNode[,] _map = null;
        private int _xMax;
        private int _yMax;
        private MistAStarPathNode _startNode;
        private MistAStarPathNode _endNode;

        public MistAStarPathFinding()
        {
            _openList = new HashSet<MistAStarPathNode>();
            _closeList = new HashSet<MistAStarPathNode>();
            _neighbourList = new List<MistAStarPathNode>();
        }

        public void Dispose()
        {
            _openList.Clear();
            _openList = null;
            _closeList.Clear();
            _closeList = null;
            _neighbourList.Clear();
            _neighbourList = null;
            _linkDic.Clear();
            _linkDic = null;
        }

        private void Reset()
        {
            _searchTimes = 0;
            _openList.Clear();
            _closeList.Clear();
            MistAStarPathNode item;
            for (var j = 0; j < _yMax; j++)
            {
                for (var i = 0; i < _xMax; i++)
                {
                    item = _map[i, j];
                    item.G = 0;
                    item.H = 0;
                    item.F = 0;
                }
            }
            _linkDic.Clear();
        }

        public void InitMapData(int xMax, int yMax)
        {
            _xMax = xMax;
            _yMax = yMax;
            _map = new MistAStarPathNode[_xMax, _yMax];
            for (var j = 0; j < _yMax; j++)
            {
                for (var i = 0; i < _xMax; i++)
                {
                    MistAStarPathNode node = new MistAStarPathNode(i, j);
                    _map[i, j] = node;
                }
            }
        }

        public void AddObstacles(List<Vector2Int> list)
        {
            BoundsInt bounds = new BoundsInt(new Vector3Int(0, 0, 0), new Vector3Int(_xMax, _yMax, 1));
            if (list != null && list.Count > 0)
            {
                foreach (var pos in list)
                {
                    if (bounds.Contains((Vector3Int)pos))
                    {
                        _map[pos.x, pos.y].State = 1;
                    }
                    else
                    {
                        Debug.LogError("not find");
                    }
                }
            }
        }

        public void RemoveObstacles(List<Vector2Int> list)
        {
            foreach (var pos in list)
            {
                _map[pos.x, pos.y].State = 0;
            }
        }

        public void AddObstacle(Vector2Int pos)
        {
            _map[pos.x, pos.y].State = 1;
        }

        public void RemoveObstacle(Vector2Int pos)
        {
            _map[pos.x, pos.y].State = 0;
        }

        public FindingResult FindPath(Vector2Int startPos, Vector2Int endPos, out List<Vector2Int> path)
        {
            path = null;
            if (!CheckCanFindPath(startPos, endPos))
            {
                return FindingResult.Fail;
            }

            Reset();
            bool isSucc = TryFindPath(startPos, endPos);
            //如果找到路径，回溯寻路
            if (isSucc)
            {
                path = GeneratePathToEnd();
                return FindingResult.Succ;
            }
            //如果没找到路径，取关闭列表中距离目的地最近的点为新的目标点回溯寻路
            else
            {
                path = GeneratePathToNearest();
                return FindingResult.Succ;
            }
        }


        private bool CheckCanFindPath(Vector2Int startPos, Vector2Int endPos)
        {
            if (_map == null)
            {
                return false;
            }
            if (!IsPosInMap(startPos) || !IsPosInMap(endPos))
            {
                return false;
            }
            if (GetNode(endPos.x, endPos.y).State == 1)
            {
                return false;
            }
            return true;
        }


        private bool TryFindPath(Vector2Int startPos, Vector2Int endPos)
        {
            _startNode = GetNode(startPos.x, startPos.y);
            _endNode = GetNode(endPos.x, endPos.y);

            _startNode.SetH(GetDistance(_startNode, _endNode));
            _openList.Add(_startNode);
            MistAStarPathNode curNode;
            while (_openList.Count >= 1)
            {
                _searchTimes++;
                if (_searchTimes > MAX_SEARCH_TIMES)
                    return false;
                curNode = GetMinFFromOpenList();
                _openList.Remove(curNode);
                _closeList.Add(curNode);

                var neighbourList = GetWakableNeighbours(curNode);
                MistAStarPathNode neighbourNode;
                for (int i = 0, count = neighbourList.Count; i < count; i++)
                {
                    neighbourNode = neighbourList[i];
                    int G = curNode.G + GetDistance(neighbourNode, curNode);
                    //已在开启列表，只更新父节点和G
                    if (_openList.Contains(neighbourNode))
                    {
                        if (G < neighbourNode.G)
                        {
                            neighbourNode.SetG(G);
                            _linkDic[neighbourNode] = curNode;
                        }
                    }
                    //不在开启列表
                    else
                    {
                        neighbourNode.SetGAndH(G, GetDistance(neighbourNode, _endNode));
                        _linkDic[neighbourNode] = curNode;
                        //找到目标点
                        if (neighbourNode == _endNode)
                        {
                            return true;
                        }
                        //不是目标点，加入开启列表
                        else
                        {
                            _openList.Add(neighbourNode);
                        }
                    }
                }
            }
            return false;
        }

        //找到目标点，生成路径
        private List<Vector2Int> GeneratePathToEnd()
        {
            return GeneratePath(_endNode);
        }

        //未找到目标点，生成到目标点最近的可到达点路径
        private List<Vector2Int> GeneratePathToNearest()
        {
            MistAStarPathNode targetNode = GetMinHFromCloseList();
            return GeneratePath(targetNode);
        }

        private List<Vector2Int> GeneratePath(MistAStarPathNode targetNode)
        {
            List<Vector2Int> path = new List<Vector2Int>();
            Vector2Int pos;
            MistAStarPathNode curNode = targetNode;
            while (curNode != _startNode)
            {
                pos = new Vector2Int(curNode.X, curNode.Y);
                path.Add(pos);
                curNode = _linkDic[curNode];
            };
            path.Add(new Vector2Int(_startNode.X, _startNode.Y));
            path.Reverse();
            return path;
        }

        //获取开启列表中估值最小的点
        private MistAStarPathNode GetMinFFromOpenList()
        {
            bool isInit = false;
            MistAStarPathNode selectNode = default;
            foreach (var curNode in _openList)
            {
                if (!isInit)
                {
                    isInit = true;
                    selectNode = curNode;
                }
                else
                {
                    if (curNode.F > selectNode.F)
                    {
                        continue;
                    }
                    else if (curNode.F < selectNode.F)
                    {
                        selectNode = curNode;
                    }
                    else
                    {
                        //启发式搜索，找最近的
                        if (curNode.H > selectNode.H)
                        {
                            continue;
                        }
                        else if (curNode.H < selectNode.H)
                        {
                            selectNode = curNode;
                        }
                        else
                        {
                            selectNode = selectNode.ID < curNode.ID ? selectNode : curNode;
                        }
                    }
                }
            }
            return selectNode;
        }

        //获取关闭列表中离目的地最近的点
        private MistAStarPathNode GetMinHFromCloseList()
        {
            bool isInit = false;
            MistAStarPathNode selectNode = default;
            foreach (var curNode in _closeList)
            {
                if (!isInit)
                {
                    isInit = true;
                    selectNode = curNode;
                }
                else
                {
                    if (curNode.H < selectNode.H)
                    {
                        selectNode = curNode;
                    }
                    else if (curNode.H == selectNode.H)
                    {
                        //同等距离，选路径最短的
                        if (curNode.F < selectNode.F)
                        {
                            selectNode = curNode;
                        }
                        else if (curNode.F == selectNode.F)
                        {
                            selectNode = selectNode.ID < curNode.ID ? selectNode : curNode;
                        }
                    }
                }
            }
            return selectNode;
        }

        private List<MistAStarPathNode> GetWakableNeighbours(MistAStarPathNode node)
        {
            _neighbourList.Clear();
            MistAStarPathNode neighbourNode;
            int x;
            int y;
            for (var i = -1; i <= 1; i++)
            {
                for (var j = -1; j <= 1; j++)
                {
                    if (i == 0 && j == 0)
                        continue;
                    x = node.X + i;
                    y = node.Y + j;
                    if (!IsPosInMap(x, y))
                        continue;
                    neighbourNode = GetNode(x, y);
                    if (!_closeList.Contains(neighbourNode) && IsNeighbourNodeWalkable(node, neighbourNode))
                    {
                        _neighbourList.Add(neighbourNode);
                    }
                }
            }
            return _neighbourList;
        }

        public bool IsNeighbourNodeWalkable(Vector2Int centerPos, Vector2Int neighbourPos)
        {
            if (neighbourPos.x >= _xMax || neighbourPos.y >= _yMax || neighbourPos.x < 0 || neighbourPos.y < 0)
                return false;
            var centerNode = GetNode(centerPos.x, centerPos.y);
            var neighbourNode = GetNode(neighbourPos.x, neighbourPos.y);
            return IsNeighbourNodeWalkable(centerNode, neighbourNode);
        }

        private bool IsNeighbourNodeWalkable(MistAStarPathNode centerNode, MistAStarPathNode neighbourNode)
        {
            if (!IsNodeWalkable(neighbourNode.X, neighbourNode.Y))
                return false;
            if (centerNode.X != neighbourNode.X && centerNode.Y != neighbourNode.Y)
            {
                int signX = neighbourNode.X - centerNode.X;
                MistAStarPathNode crossXNode = GetNode(centerNode.X + signX, centerNode.Y);
                if (!IsNodeWalkable(crossXNode))
                {
                    return false;
                }

                int signY = neighbourNode.Y - centerNode.Y;
                MistAStarPathNode crossYNode = GetNode(centerNode.X, centerNode.Y + signY);
                if (!IsNodeWalkable(crossYNode))
                {
                    return false;
                }
            }
            return true;
        }



        public bool IsNodeWalkable(int x, int y)
        {
            if (!IsPosInMap(x, y))
            {
                return false;
            }
            return IsNodeWalkable(GetNode(x, y));
        }

        private bool IsNodeWalkable(MistAStarPathNode node)
        {
            return node.State == 0;
        }

        private int GetDistance(MistAStarPathNode nodeA, MistAStarPathNode nodeB)
        {
            //曼哈顿估价
            //return (System.Math.Abs(nodeA.X - nodeB.X) + System.Math.Abs(nodeA.Y - nodeB.Y)) * 10;

            //对角线估价
            int deltaX = System.Math.Abs(nodeA.X - nodeB.X);
            int deltaY = System.Math.Abs(nodeA.Y - nodeB.Y);
            if (deltaX > deltaY)
            {
                return 14 * deltaY + 10 * (deltaX - deltaY);
            }
            else
            {
                return 14 * deltaX + 10 * (deltaY - deltaX);
            }
        }

        /// <summary>
        /// 点是否在地图上
        /// </summary>
        /// <param name="pos"></param>
        /// <returns></returns>
        private bool IsPosInMap(Vector2Int pos)
        {
            return pos != null && IsPosInMap(pos.x, pos.y);
        }

        private bool IsPosInMap(int x, int y)
        {
            return x >= 0 && x < _xMax && y >= 0 && y < _yMax;
        }

        private MistAStarPathNode GetNode(int x, int y)
        {
            return _map[x, y];
        }
    }
}
