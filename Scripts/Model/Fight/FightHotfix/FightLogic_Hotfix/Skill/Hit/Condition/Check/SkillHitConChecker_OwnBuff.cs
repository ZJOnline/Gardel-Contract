using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.LogicObject.LiveObjectCtrl.Skill;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;

public class SkillHitConChecker_OwnBuff : ISkillHitConChecker
{
    public bool Check(LogicSkill logicSkill, LogicLiveObject attacker, LogicLiveObject target, SkillHitNodeConditionBase condition)
    {
        SkillHitNodeCondition_OwnBuff conditionBuff = condition as SkillHitNodeCondition_OwnBuff;
        if (conditionBuff.buffList == null || conditionBuff.buffList.Count == 0)
            return true;
        for (var i = 0; i < conditionBuff.buffList.Count; i++)
        {
            LogicLiveObject liveObject = conditionBuff.side == SkillSideEnum.Defender ? target : attacker;
            if (liveObject.HasBuff(conditionBuff.buffList[i]))
            {
                return true;
            }
        }
        return false;
    }
}
