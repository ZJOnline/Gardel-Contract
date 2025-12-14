using FightLogic_Hotfix.Scripts.Core.FSM;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;

public class AIState_Win : State<LogicLiveObject>
{
    private bool _isDone;

    public AIState_Win(LogicLiveObject owner) : base(owner)
    {
    }

    public override void OnEnter(object param)
    {
        base.OnEnter(param);
        if(!Owner.IsSkillExecuting)
        {
            ShowWinAnimation();
        }
    }

    public override void OnExit()
    {
        base.OnExit();
        _isDone = false;
    }

    public override void Update()
    {
        base.Update();
        if(!_isDone)
        {
            if (!Owner.IsSkillExecuting)
            {
                ShowWinAnimation();
            }
        }
    }

    private void ShowWinAnimation()
    {
        _isDone = true;
        Owner.StopPath();
        Owner.CastEvent(LogicObjectEvent.WinAnimation);
    }
}
