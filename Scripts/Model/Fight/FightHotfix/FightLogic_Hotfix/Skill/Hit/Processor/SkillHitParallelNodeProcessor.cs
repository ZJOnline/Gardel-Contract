using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.LogicObject.LiveObjectCtrl.Skill;
using FightLogic_Hotfix.Scripts.Skill;
using System.Collections.Generic;

public class SkillHitParallelNodeProcessor : ISkillHitNodeProcessor
{
    public void Process(LogicLiveObject attacker, LogicLiveObject target, SkillHitBaseNode hitNode, LogicSkill logicSkill, List<SkillEffectInfo> skillEffectInfoList)
    {
        SkillHitParallelNode parallelNode = hitNode as SkillHitParallelNode;
        SkillHitBaseNode childNode;
        for (int i = 0, count = parallelNode.GetChildrenCount(); i < count; i++)
        {
            childNode = parallelNode.GetChild<SkillHitBaseNode>(i);
            SkillHitNodeProcessorUtil.Process(attacker, target, childNode, logicSkill, skillEffectInfoList);
        }
    }
}
