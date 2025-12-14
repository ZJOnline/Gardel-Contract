using ETModel;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class SkillTargetPriorityWeightRandom : SkillTargetPriorityWeightBase
{
    protected override Fix64 OnGetWeight(LogicLiveObject attacker, LogicLiveObject target, SkillTargetPriorityBase priority)
    {
        //Fix64 random = attacker.BattleLogic.Random.Range(Fix64.Zero, Fix64.Thousand);
        return Fix64.Zero;
    }
}
