public abstract class LiveUnitSkillInteract_Base
{
    protected LiveUnitSkillInteractCtrl _ctrl;

    public LiveUnitSkillInteract_Base(LiveUnitSkillInteractCtrl ctrl)
    {
        _ctrl = ctrl;
    }

    public abstract void OnDispose();
    public abstract void OnUpdate(float deltaTime);

    public UnitLive Owner => _ctrl.UnitLive;
}
