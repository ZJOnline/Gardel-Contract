using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class SkillTargetPriorityWeightConcentrated : SkillTargetPriorityWeightBase
{
    protected override Fix64 OnGetWeight(LogicLiveObject attacker, LogicLiveObject target, SkillTargetPriorityBase priority)
    {
        SkillTargetPriorityConcentrated priorityConcentrated = priority as SkillTargetPriorityConcentrated;
        Fix64 range = (Fix64)priorityConcentrated.range;
        var list = attacker.BattleLogic.LogicObjectManager.GetLiveListInCircle(target.LogicPos, range, attacker.Gid, attacker.Camp, TARGET_CAMP_TYPE.All, true);
        int listCount = list.Count;
        if (listCount == 0)
            return Fix64.Zero;
        if (priorityConcentrated.targetConditions.Count == 0)
            return -(Fix64)listCount;
        var filtList = SkillTargetConditionCheckUtil.Filt(attacker, list, priorityConcentrated.targetConditions);
        return -(Fix64)filtList.Count;
    }
}
