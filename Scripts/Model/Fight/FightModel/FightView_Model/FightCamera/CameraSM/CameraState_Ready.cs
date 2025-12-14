using FightLogic_Hotfix.Scripts.Core.FSM;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class CameraState_Ready : State<FightCameraSM>
{
    private bool _isDone;
    public CameraState_Ready(FightCameraSM owner) : base(owner)
    {
    }

    public override void OnEnter(object param)
    {
        base.OnEnter(param);
        _isDone = false;
        Owner.FightCamera.SetPos(Owner.FightCamera.ReadySrcX);
    }


    public override void Update()
    {
        base.Update();

        if (Owner.BattleLogic.BattleReadyLeftTime <= Fix64.Zero || !Owner.FightCamera.IsEnableAutoControl)
        {
            FSM.ForceChangeState<CameraState_Normal>();
        }
        else if (Owner.BattleLogic.BattleReadyLeftTime < (Fix64)2)
        {
            if (!_isDone)
            {
                _isDone = true;
                Owner.FightCamera.SmoothSetPos(Owner.FightCamera.ReadyTarX, null);
            }
        }
    }
}
