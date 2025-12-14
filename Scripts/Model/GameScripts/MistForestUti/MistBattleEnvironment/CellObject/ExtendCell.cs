using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace GameClass
{
    /// <summary>
    /// 可扩展的进入和离开判定范围格子
    /// </summary>
    public abstract class ExtendCell : CellObject
    {
        /// <summary>
        /// 表示CellObject的判定范围,以坐标位置为原点的外扩圈数
        /// </summary>
        protected virtual int Extend { get; }

        public List<Vector2Int> ExtendPositions { get; private set; }

        protected ExtendCell(List<int> cellConfig) : base(cellConfig)
        {
            ExtendPositions = new List<Vector2Int>();
            for (int x = -Extend; x <= Extend; x++)
            {
                for (int y = -Extend; y <= Extend; y++)
                {
                    ExtendPositions.Add(new Vector2Int(Position.x + x, Position.y + y));
                }
            }
        }
    }
}
