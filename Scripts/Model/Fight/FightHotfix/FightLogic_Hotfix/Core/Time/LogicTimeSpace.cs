using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;

public enum LogicTimeSpaceEnum
{
    BornSkill,
}

public delegate void LogicTimeScaleChangeDelegate(Fix64 @new, Fix64 @old);

public interface ILogicTimeSpace
{
    Fix64 TimeScale { get; }
    event LogicTimeScaleChangeDelegate TimeScaleChange;
    void Dispose();
}

public class InnerLogicTimeSpace : ILogicTimeSpace
{
    private Fix64 _timeScale = Fix64.One;
    private List<LogicTimeScaleChangeDelegate> _timeScaleCallbacks = new List<LogicTimeScaleChangeDelegate>();
    public Fix64 TimeScale
    {
        get { return _timeScale; }
        set
        {
            if (value != _timeScale)
            {
                var oldValue = _timeScale;
                _timeScale = value;
                OnTimeScaleChange(_timeScale, oldValue);
            }
        }
    }

    public event LogicTimeScaleChangeDelegate TimeScaleChange
    {
        add { _timeScaleCallbacks.Add(value); }
        remove { _timeScaleCallbacks.Remove(value); }
    }

    private void OnTimeScaleChange(Fix64 @new, Fix64 @old)
    {
        for (int i = 0; i < _timeScaleCallbacks.Count; i++)
        {
            _timeScaleCallbacks[i](@new, @old);
        }
    }

    public void Dispose()
    {
        _timeScale = Fix64.One;
        _timeScaleCallbacks.Clear();
    }
}


public class OutterLogicTimeSpace : ILogicTimeSpace
{
    private Dictionary<LogicTimeSpaceEnum, ILogicTimeSpace> _timeSpaceDic = new Dictionary<LogicTimeSpaceEnum, ILogicTimeSpace>();
    private Fix64 _timeScale = Fix64.One;

    private List<LogicTimeScaleChangeDelegate> _timeScaleCallbacks = new List<LogicTimeScaleChangeDelegate>();

    public void AddTimeSpace(LogicTimeSpaceEnum type)
    {
        if (!_timeSpaceDic.ContainsKey(type))
        {
            InnerLogicTimeSpace timeSpace = new InnerLogicTimeSpace();
            OnAddTimeSpace(type, timeSpace);
        }
    }

    public void AddTimeSpace(LogicTimeSpaceEnum type, ILogicTimeSpace timeSpace)
    {
        if (!_timeSpaceDic.ContainsKey(type))
        {
            OnAddTimeSpace(type, timeSpace);
        }
    }

    public void SetInnerTimeScale(LogicTimeSpaceEnum type, Fix64 scale)
    {
        if (!_timeSpaceDic.TryGetValue(type, out ILogicTimeSpace timeSpace))
        {
            timeSpace = new InnerLogicTimeSpace();
            timeSpace.TimeScaleChange += OnInnerTimeScaleChange;
            _timeSpaceDic[type] = timeSpace;
        }
        if (timeSpace is InnerLogicTimeSpace innerTimeSpace)
        {
            innerTimeSpace.TimeScale = scale;
        }
    }

    private void OnAddTimeSpace(LogicTimeSpaceEnum type, ILogicTimeSpace timeSpace)
    {
        timeSpace.TimeScaleChange += OnInnerTimeScaleChange;
        _timeSpaceDic[type] = timeSpace;
        RefreshTimeScale();
    }

    private void RefreshTimeScale()
    {
        var oldTimeScale = _timeScale;
        _timeScale = Fix64.One;
        foreach (var inner in _timeSpaceDic.Values)
        {
            _timeScale *= inner.TimeScale;
        }
        OnTimeScaleChange(_timeScale, oldTimeScale);
    }

    private void OnInnerTimeScaleChange(Fix64 @new, Fix64 @old)
    {
        RefreshTimeScale();
    }

    private void OnTimeScaleChange(Fix64 @new, Fix64 @old)
    {
        for (int i = 0; i < _timeScaleCallbacks.Count; i++)
        {
            _timeScaleCallbacks[i](@new, @old);
        }
    }

    public event LogicTimeScaleChangeDelegate TimeScaleChange
    {
        add { _timeScaleCallbacks.Add(value); }
        remove { _timeScaleCallbacks.Remove(value); }
    }

    public Fix64 TimeScale => _timeScale;


    public void Dispose()
    {
        _timeScale = Fix64.One;
        foreach (var inner in _timeSpaceDic.Values)
        {
            inner.Dispose();
        }
        _timeSpaceDic.Clear();
        _timeScaleCallbacks.Clear();
    }
}