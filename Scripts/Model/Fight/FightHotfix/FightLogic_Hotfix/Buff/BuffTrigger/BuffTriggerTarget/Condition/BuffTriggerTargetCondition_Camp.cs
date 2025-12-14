using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;

public class BuffTriggerTargetCondition_Camp : BuffTriggerTargetCondition_Base
{
    private int _compareTargetType;
    private TARGET_CAMP_TYPE _targetCamp;
    protected override void OnInit()
    {
        _compareTargetType = _args[1];
        _targetCamp = (TARGET_CAMP_TYPE)_args[2];
    }

    public override bool Check(LogicLiveObject liveObject)
    {
        LogicLiveObject compareLiveObject = _buffTrigger.GetLiveObjectByType(_compareTargetType);
        if (compareLiveObject == null)
            return false;
        bool isTargetCamp = LogicObjectUtil.IsTargetCamp(_targetCamp, compareLiveObject.Gid, compareLiveObject.Camp, liveObject.Gid, liveObject.Camp);
        return isTargetCamp;
    }
}
