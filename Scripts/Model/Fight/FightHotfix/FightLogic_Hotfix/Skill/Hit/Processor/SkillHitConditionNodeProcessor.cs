using System.Collections.Generic;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.LogicObject.LiveObjectCtrl.Skill;
using FightLogic_Hotfix.Scripts.Skill;

public class SkillHitConditionNodeProcessor : ISkillHitNodeProcessor
{
    public void Process(LogicLiveObject attacker, LogicLiveObject target, SkillHitBaseNode hitNode, LogicSkill logicSkill, List<SkillEffectInfo> skillEffectInfoList)
    {
        SkillHitConditionNode conditionNode = hitNode as SkillHitConditionNode;
        bool isMatch = SkillHitNodeConditionCheckUtil.Check(logicSkill, attacker, target, conditionNode.conditionList);
        SkillHitBaseNode childNode = isMatch ? conditionNode.matchNode : conditionNode.unMatchNode;
        SkillHitNodeProcessorUtil.Process(attacker, target, childNode, logicSkill, skillEffectInfoList);
    }
}
