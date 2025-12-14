using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class SkillConOddsChecker : SkillConBaseChecker
{
    private Fix64 _rate;
    public override bool IsMatch()
    {
        return _logicSkill.Caster.BattleLogic.Random.IsInRate(_rate);
    }

    protected override void OnDispose()
    {
        
    }

    protected override void OnInit(SkillConditionBase condition)
    {
        SkillConditionOdds conditionOdds = condition as SkillConditionOdds;
        _rate = (Fix64)conditionOdds.odds;
    }
}
