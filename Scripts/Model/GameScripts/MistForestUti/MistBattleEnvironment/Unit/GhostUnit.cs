using ETModel.Proto;

namespace GameClass
{
    public class GhostUnit : MovableUnit
    {
        protected override bool OnCanBeTouched(MovableUnit toucher)
        {
            if (toucher is PlayerUnit player && player.IsLocalPlayer)
            {
                if (player.IsBattling) return false;
                if (player.IsBossWaiting) return false;

                return true;
            }
            return !GetPropertyValueBool(MistUnitPropTypeEnum.MuptPreDeadState);
        }
        public GhostUnit(NetPropertyMeta meta) : base(meta)
        {
        }
    }
}
