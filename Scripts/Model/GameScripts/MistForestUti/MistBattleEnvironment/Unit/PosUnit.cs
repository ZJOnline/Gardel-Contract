using ETModel.Proto;

namespace GameClass
{
    public class PosUnit : MistUnit
    {
        public MistUnitTypeEnum OwnerType => (MistUnitTypeEnum)GetPropertyValueInt(MistUnitPropTypeEnum.MuptTypeOfBornPos);
        public PosUnit(NetPropertyMeta meta) : base(meta)
        {
        }
    }
}
