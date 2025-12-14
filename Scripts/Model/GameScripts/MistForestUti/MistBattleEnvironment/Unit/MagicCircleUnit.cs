namespace GameClass
{
    public class MagicCircleUnit : MistUnit
    {
        public int MagicLightFlag => GetPropertyValueInt(ETModel.Proto.MistUnitPropTypeEnum.MuptMagicLightFlag);
        public int MagicCannotLightFlag => GetPropertyValueInt(ETModel.Proto.MistUnitPropTypeEnum.MuptMagicCannotLightFlag);

        public override bool CanLocalPlayerSee => true;
        protected override bool OnCanBeTouched(MovableUnit toucher)
        {
            return false;
        }
        public MagicCircleUnit(NetPropertyMeta meta) : base(meta)
        {
        }

        public bool IsLight(int index)
        {
            return IsMatch(index, MagicLightFlag);
        }

        public bool IsCannotLight(int index)
        {
            return IsMatch(index, MagicCannotLightFlag);
        }

        private bool IsMatch(int index, int flag)
        {
            return ((1 << index) & flag) > 0;
        }
    }
}