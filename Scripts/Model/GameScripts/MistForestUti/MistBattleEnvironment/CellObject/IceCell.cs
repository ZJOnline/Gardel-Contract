using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameClass
{
    public class IceCell : CellObject
    {
        public IceCell(List<int> cellConfig) : base(cellConfig)
        {
        }

        public override void OnEnter(MistUnit unit)
        {
            if (unit is MovableUnit mu)
            {
                mu.MoveSpeedFactor += 0.5f;
                mu.FrictionFactor -= 0.93f;
            }

        }

        public override void OnExist(MistUnit unit)
        {
            if (unit is MovableUnit mu)
            {
                mu.MoveSpeedFactor -= 0.5f;
                mu.FrictionFactor += 0.93f;
            }
        }
    }
}
