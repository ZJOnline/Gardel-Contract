using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;

public abstract class BuffFuncBase
{
    protected abstract void OnInit();
    protected abstract void OnDispose();
    protected abstract void OnTrigger();

    protected List<float> _args;
    private int _times;
    private int _curTimes;
    protected int _type;
    protected BuffBase _buff;
    public void Init(BuffBase buff, List<float> args, int times)
    {
        _buff = buff;
        _args = args;
        _type = (int)_args[0];
        _times = times;
        OnInit();
    }

    public void Dispose()
    {
        OnDispose();
        _buff = null;
        _curTimes = 0;
    }

    public virtual void OnUpdate(Fix64 deltaTime) { }

    protected bool TryTrigger()
    {
        if (_times == 0 || _curTimes < _times)
        {
            _curTimes++;
            OnTrigger();
            return true;
        }
        return false;
    }

    public List<float> Args => _args;
    public int BuffFuncType => _type;
    protected LogicLiveObject Owner => _buff.Owner;
    protected LogicLiveObject BuffAttacker => _buff.Attacker;
}
