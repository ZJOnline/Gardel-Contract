using FightLogic_Hotfix.Scripts.Battle.Map;
using FightLogic_Model.Scripts.Core.Path.AStar;
using UnityEngine;

public class FightMapPath : MonoBehaviour
{
    private byte[,] _tiles;
    public Vector2 _startPos = new Vector2(-12.5f, -2.5f);
    public int _xTileNum = 125;
    public int _yTileNum = 45;

    public const float SIZE_X = FightMapSetting.TILE_SIZE;
    public const float SIZE_Y = SIZE_X / FightMapSetting.XZ_RATIO;
    private float _alpha = 0.5f;
    private BoxCollider _boxCollider;

    public void Load(FightMapPathInfo fightMapPathInfo)
    {
        _startPos = new Vector2(fightMapPathInfo.startPosX, fightMapPathInfo.startPosY);
        _xTileNum = fightMapPathInfo.tileNumX;
        _yTileNum = fightMapPathInfo.tileNumY;
        _tiles = new byte[_xTileNum, _yTileNum];
        for (var i = 0; i < _xTileNum; i++)
        {
            for (var j = 0; j < _yTileNum; j++)
            {
                _tiles[i, j] = fightMapPathInfo.tiles[j * _xTileNum + i];
            }
        }

        RefreshCollider();
    }

    private void OnDrawGizmos()
    {
        InitTiles();
        InitBoxCollider();
        Color previousColor = Gizmos.color;
        DrawTils();
        Gizmos.color = previousColor;
    }


    private void InitTiles()
    {
        if (Tiles == null)
        {
            _tiles = new byte[_xTileNum, _yTileNum];
            for (var i = 0; i < XTileNum; i++)
            {
                for (var j = 0; j < YTileNum; j++)
                {
                    Tiles[i, j] = (byte)PathNodeState.Wakable;
                }
            }
        }
    }

    private void InitBoxCollider()
    {
        if (_boxCollider == null)
        {
            _boxCollider = GetComponent<BoxCollider>();
            if (_boxCollider == null)
            {
                _boxCollider = gameObject.AddComponent<BoxCollider>();
            }
            RefreshCollider();
        }
    }

    private void DrawTils()
    {
        for (var i = 0; i < XTileNum; i++)
        {
            for (var j = 0; j < YTileNum; j++)
            {
                var centerX = _startPos.x + (i + 0.5f) * SIZE_X;
                var centerY = _startPos.y + (j + 0.5f) * SIZE_Y;
                Gizmos.color = GetColorByType((PathNodeState)Tiles[i, j], _alpha);
                Gizmos.DrawCube(new Vector2(centerX, centerY), new Vector2(SIZE_X, SIZE_Y));
            }
        }

    }




    private void RefreshCollider()
    {
        if (_boxCollider != null)
        {
            var sizeX = _xTileNum * SIZE_X;
            var sizeY = _yTileNum * SIZE_Y;
            var centerX = _startPos.x + sizeX / 2;
            var centerY = _startPos.y + sizeY / 2;
            _boxCollider.size = new Vector3(sizeX, sizeY);
            _boxCollider.center = new Vector3(centerX, centerY);
        }
    }

    public void SetTypeByPos(Vector2 pos, PathNodeState type, int brushSize = 1)
    {
        var x = Mathf.FloorToInt((pos.x - _startPos.x) / SIZE_X);
        var y = Mathf.FloorToInt((pos.y - _startPos.y) / SIZE_Y);
        for (var i = -brushSize + 1; i < brushSize; i++)
        {
            for (var j = -brushSize + 1; j < brushSize; j++)
            {
                var tempX = x + i;
                var tempY = y + j;
                if(IsTileInMap(tempX, tempY))
                {
                    _tiles[tempX, tempY] = (byte)type;
                }
                
            }

        }
    }

    private bool IsTileInMap(int x, int y)
    {
        return x >= 0 && x < _xTileNum && y >= 0 && y < _yTileNum;
    }


    public byte[,] Tiles => _tiles;
    public Vector2 StartPos
    {
        get
        {
            return _startPos;
        }
        set
        {
            if (_startPos != value)
            {
                _startPos = value;
                RefreshCollider();
            }
        }
    }

    public int XTileNum
    {
        get
        {
            return _xTileNum;
        }
        set
        {
            if (_xTileNum != value)
            {
                byte[,] newTiles = new byte[value, _yTileNum];
                if (_xTileNum < value)
                {
                    for (var i = 0; i < value; i++)
                    {
                        for (var j = 0; j < _yTileNum; j++)
                        {
                            if (i < _xTileNum)
                            {
                                newTiles[i, j] = Tiles[i, j];
                            }
                            else
                            {
                                newTiles[i, j] = (byte)PathNodeState.Wakable;
                            }
                        }
                    }
                }
                else
                {
                    for (var i = 0; i < value; i++)
                    {
                        for (var j = 0; j < _yTileNum; j++)
                        {
                            newTiles[i, j] = Tiles[i, j];
                        }
                    }
                }
                _xTileNum = value;
                _tiles = newTiles;
                RefreshCollider();
            }
        }
    }

    public int YTileNum
    {
        get
        {
            return _yTileNum;
        }
        set
        {
            if (_yTileNum != value)
            {
                byte[,] newTiles = new byte[_xTileNum, value];
                if (_yTileNum < value)
                {
                    for (var i = 0; i < _xTileNum; i++)
                    {
                        for (var j = 0; j < value; j++)
                        {
                            if (j < _yTileNum)
                            {
                                newTiles[i, j] = Tiles[i, j];
                            }
                            else
                            {
                                newTiles[i, j] = (byte)PathNodeState.Wakable;
                            }
                        }
                    }
                }
                else
                {
                    for (var i = 0; i < _xTileNum; i++)
                    {
                        for (var j = 0; j < value; j++)
                        {
                            newTiles[i, j] = Tiles[i, j];
                        }
                    }
                }
                _yTileNum = value;
                _tiles = newTiles;
                RefreshCollider();
            }
        }
    }

    public PathNodeState BrushType { get; set; }


    public static Color GetColorByType(PathNodeState value, float alpha)
    {
        return value == PathNodeState.Wakable ? new Color(0, 0, 1, alpha) : new Color(1, 0, 0, alpha);
    }
}
