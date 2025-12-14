using ETModel;
using FightLogic_Hotfix.Scripts.Core.FSM;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.LogicObject.Objects.LogicLive.LiveObjectCtrl.AI.AIState;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class AIState_Idle : State<LogicLiveObject>
{
    private readonly Fix64 IDLE_DURATION = 2 * Fix64.One;
    private Fix64 _tick;
    public AIState_Idle(LogicLiveObject owner) : base(owner)
    {
    }

    public override void OnEnter(object param)
    {
        base.OnEnter(param);
        Owner.StopPath();
        _tick = IDLE_DURATION;
        Owner.BattleLogic.EventComponent.Regist(EventId.PetBorn, ChangeToInit);
    }

    public override void OnExit()
    {
        Owner.BattleLogic.EventComponent.UnRegist(EventId.PetBorn, ChangeToInit);
        base.OnExit();
    }

    public override void Update()
    {
        base.Update();
        _tick -= GameDefine.TimePerFrame;
        if (_tick <= Fix64.Zero)
        {
            ChangeToInit();
        }
    }

    private void ChangeToInit()
    {
        FSM.ForceChangeState<AIState_Init>();
    }
}
