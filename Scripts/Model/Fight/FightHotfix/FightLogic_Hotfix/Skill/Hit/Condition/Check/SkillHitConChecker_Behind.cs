using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.LogicObject.LiveObjectCtrl.Skill;

public class SkillHitConChecker_Behind : ISkillHitConChecker
{
    public bool Check(LogicSkill logicSkill, LogicLiveObject attacker, LogicLiveObject target, SkillHitNodeConditionBase condition)
    {
        if(target.Forward == FightLogic_Hotfix.Scripts.Data.FaceDir.Left)
        {
            return attacker.LogicPosX > target.LogicPosX;
        }
        else
        {
            return attacker.LogicPosX < target.LogicPosX;
        }
    }
}
