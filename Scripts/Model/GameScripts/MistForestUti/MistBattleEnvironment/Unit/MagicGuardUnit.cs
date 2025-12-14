namespace GameClass
{
    public class MagicGuardUnit : MistUnit
    {
        public MagicGuardUnit(NetPropertyMeta meta) : base(meta)
        {

        }

        public long MasterTargetId => GetPropertyValueLong(ETModel.Proto.MistUnitPropTypeEnum.MuptMasterTargetId);
        public int ExtBuffId => GetPropertyValueInt(ETModel.Proto.MistUnitPropTypeEnum.MuptMagicGuardExtBuffId);
    }
}
