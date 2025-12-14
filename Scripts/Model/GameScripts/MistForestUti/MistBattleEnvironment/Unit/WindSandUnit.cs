namespace GameClass
{
    public class WindSandUnit : MistUnit
    {
        public WindSandUnit(NetPropertyMeta meta) : base(meta)
        {
        }

        protected override bool OnCanBeTouched(MovableUnit toucher)
        {
            return false;
        }

        public override bool CanLocalPlayerSee => true;

        public float EulerAngles => GetPropertyValueInt(ETModel.Proto.MistUnitPropTypeEnum.MuptEulerAngles);
    }
}

