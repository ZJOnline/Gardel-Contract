using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using ETModel.Proto;

namespace GameClass
{
    public abstract class CellObject
    {
        public virtual string PrefabName { get; }

        public Vector2Int Position { get; private set; }
        public Vector2 UnityPosition
        {
            get
            {
                return Position - (Vector2)(MistBattleEnvironment.Instance.MapSize) / 2f;
            }
        }
        public bool IsBlock { get; private set; }

        public static CellObject Parse(List<int> cellConfig)
        {
            CellObject cellObj = null;
            if (cellConfig.Count >= 3)
            {
                if (cellConfig.Count == 3)//缺失类型信息,视为空格子
                {
                    cellObj = new EmptyCell(cellConfig);
                }
                else if (cellConfig.Count > 3)
                {
                    switch ((EnumGridType)cellConfig[3])
                    {
                        case EnumGridType.EgtNormal:
                            cellObj = new EmptyCell(cellConfig); break;
                        case EnumGridType.EgtSpiderWeb:
                            cellObj = new CobwebCell(cellConfig); break;
                        case EnumGridType.EgtIce:
                            cellObj = new IceCell(cellConfig); break;
                        case EnumGridType.EgtGrass:
                            cellObj = new GrassCell(cellConfig); break;
                        case EnumGridType.EgtShop:
                            cellObj = new ShopCell(cellConfig); break;
                    }
                }
            }

            return cellObj;
        }

        protected CellObject(List<int> cellConfig)
        {
            Position = new Vector2Int { x = cellConfig[0], y = cellConfig[1] };
            IsBlock = cellConfig[2] != 0;
        }

        public virtual void OnEnter(MistUnit unit) { }
        public virtual void OnExist(MistUnit unit) { }
    }

    public sealed class IntPositionCompare : EqualityComparer<Vector2Int>
    {
        public override bool Equals(Vector2Int a, Vector2Int b)
        {
            return a.x == b.x && a.y == b.y;
        }

        public override int GetHashCode(Vector2Int obj)
        {
            return obj.GetHashCode();
        }
    }
}
