namespace GameClass
{
    public class SlimeMonsterUnit : MovableUnit
    {
        protected override bool IsCanCheckTouch => true;
        public SlimeMonsterUnit(NetPropertyMeta metadata) : base(metadata)
        {
        }
    }
}
