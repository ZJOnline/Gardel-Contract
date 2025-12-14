namespace GameClass
{
    public class DriftSandUnit : MistUnit
    {
        public DriftSandUnit(NetPropertyMeta meta) : base(meta)
        {
        }

        protected override bool OnCanBeTouched(MovableUnit toucher)
        {
            return false;
        }
    }
}