using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameClass
{
    public class CobwebCell : CellObject
    {
        public CobwebCell(List<int> cellConfig) : base(cellConfig)
        {
        }

        public override void OnEnter(MistUnit unit)
        {
            if (unit is PlayerUnit mu)
            {
                mu.MoveSpeedFactor -= 0.5f;
                mu.InCobWeb = true;
            }
        }

        public override void OnExist(MistUnit unit)
        {
            if (unit is PlayerUnit mu)
            {
                mu.MoveSpeedFactor += 0.5f;
                mu.InCobWeb = false;
            }
        }
    }
}
