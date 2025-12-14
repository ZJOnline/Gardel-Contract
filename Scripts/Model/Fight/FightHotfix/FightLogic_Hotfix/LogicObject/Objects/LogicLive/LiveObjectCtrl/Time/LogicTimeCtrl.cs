using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.LogicObject.LogicCtrl;
using FightLogic_Model.Scripts.Core.Math;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class LogicTimeCtrl : LiveObjectCtrlBase
{
    private OutterLogicTimeSpace _timeSpace = new OutterLogicTimeSpace();
    private DictList<LogicTimeSpaceEnum, Fix64> _durationDict = new DictList<LogicTimeSpaceEnum, Fix64>();

    public ILogicTimeSpace TimeSpace { get { return _timeSpace; } }
    public LogicTimeCtrl(LogicLiveObject logicObject) : base(logicObject)
    {
    }

    protected override void OnDispose()
    {
        _timeSpace.Dispose();
        _durationDict.Clear();
    }

    protected override void OnUpdate(Fix64 deltaTime)
    {
        for (var i = _durationDict.Count - 1; i >= 0; i--)
        {
            var type = _durationDict.GetKeyByIndex(i);
            var duration = _durationDict.GetValueByIndex(i);
            duration -= deltaTime;
            if (duration <= Fix64.Zero)
            {
                _timeSpace.SetInnerTimeScale(type, Fix64.One);
            }
        }
    }

    public void SetTimeScale(LogicTimeSpaceEnum type, Fix64 timeScale, Fix64 duration)
    {
        _timeSpace.SetInnerTimeScale(type, timeScale);
        _durationDict[type] = duration;
    }
}
