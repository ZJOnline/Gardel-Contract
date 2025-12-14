using UnityEngine;

namespace GameClass
{
    public class GuardMonsterUnit : MovableUnit
    {
        public GuardMonsterUnit(NetPropertyMeta metadata) : base(metadata)
        {
        }

        public bool IsArresting => GetPropertyValueBool(ETModel.Proto.MistUnitPropTypeEnum.MuptGuardMonsterArrestingFlag);
    }
}
