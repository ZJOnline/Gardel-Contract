using FightLogic_Hotfix.Scripts.Battle;
using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using FightLogic_Model.Scripts.Core.Path.AStar;
using System.Collections.Generic;

public class PathContext
{
    private BattleLogic _battleLogic;
    private FightMapPathInfo _fightMapPathInfo;
    private AStarPathFinding _pathFinding;

    private Fix64 _startPosX;
    private Fix64 _startPosZ;
    private Fix64 _endPosX;
    private Fix64 _endPosZ;
    private Fix64 _middlePosZ;
    private int _tileNumX;
    private int _tileNumY;
    private byte[,] _tiles;
    private byte[,] _dynamicObstacle;

    private FixVector3[,] _logicPosArr;
    private Fix64[] _logicPosXArr;
    private Fix64[] _logicPosZArr;


    /// <summary>
    /// 最近可放置点搜索范围
    /// </summary>
    private const int NEAR_WALKABLE_SEARCH_RADIAS = 5;

    public PathContext(BattleLogic battleLogic)
    {
        _battleLogic = battleLogic;
    }

    public void Dispose()
    {
        _battleLogic = null;
        _fightMapPathInfo = null;
        _tiles = null;
        _dynamicObstacle = null;
        _logicPosArr = null;
        _logicPosXArr = null;
        _logicPosZArr = null;
        _pathFinding?.Dispose();
        _pathFinding = null;
    }

    public void SetMap(int fightMapId)
    {
        _pathFinding = new AStarPathFinding();
        _fightMapPathInfo = LogicConfigManager.Instance.GetJsonConfig<FightMapPathInfo>(fightMapId);
        _startPosX = (Fix64)_fightMapPathInfo.startPosX;
        _startPosZ = (Fix64)_fightMapPathInfo.startPosY * FightMapSetting.XZ_RATIO;
        _tileNumX = _fightMapPathInfo.tileNumX;
        _tileNumY = _fightMapPathInfo.tileNumY;
        _endPosX = _startPosX + _tileNumX * FightMapSetting.TILE_SIZE;
        _endPosZ = _startPosZ + _tileNumY * FightMapSetting.TILE_SIZE;
        _middlePosZ = (_startPosZ + _endPosZ) / 2;
        _logicPosArr = new FixVector3[_tileNumX, _tileNumY];
        _logicPosXArr = new Fix64[_tileNumX];
        _logicPosZArr = new Fix64[_tileNumY];
        _tiles = new byte[_tileNumX, _tileNumY];
        _dynamicObstacle = new byte[_tileNumX, _tileNumY];
        Fix64 x;
        Fix64 z;
        for (var i = 0; i < _tileNumX; i++)
        {
            x = _startPosX + (i + (Fix64)0.5f) * FightMapSetting.TILE_SIZE;
            _logicPosXArr[i] = x;
            for (var j = 0; j < _tileNumY; j++)
            {
                if (i == 0)
                {
                    z = _startPosZ + (j + (Fix64)0.5f) * FightMapSetting.TILE_SIZE;
                    _logicPosZArr[j] = z;
                }
                _logicPosArr[i, j] = new FixVector3(x, Fix64.Zero, _logicPosZArr[j]);

#if OpenStaticObstacle
                _tiles[i, j] = _fightMapPathInfo.tiles[j * _tileNumX + i];
#endif
            }
        }

        _pathFinding.InitMapData(_tiles);
    }

    public List<IntVector2> FindPath(LogicLiveObject agent, IntVector2 startTilePos, IntVector2 endTilePos)
    {
        byte[,] dynamicObstacle = GetDynamicObstacle(agent);
        return _pathFinding.FindPath(startTilePos, endTilePos, agent.PathTileSize, dynamicObstacle);
    }

    /// <summary>
    /// 通过逻辑坐标获取格子坐标
    /// </summary>
    /// <param name="logicPos"></param>
    /// <returns></returns>
    public IntVector2 GetTilePosByLogicPos(FixVector3 logicPos)
    {
        int x = GetTileXByLogicX(logicPos.x);
        int y = GetTileYByLogicZ(logicPos.z);
        return new IntVector2(x, y);
    }

    public int GetTileXByLogicX(Fix64 logicPosX)
    {
        return (int)Fix64.Floor((logicPosX - _startPosX) / FightMapSetting.TILE_SIZE);
    }

    public int GetTileYByLogicZ(Fix64 logicPosZ)
    {
        return (int)Fix64.Floor((logicPosZ - _startPosZ) / FightMapSetting.TILE_SIZE);
    }

    /// <summary>
    /// 获取格子中心点的逻辑位置
    /// </summary>
    /// <returns></returns>
    public FixVector3 GetLogicPosByTilePos(IntVector2 tilePos)
    {
        return _logicPosArr[tilePos.x, tilePos.y];
    }

    public FixVector3 GetLogicPosByTilePos(int tilePosX, int tilePosY)
    {
        return _logicPosArr[tilePosX, tilePosY];
    }

    public Fix64 GetLogicXByTile(int tilePosX)
    {
        return _logicPosXArr[tilePosX];
    }

    public Fix64 GetLogicZByTile(int tilePosY)
    {
        return _logicPosZArr[tilePosY];
    }

    public bool IsTileWalkableExclude(IntVector2 tilePos, int pathTileSize, LogicLiveObject exclude)
    {
        byte[,] dynamicObstacle = GetDynamicObstacle(exclude);
        bool isWalkable = IsTileWalkable(tilePos, pathTileSize, dynamicObstacle);
        return isWalkable;
    }

    public bool IsTileWalkable(IntVector2 tilePos, int pathTileSize, byte[,] dynamicObstacle)
    {
        int x;
        int y;
        for (var i = -pathTileSize + 1; i <= pathTileSize - 1; i++)
        {
            for (var j = -pathTileSize + 1; j <= pathTileSize - 1; j++)
            {
                x = tilePos.x + i;
                y = tilePos.y + j;
                if (x < 0 || x >= _tileNumX || y < 0 || y >= _tileNumY)
                    return false;

#if OpenStaticObstacle
                if (_tiles[x, y] == 1)
                    return false;
#endif

                if (dynamicObstacle[x, y] == 1)
                    return false;
            }
        }
        return true;
    }

    public bool IsInMap(IntVector2 tilePos, int pathTileSize)
    {
        int x;
        int y;
        for (var i = -pathTileSize + 1; i <= pathTileSize - 1; i++)
        {
            for (var j = -pathTileSize + 1; j <= pathTileSize - 1; j++)
            {
                x = tilePos.x + i;
                y = tilePos.y + j;
                if (x < 0 || x >= _tileNumX || y < 0 || y >= _tileNumY)
                    return false;
            }
        }
        return true;
    }

    public int ClampTileX(int tileX, int pathTileSize)
    {
        return ClampTile(tileX, pathTileSize, TileNumX);
    }

    public int ClampTileY(int tileY, int pathTileSize)
    {
        return ClampTile(tileY, pathTileSize, TileNumY);
    }

    private int ClampTile(int tile, int pathTileSize, int maxTile)
    {
        int min = pathTileSize;
        if (tile <= min)
        {
            return min;
        }

        int max = maxTile - pathTileSize - 1;
        if (tile >= max)
        {
            return max;
        }
        return tile;
    }

    public byte[,] GetDynamicObstacle(LogicLiveObject exclude)
    {
        ResetDynamicObstacle();
        LogicLiveObject liveObject;
        for (int index = 0, count = _battleLogic.AllLiveObjects.Count; index < count; index++)
        {
            liveObject = _battleLogic.AllLiveObjects.GetValueByIndex(index);
            if (liveObject.IsDead || liveObject.IsIgnorObstacle)
                continue;
            if (exclude == null || liveObject.Gid != exclude.Gid)
            {
                int objectTilePosX = GetTileXByLogicX(liveObject.LogicPosX);
                int objectTilePosY = GetTileYByLogicZ(liveObject.LogicPosZ);
                int offset = liveObject.PathTileSize - 1;
                for (var i = objectTilePosX - offset; i <= objectTilePosX + offset; i++)
                {
                    for (var j = objectTilePosY - offset; j <= objectTilePosY + offset; j++)
                    {
                        SetDynamicObstacleValue(i, j, 1);
                    }
                }
            }
        }
        return _dynamicObstacle;
    }

    /// <summary>
    /// 目标是否在动态阻挡上
    /// </summary>
    /// <param name="target"></param>
    /// <returns></returns>
    public bool IsInDynamicObstacle(LogicLiveObject target)
    {
        GetDynamicObstacle(target);
        IntVector2 objectTilePos = GetTilePosByLogicPos(target.LogicPos);
        int offset = target.PathTileSize - 1;
        for (var i = objectTilePos.x - offset; i <= objectTilePos.x + offset; i++)
        {
            for (var j = objectTilePos.y - offset; j <= objectTilePos.y + offset; j++)
            {
                if (GetDynamicObstacleValue(i, j) == 1)
                {
                    return true;
                }
            }
        }
        return false;
    }

    private void ResetDynamicObstacle()
    {
        for (var j = 0; j < _tileNumY; j++)
        {
            for (var i = 0; i < _tileNumX; i++)
            {
                _dynamicObstacle[i, j] = 0;
            }
        }
    }

    private byte GetDynamicObstacleValue(int x, int y)
    {
        if (x >= 0 && y >= 0 && x < _tileNumX && y < _tileNumY)
        {
            return _dynamicObstacle[x, y];
        }
        return 1;
    }

    private void SetDynamicObstacleValue(int x, int y, byte value)
    {
        if (x >= 0 && y >= 0 && x < _tileNumX && y < _tileNumY)
        {
            _dynamicObstacle[x, y] = value;
        }
    }

    /// <summary>
    /// 获取最近的可放置点
    /// </summary>
    /// <param name="logicPos">放置点</param>
    /// <param name="sizeRadias">尺寸半径</param>
    /// <param name="result"></param>
    /// <returns></returns>
    public bool GetNearWalkablePos(FixVector3 logicPos, int tileSize, out FixVector3 result)
    {
        result = logicPos;
        var tilePos = GetTilePosByLogicPos(logicPos);
        var dynamicObatacle = GetDynamicObstacle(null);
        IntVector2 selectTilePos;
        if (IsTileWalkable(tilePos, tileSize, dynamicObatacle))
        {
            return true;
        }
        else
        {
            for (var k = 1; k <= NEAR_WALKABLE_SEARCH_RADIAS; k++)
            {
                for (var w = 1; w <= NEAR_WALKABLE_SEARCH_RADIAS; w++)
                {
                    for (var i = 1; i >= -1; i--)
                    {
                        for (var j = -1; j <= 1; j++)
                        {
                            if (i != 0 && j != 0)
                            {
                                selectTilePos = tilePos + new IntVector2(i * k, j * w);
                                if (IsTileWalkable(selectTilePos, tileSize, dynamicObatacle))
                                {
                                    result = GetLogicPosByTilePos(selectTilePos);
                                    return true;
                                }
                            }
                        }
                    }
                }
            }
        }
        return false;
    }


    public Fix64 StartPosX => _startPosX;
    public Fix64 StartPosZ => _startPosZ;
    public Fix64 EndPosX => _endPosX;
    public Fix64 EndPosZ => _endPosZ;
    public Fix64 MiddlePosZ => _middlePosZ;
    public int TileNumY => _tileNumY;
    public int TileNumX => _tileNumX;
}
