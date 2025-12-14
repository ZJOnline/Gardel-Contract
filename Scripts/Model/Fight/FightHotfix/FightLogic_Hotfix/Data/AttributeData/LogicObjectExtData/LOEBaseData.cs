using FightLogic_Hotfix.Scripts.LogicObject;

public class LOEBaseData
{
    protected LogicLiveObject _caster;
    public void Init(LogicLiveObject caster)
    {
        _caster = caster;
    }
    public void Dispose()
    {
        _caster = null;
    }
}
