using ETModel.Proto;
using FightLogic_Hotfix.Scripts.Core.Config;
namespace GameClass
{
    public class MazeDoorUnit : MistUnit
    {
        public int MazeDoorRace => GetPropertyValueInt(ETModel.Proto.MistUnitPropTypeEnum.MuptMazeDoorRace);
        public bool MazeDoorOpenState => GetPropertyValueBool(ETModel.Proto.MistUnitPropTypeEnum.MuptMazeDoorOpenState);
        public int OpenRewardId => LogicConfigManager.Instance.GameConfig.mistmazeitems[MazeDoorRace - 1];

        public override bool CanLocalPlayerSeeHud => base.CanLocalPlayerSeeHud && !MazeDoorOpenState;

        public override bool IsShowDynamicBtn => base.IsShowDynamicBtn && !MazeDoorOpenState;

        public MazeDoorUnit(NetPropertyMeta meta) : base(meta)
        {
        }
    }
}