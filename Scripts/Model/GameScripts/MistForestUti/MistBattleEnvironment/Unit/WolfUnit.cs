namespace GameClass
{
    public class WolfUnit : MovableUnit
    {
        public WolfUnit(NetPropertyMeta metadata) : base(metadata)
        {
        }

        public int WarningDistance => GetPropertyValueInt(ETModel.Proto.MistUnitPropTypeEnum.MuptWolfWarningDis);
    }
}