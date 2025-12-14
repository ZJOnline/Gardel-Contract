namespace GameClass
{
    public class VolcanoStoneUnit : MistUnit
    {
        public bool IsLanded => GetPropertyValueBool(ETModel.Proto.MistUnitPropTypeEnum.MuptIsVolcanoStoneLanded);
        protected override bool OnCanBeTouched(MovableUnit toucher)
        {
            return base.OnCanBeTouched(toucher) && IsLanded;
        }

        public VolcanoStoneUnit(NetPropertyMeta meta) : base(meta)
        {
        }
    }
}