namespace GameClass
{
    public class BossGargoyleUnit : ActivityBossUnit
    {
        public override bool CanLocalPlayerSee => base.CanLocalPlayerSee && Stage != 1;

        public BossGargoyleUnit(NetPropertyMeta meta) : base(meta)
        {
        }
    }
}
