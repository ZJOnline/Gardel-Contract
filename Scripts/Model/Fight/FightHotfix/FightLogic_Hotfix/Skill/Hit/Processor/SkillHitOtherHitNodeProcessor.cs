using System.Collections.Generic;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.LogicObject.LiveObjectCtrl.Skill;
using FightLogic_Hotfix.Scripts.Skill;

public class SkillHitOtherHitNodeProcessor : ISkillHitNodeProcessor
{
    public void Process(LogicLiveObject attacker, LogicLiveObject target, SkillHitBaseNode hitNode, LogicSkill logicSkill, List<SkillEffectInfo> skillEffectInfoList)
    {
        SkillHitOtherHitNode node = hitNode as SkillHitOtherHitNode;
        int index = node.abilityIndex;
        SkillEffectBase skillEffect = attacker.GetSkillEffectWithRate(node.skillId, index);
        if (skillEffect != null)
        {
            SkillEffectInfo skillEffectInfo = new SkillEffectInfo();
            skillEffectInfo.skillEffect = skillEffect;
            skillEffectInfo.bodyEffectInfo = node.bodyEffectInfo;
            skillEffectInfoList.Add(skillEffectInfo);
        }
    }
}
