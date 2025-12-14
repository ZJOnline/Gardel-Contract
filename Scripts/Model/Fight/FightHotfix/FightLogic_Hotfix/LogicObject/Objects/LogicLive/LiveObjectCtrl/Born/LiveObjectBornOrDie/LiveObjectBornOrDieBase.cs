using FightLogic_Hotfix.Scripts.LogicObject.LogicCtrl;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class LiveObjectBornOrDieBase
{
    protected LiveObjectCtrlBase _ctrl;
    private Fix64 _tick;
    private Fix64 _beginTime;
    private Fix64 _duration;
    private bool _begin = true;
    private bool _finish = true;
    private bool _infinite = false;

    public void OnInit(LiveObjectCtrlBase ctrl)
    {
        _ctrl = ctrl;
    }

    public void OnDispose()
    {
        OnDisposeByChild();
        _begin = true;
        _finish = true;
        _infinite = false;
    }

    protected virtual void OnDisposeByChild(){}

    protected virtual void OnBegin(){}

    protected virtual void OnFinish(){}

    public virtual void OnReset(Fix64 beginTime, Fix64 duration, params object[] arg)
    {
        _tick = Fix64.Zero;
        _beginTime = beginTime;
        _duration = duration;
        _infinite = IsInfinite(duration);
        _begin = false;
        _finish = false;
    }

    public bool OnUpdate(Fix64 deltaTime)
    {
        if (Finish == false)
        {
            Tick += deltaTime;
            if (!Begin && Tick >= _beginTime)
            {
                Begin = true;
            }
            if (!_infinite && !Finish && Tick >= _beginTime + _duration)
            {
                Finish = true;
            }
        }
        return Finish;
    }

    public bool Infinite
    {
        get { return _infinite; }
    }

    public Fix64 BeginTime
    {
        get { return _beginTime; }
    }

    public Fix64 Duration
    {
        get { return _duration; }
    }

    protected virtual Fix64 Tick
    {
        get { return _tick; }
        set { _tick = value; }
    }

    public bool Begin
    {
        get { return _begin; }
        set
        {
            if (value)
            {
                OnBegin();
            }
            _begin = value;
        }
    }

    public bool Finish
    {
        get { return _finish; }
        set
        {
            if (value)
            {
                OnFinish();
            }
            _finish = value;
        }
    }

    protected virtual bool IsInfinite(Fix64 duration)
    {
        return duration < Fix64.Zero;
    }
}
