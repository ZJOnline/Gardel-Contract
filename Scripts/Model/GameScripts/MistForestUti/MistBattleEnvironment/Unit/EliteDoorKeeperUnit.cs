using ETModel.Proto;

namespace GameClass
{
    public class EliteDoorKeeperUnit : MistUnit
    {
        public EliteDoorKeeperUnit(NetPropertyMeta meta) : base(meta)
        {
        }

        public override bool CanLocalPlayerSee => base.CanLocalPlayerSee && !HasComplexPropertyValue(ComplexPropTypeEnum.CpteBeatMonsterPlayerList, MistBattleEnvironment.Instance.LocalPlayerId);
    }
}