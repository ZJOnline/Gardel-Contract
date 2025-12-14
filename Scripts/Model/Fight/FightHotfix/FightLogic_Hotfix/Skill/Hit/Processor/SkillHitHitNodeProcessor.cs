using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.LogicObject.LiveObjectCtrl.Skill;
using FightLogic_Hotfix.Scripts.Skill;
using System.Collections.Generic;

public class SkillHitHitNodeProcessor : ISkillHitNodeProcessor
{
    public void Process(LogicLiveObject attacker, LogicLiveObject target, SkillHitBaseNode hitNode, LogicSkill logicSkill, List<SkillEffectInfo> skillEffectInfoList)
    {
        SkillHitHitNode node = hitNode as SkillHitHitNode;
        int index = node.abilityIndex;
        SkillEffectBase skillEffect = attacker.GetSkillEffectWithRate(logicSkill.SkillId, index);
        if (skillEffect != null)
        {
            SkillEffectInfo skillEffectInfo = new SkillEffectInfo();
            skillEffectInfo.skillEffect = skillEffect;
            skillEffectInfo.bodyEffectInfo = node.bodyEffectInfo;
            skillEffectInfoList.Add(skillEffectInfo);
        }
    }
}
