namespace GameClass
{
    public class BossSkeletonKingUnit : ActivityBossUnit
    {
        public BossSkeletonKingUnit(NetPropertyMeta meta) : base(meta)
        {
        }

        protected override bool OnCanBeTouched(MovableUnit toucher)
        {
            if (Stage == 1)
            {
                MistBattleEnvironment.Instance.RaiseErrorOp(EnumErrorOp.NotAllowedTouchInvincibleSkeletonKing);
                return false;
            }
            return base.OnCanBeTouched(toucher);
        }
    }
}