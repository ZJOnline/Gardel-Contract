using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace GameClass
{
    public class EmptyCell : CellObject
    {
        public override string PrefabName => IsBlock ? "EmptyCell" : string.Empty;

        public EmptyCell(List<int> cellConfig)
            : base(cellConfig)
        {
        }
    }
}
