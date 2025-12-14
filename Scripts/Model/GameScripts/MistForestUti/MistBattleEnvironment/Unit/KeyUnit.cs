using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameClass
{
    public class KeyUnit : MistUnit
    {
        public bool IsLooted
        {
            get { return GetPropertyValueBool(ETModel.Proto.MistUnitPropTypeEnum.MuptWaitingBossState); }
        }


        public override bool CanLocalPlayerSee => base.CanLocalPlayerSee && !IsLooted;

        protected override bool OnCanBeTouched(MovableUnit toucher)
        {
            if (toucher.IsLocalUnit)
            {
                return !IsLooted;
            }
            return false;
        }

        public KeyUnit(NetPropertyMeta meta) : base(meta)
        {
        }
    }
}
