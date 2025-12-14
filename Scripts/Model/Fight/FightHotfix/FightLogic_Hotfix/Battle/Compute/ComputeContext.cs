using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.LogicObject.LiveObjectCtrl.Skill;
using FightLogic_Hotfix.Scripts.Skill;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;

namespace FightLogic_Hotfix.Scripts.Compute
{
    public class ComputeContext
    {
        public LogicLiveObject attacker;
        public LogicSkill logicSkill;
        public List<SkillHitInfo> hitList;
        public List<SkillResult> skillResult;
        public Dictionary<SkillEffectBase, int> hitCountDic;//某一技能效果命中单位数量

        public void Dispose()
        {
            attacker = null;
            logicSkill = null;
            hitList?.Clear();
            skillResult?.Clear();
            hitCountDic?.Clear();
        }

        public void AddHitCount(SkillEffectBase skillEffect)
        {
            if (!skillEffect.IsRecordHitCount)
                return;
            if (hitCountDic == null)
            {
                hitCountDic = new Dictionary<SkillEffectBase, int>();
            }
            if (hitCountDic.ContainsKey(skillEffect))
            {
                hitCountDic[skillEffect] += 1;
            }
            else
            {
                hitCountDic[skillEffect] = 1;
            }
        }

        public int GetHitCount(SkillEffectBase skillEffect)
        {
            if (hitCountDic == null)
                return 0;
            if (!skillEffect.IsRecordHitCount)
                return 0;
            if (hitCountDic.TryGetValue(skillEffect, out int value))
            {
                return value;
            }
            return 0;
        }
    }

    public class SkillResult
    {
        public LogicLiveObject target;
        public Fix64 finalDamage;
        public Fix64 finalCure;

        public CriticalEnum criticalEnum;
        public bool isDmgMaxHp;

        public Fix64 Suck;//吸血
    }
}
