using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public abstract class LogicSkillInteract_Base
{
    protected LogicSkillInteractCtrl _ctrl;

    public LogicSkillInteract_Base(LogicSkillInteractCtrl ctrl)
    {
        _ctrl = ctrl;
    }

    public void Dispose()
    {
        Stop();
        OnDispose();
    }

    public abstract void Stop();
    protected virtual void OnDispose() { }
    public abstract void Update(Fix64 deltaTime);

    public LogicLiveObject Owner => _ctrl.LogicLiveObject;
}
