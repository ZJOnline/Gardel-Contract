using FightLogic_Hotfix.Scripts.Core.FSM;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class CameraState_Init : State<FightCameraSM>
{
    public CameraState_Init(FightCameraSM owner) : base(owner)
    {
    }

    public override void OnEnter(object param)
    {
        base.OnEnter(param);

        bool isVirtualFight = BattleDataConverter.IsVirtualFight(Owner.BattleLogic.BattleSubType);
        if(isVirtualFight)
        {
            Owner.FightCamera.SetPos(0);
        }
        else
        {
            if (Owner.BattleLogic.BattleReadyLeftTime > Fix64.Zero)
            {
                FSM.ForceChangeState<CameraState_Ready>();
            }
            else
            {
                FSM.ForceChangeState<CameraState_Normal>();
            }
        }
    }
}
