using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;

public class MonsterTriggerData_TimeFixPos : MonsterTriggerData_Base
{
    public Fix64 triggerTime;
    public FixVector3 pos;
}

public class PVEMonsterSubTrigger_TimeFixPos : PVEMonsterSubTrigger_Base
{
    private Fix64 _totalTime;
    private Fix64 _tick;
    private readonly Fix64 TRIGGER_STEP = Fix64.One;


    protected override void OnInit()
    {
        _totalTime = Fix64.Zero;
        _tick = Fix64.Zero;
    }

    protected override void OnDispose()
    {
    }

    protected override void OnUpdate(Fix64 deltaTime)
    {
        _totalTime += deltaTime;
        _tick += deltaTime;
        if (_tick >= TRIGGER_STEP)
        {
            _tick = Fix64.Zero;
            TryTrigger();
        }
    }

    protected override void OnSetTriggerParam(MonsterTriggerData_Base triggerData, List<float> data)
    {
        MonsterTriggerData_TimeFixPos monsterData = triggerData as MonsterTriggerData_TimeFixPos;
        monsterData.triggerTime = (Fix64)data[0];
        monsterData.pos = new FixVector3((Fix64)data[1], Fix64.Zero, (Fix64)data[2]);
    }

    protected override void OnIgnoreData(MonsterTriggerData_Base triggerData)
    {
        base.OnIgnoreData(triggerData);
        MonsterTriggerData_TimeFixPos data = triggerData as MonsterTriggerData_TimeFixPos;
        _totalTime = Fix64.Max(_totalTime, data.triggerTime);
    }

    protected override bool CanTrigger(MonsterTriggerData_Base triggerData)
    {
        MonsterTriggerData_TimeFixPos monsterData = triggerData as MonsterTriggerData_TimeFixPos;
        return _totalTime >= monsterData.triggerTime;
    }

    protected override bool AnalyzeMonsterPos(MonsterTriggerData_Base triggerData, out FixVector3 pos)
    {
        MonsterTriggerData_TimeFixPos monsterData = triggerData as MonsterTriggerData_TimeFixPos;
        pos = monsterData.pos;
        return true;
    }

}
