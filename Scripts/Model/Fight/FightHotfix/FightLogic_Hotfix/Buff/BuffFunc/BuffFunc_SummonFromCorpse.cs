using ETModel;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
/// <summary>
/// 从尸体处召唤
/// </summary>
public class BuffFunc_SummonFromCorpse : BuffFuncBase
{
    private int _summonCfgId;
    private TARGET_CAMP_TYPE _campMask;
    private Fix64 _range;
    protected override void OnInit()
    {
        _summonCfgId = (int)_args[1];
        _campMask = (TARGET_CAMP_TYPE)_args[2];
        _range = (Fix64)_args[3];
        _buff.Owner.BattleLogic.EventComponent.Regist(ETModel.EventId.LiveObjectDead, OnLiveObjectDead);
    }

    protected override void OnDispose()
    {
        _buff.Owner.BattleLogic.EventComponent.UnRegist(ETModel.EventId.LiveObjectDead, OnLiveObjectDead);
    }



    protected override void OnTrigger()
    {
    }

    private void OnLiveObjectDead(object param)
    {
        LogicLiveObject liveObject = param as LogicLiveObject;
        if (LogicObjectUtil.IsTargetCamp(_campMask, Owner, liveObject)
            && LogicObjectUtil.IsTargetInRange(Owner, liveObject, _range)
            && liveObject.LogicObjectType == LogicObjectType.Pet)
        {
            DoSummon(liveObject);
        }
    }

    private void DoSummon(LogicLiveObject target)
    {
        Owner.Summon(_summonCfgId, target, null);
    }
}
