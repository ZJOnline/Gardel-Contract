using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.LogicObject.LiveObjectCtrl.Skill;
using FightLogic_Hotfix.Scripts.Skill;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using System.Collections.Generic;

public static class SkillHitNodeProcessorUtil
{
    private static Dictionary<SKILL_HIT_NODE_TYPE, ISkillHitNodeProcessor> _processorDic = new Dictionary<SKILL_HIT_NODE_TYPE, ISkillHitNodeProcessor>();
    public static void Process(LogicLiveObject attacker, LogicLiveObject target, SkillHitBaseNode hitNode, LogicSkill logicSkill, List<SkillEffectInfo> skillEffectInfoList)
    {
        lock (_processorDic)
        {
            if (!_processorDic.TryGetValue(hitNode.nodeType, out ISkillHitNodeProcessor processor))
            {
                switch (hitNode.nodeType)
                {
                    case SKILL_HIT_NODE_TYPE.Parallel:
                        processor = new SkillHitParallelNodeProcessor();
                        break;
                    case SKILL_HIT_NODE_TYPE.Random:
                        processor = new SkillHitRandomNodeProcessor();
                        break;
                    case SKILL_HIT_NODE_TYPE.Condition:
                        processor = new SkillHitConditionNodeProcessor();
                        break;
                    case SKILL_HIT_NODE_TYPE.ActionHit:
                        processor = new SkillHitHitNodeProcessor();
                        break;
                    case SKILL_HIT_NODE_TYPE.ActionNull:
                        processor = new SkillHitNullNodeProcessor();
                        break;
                    case SKILL_HIT_NODE_TYPE.ActionOtherSkillHit:
                        processor = new SkillHitOtherHitNodeProcessor();
                        break;
                }
                if (processor != null)
                {

                    _processorDic[hitNode.nodeType] = processor;
                }
            }

            processor.Process(attacker, target, hitNode, logicSkill, skillEffectInfoList);
        }
    }
}
