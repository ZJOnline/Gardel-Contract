using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.LogicObject.LiveObjectCtrl.Skill;
using FightLogic_Hotfix.Scripts.Skill;
using System.Collections.Generic;

public interface ISkillHitNodeProcessor
{
    void Process(LogicLiveObject attacker, LogicLiveObject target, SkillHitBaseNode hitNode, LogicSkill logicSkill, List<SkillEffectInfo> skillEffectInfoList);
}
