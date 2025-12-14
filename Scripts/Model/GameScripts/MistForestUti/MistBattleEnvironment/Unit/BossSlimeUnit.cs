namespace GameClass
{
    public class BossSlimeUnit : ActivityBossUnit
    {
        public BossSlimeUnit(NetPropertyMeta meta) : base(meta)
        {
        }


        protected override bool OnCanBeTouched(MovableUnit toucher)
        {
            return base.OnCanBeTouched(toucher) || toucher is SlimeMonsterUnit;
        }
    }
}
