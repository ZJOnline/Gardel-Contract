using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.LogicObject.LiveObjectCtrl.Skill;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;

public class SkillHitConChecker_OwnSpecialState : ISkillHitConChecker
{
    public bool Check(LogicSkill logicSkill, LogicLiveObject attacker, LogicLiveObject target, SkillHitNodeConditionBase condition)
    {
        SkillHitNodeCondition_OwnSpecialState conditionState = condition as SkillHitNodeCondition_OwnSpecialState;
        if (conditionState.stateList == null || conditionState.stateList.Count == 0)
            return true;
        for (var i = 0; i < conditionState.stateList.Count; i++)
        {
            LogicLiveObject liveObject = conditionState.side == SkillSideEnum.Defender ? target : attacker;
            if (liveObject.HasSpecialState(conditionState.stateList[i]))
            {
                return true;
            }
        }
        return false;
    }
}
