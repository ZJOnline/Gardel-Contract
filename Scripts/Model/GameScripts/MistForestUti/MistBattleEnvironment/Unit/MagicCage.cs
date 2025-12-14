using ETModel.Proto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameClass
{
    public class MagicCage : MistUnit
    {
        public int Radius => (int)GetPropertyValueFlaot(MistUnitPropTypeEnum.MuptCageRadius);

        public MagicCage(NetPropertyMeta meta) : base(meta)
        {
        }
    }
}
