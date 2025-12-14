using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;

namespace FightLogic_Model.Scripts.Core.Path.AStar
{
    public class AStarPathFinding
    {
        private const int MAX_SEARCH_TIMES = 40;
        private int _searchTimes = 0;
        private HashSet<AStarPathNode> _openList;
        private HashSet<AStarPathNode> _closeList;
        private List<AStarPathNode> _neighbourList;
        private Dictionary<AStarPathNode, AStarPathNode> _linkDic = new Dictionary<AStarPathNode, AStarPathNode>();
        private Dictionary<int, bool> _walkableDic = new Dictionary<int, bool>();

        private AStarPathNode[,] _map = null;
        private int _xMax;
        private int _yMax;
        private AStarPathNode _startNode;
        private AStarPathNode _endNode;

        //动态阻挡
        private byte[,] _dynamicObstacle;
        public AStarPathFinding()
        {
            _openList = new HashSet<AStarPathNode>();
            _closeList = new HashSet<AStarPathNode>();
            _neighbourList = new List<AStarPathNode>();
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
            _walkableDic.Clear();
            _walkableDic = null;
        }

        private void Reset()
        {
            _searchTimes = 0;
            _openList.Clear();
            _closeList.Clear();
            AStarPathNode item;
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
            _walkableDic.Clear();
        }

        public void InitMapData(byte[,] data)
        {
            _xMax = data.GetLength(0);
            _yMax = data.GetLength(1);
            _map = new AStarPathNode[_xMax, _yMax];
            for (var j = 0; j < _yMax; j++)
            {
                for (var i = 0; i < _xMax; i++)
                {
                    AStarPathNode node = new AStarPathNode(i, j);
#if OpenStaticObstacle
                    node.State = data[i, j];
#endif
                    _map[i, j] = node;
                }
            }
        }

        public List<IntVector2> FindPath(IntVector2 startPos, IntVector2 endPos, int agentSize, byte[,] dynamicObstacle)
        {
            if (!CheckCanFindPath(startPos, endPos))
            {
                return null;
            }

            Reset();
            _dynamicObstacle = dynamicObstacle;
            agentSize = System.Math.Max(1, agentSize);
            bool isSucc = TryFindPath(startPos, endPos, agentSize);
            //如果找到路径，回溯寻路
            if (isSucc)
            {
                return GeneratePathToEnd();
            }
            //如果没找到路径，取关闭列表中距离目的地最近的点为新的目标点回溯寻路
            else
            {
                return GeneratePathToNearest();
            }
        }


        private bool CheckCanFindPath(IntVector2 startPos, IntVector2 endPos)
        {
#if OpenStaticObstacle
            if (_map == null)
            {
                return false;
            }
#endif
            if (!IsPosInMap(startPos) || !IsPosInMap(endPos))
            {
                return false;
            }
            if (startPos == endPos)
            {
                return false;
            }
            return true;
        }


        private bool TryFindPath(IntVector2 startPos, IntVector2 endPos, int agentSize)
        {
            _startNode = GetNode(startPos.x, startPos.y);
            _endNode = GetNode(endPos.x, endPos.y);

            _startNode.SetH(GetDistance(_startNode, _endNode));
            _openList.Add(_startNode);
            AStarPathNode curNode;
            while (_openList.Count >= 1)
            {
                _searchTimes++;
                if (_searchTimes > MAX_SEARCH_TIMES)
                    return false;
                curNode = GetMinFFromOpenList();
                _openList.Remove(curNode);
                _closeList.Add(curNode);

                var neighbourList = GetWakableNeighbours(curNode, agentSize);
                AStarPathNode neighbourNode;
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
        private List<IntVector2> GeneratePathToEnd()
        {
            return GeneratePath(_endNode);
        }

        //未找到目标点，生成到目标点最近的可到达点路径
        private List<IntVector2> GeneratePathToNearest()
        {
            AStarPathNode targetNode = GetMinHFromCloseList();
            return GeneratePath(targetNode);
        }

        private List<IntVector2> GeneratePath(AStarPathNode targetNode)
        {
            List<IntVector2> path = new List<IntVector2>();
            IntVector2 pos;
            AStarPathNode curNode = targetNode;
            while (curNode != _startNode)
            {
                pos = new IntVector2(curNode.X, curNode.Y);
                path.Add(pos);
                curNode = _linkDic[curNode];
            };
            path.Reverse();
            return path;
        }

        //获取开启列表中估值最小的点
        private AStarPathNode GetMinFFromOpenList()
        {
            bool isInit = false;
            AStarPathNode selectNode = default;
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
        private AStarPathNode GetMinHFromCloseList()
        {
            bool isInit = false;
            AStarPathNode selectNode = default;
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

        private List<AStarPathNode> GetWakableNeighbours(AStarPathNode node, int agentSize)
        {
            _neighbourList.Clear();
            AStarPathNode neighbourNode;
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
                    if (IsPosInMap(x, y))
                    {
                        neighbourNode = GetNode(x, y);
                        if (!_closeList.Contains(neighbourNode) && CheckNodeWakableWithSize(neighbourNode, agentSize))
                        {
                            _neighbourList.Add(neighbourNode);
                        }
                    }
                }
            }
            return _neighbourList;
        }

        private bool CheckNodeWakableWithSize(AStarPathNode node, int agentSize)
        {
            if (_walkableDic.TryGetValue(node.ID, out bool isWalkable))
            {
                return isWalkable;
            }
            int x;
            int y;
            for (var i = -agentSize + 1; i < agentSize; i++)
            {
                for (var j = -agentSize + 1; j < agentSize; j++)
                {
                    x = node.X + i;
                    y = node.Y + j;
                    if (!CheckNodeWalkable(x, y))
                    {
                        _walkableDic[node.ID] = false;
                        return false;
                    }
                }
            }
            _walkableDic[node.ID] = true;
            return true;
        }

        private bool CheckNodeWalkable(int x, int y)
        {
            if (!IsPosInMap(x, y))
            {
                return false;
            }
            if (_dynamicObstacle != null)
            {
                if (_dynamicObstacle[x, y] == 1)
                {
                    return false;
                }
            }
#if OpenStaticObstacle
            if (GetNode(x, y).State != 0)
            {
                return false;
            }
#endif
            return true;
        }

        private int GetDistance(AStarPathNode nodeA, AStarPathNode nodeB)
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
        private bool IsPosInMap(IntVector2 pos)
        {
            return pos != null && IsPosInMap(pos.x, pos.y);
        }

        private bool IsPosInMap(int x, int y)
        {
            return x >= 0 && x < _xMax && y >= 0 && y < _yMax;
        }

        private AStarPathNode GetNode(int x, int y)
        {
            return _map[x, y];
        }
    }
}
