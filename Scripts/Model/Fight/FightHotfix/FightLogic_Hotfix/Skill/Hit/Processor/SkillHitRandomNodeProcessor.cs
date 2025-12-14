using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.LogicObject.LiveObjectCtrl.Skill;
using FightLogic_Hotfix.Scripts.Skill;
using System.Collections.Generic;

public class SkillHitRandomNodeProcessor : ISkillHitNodeProcessor
{
    public void Process(LogicLiveObject attacker, LogicLiveObject target, SkillHitBaseNode hitNode, LogicSkill logicSkill, List<SkillEffectInfo> skillEffectInfoList)
    {
        SkillHitRandomNode randomNode = hitNode as SkillHitRandomNode;
        int randomIndex = attacker.BattleLogic.Random.WeightRandom(randomNode.weightList);
        var selectNode = randomNode.GetChild<SkillHitBaseNode>(randomIndex);
        SkillHitNodeProcessorUtil.Process(attacker, target, selectNode, logicSkill, skillEffectInfoList);
    }
}
