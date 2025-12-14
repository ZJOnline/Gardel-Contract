using System.Collections.Generic;

public abstract class ShieldEffect_Base
{
    protected LogicShield _logicShield;
    protected List<float> _args;

    protected abstract void OnInit();
    protected abstract void OnDispose();
    protected abstract void OnDo();
    public void Init(LogicShield logicShield, List<float> args)
    {
        _logicShield = logicShield;
        _args = args;
        OnInit();
    }

    public void Dispose()
    {
        OnDispose();
        _logicShield = null;
        _args = null;
    }

    public void Do()
    {
        OnDo();
    }
}
