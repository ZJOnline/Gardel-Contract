namespace GameClass
{
    public class DecipheringColumnUnit : MistUnit
    {
        public bool IsLight => GetPropertyValueBool(ETModel.Proto.MistUnitPropTypeEnum.MuptDecipheringColumnSwitch);
        public bool CanInteract => !GetPropertyValueBool(ETModel.Proto.MistUnitPropTypeEnum.MuptDecipheringColumnState);
        public DecipheringColumnUnit(NetPropertyMeta meta) : base(meta)
        {
        }
    }
}
