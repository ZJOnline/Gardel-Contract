using ETModel.Proto;

namespace GameClass
{
    public class TrapUnit : MistUnit
    {
        public MistTrapTypeEnum TrapType
        {
            get { return (MistTrapTypeEnum)GetPropertyValueInt(MistUnitPropTypeEnum.MuptTrapType); }
        }

        public TrapUnit(NetPropertyMeta meta) : base(meta)
        {
        }

        protected override bool OnCanBeTouched(MovableUnit toucher)
        {
            if(toucher is PlayerUnit player && player.IsLocalPlayer)
            {
                return Group != toucher.Group;
            }
            return false;
        }

    }
}
