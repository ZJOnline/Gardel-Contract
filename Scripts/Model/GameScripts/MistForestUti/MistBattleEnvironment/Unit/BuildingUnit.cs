using ETModel.Proto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameClass
{
    public class BuildingUnit : MistUnit
    {
        public bool IsNext => MistBattleEnvironment.Instance.MapLevel < EnteringMap;
        public int EnteringMap => GetPropertyValueInt(MistUnitPropTypeEnum.MuptExitToLevel);

        public override string ColorName
        {
            get
            {
                return string.Format(MistBattleEnvironment.LocalStringGetter(705), EnteringMap);
            }
        }

        public bool IsUnlocked
        {
            get
            {
                if (MistBattleEnvironment.Instance.MapRule == EnumMistRuleKind.EmrkCommon)
                    return MistBattleEnvironment.Instance.MapLevel <= MistBattleEnvironment.Instance.LocalPlayer.UnLockedLevel;
                else
                    return false;
            }
        }

        public BuildingUnit(NetPropertyMeta meta) : base(meta)
        {
        }

        protected override bool OnCanBeTouched(MovableUnit toucher)
        {
            if (toucher is PlayerUnit player && player.IsLocalPlayer)
            {
                if (player.IsBossWaiting)
                {
                    MistBattleEnvironment.Instance.RaiseErrorOp(EnumErrorOp.EntryBuilding_BossWaiting_NoEnter);
                    return false;
                }
                else if (!IsUnlocked)
                {
                    MistBattleEnvironment.Instance.RaiseErrorOp(EnumErrorOp.NotUnlockLevel, EnteringMap);
                    return false;
                }
                else if (player.IsWaitingComfirmSwitchMap)
                {
                    return false;
                }
                else
                    return true;
            }

            return false;
        }
    }
}
