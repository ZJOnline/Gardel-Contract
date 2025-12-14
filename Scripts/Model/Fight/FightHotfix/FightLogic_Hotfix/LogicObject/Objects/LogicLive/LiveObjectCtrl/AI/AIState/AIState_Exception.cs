using FightLogic_Hotfix.Scripts.Core.FSM;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.LogicObject.Objects.LogicLive.LiveObjectCtrl.AI.AIState;

public class AIState_Exception : State<LogicLiveObject>
{
    public AIState_Exception(LogicLiveObject owner) : base(owner)
    {
    }

    public override void OnEnter(object param)
    {
        base.OnEnter(param);
    }

    public override void Update()
    {
        base.Update();
        if (!Owner.IsException)
        {
            FSM.ForceChangeState<AIState_Init>();
        }
    }
}
