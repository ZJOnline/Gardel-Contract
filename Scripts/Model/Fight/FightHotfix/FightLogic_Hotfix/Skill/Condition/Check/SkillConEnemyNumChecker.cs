public class SkillConEnemyNumChecker : SkillConBaseChecker
{
    private SkillConditionEnemyNum _conditionEnemyNum;
    public override bool IsMatch()
    {
        var selfCamp = _logicSkill.Caster.Camp;
        var battleLogic = _logicSkill.Caster.BattleLogic;
        var enemyCamp = battleLogic.GetEnemyCamp(selfCamp);
        var enemyNum = _logicSkill.Caster.BattleLogic.GetOnBattlePetNum(enemyCamp);
        return FightFormula.CompareByOp(enemyNum, _conditionEnemyNum.num, _conditionEnemyNum.compareOp);
    }

    protected override void OnDispose()
    {
        _conditionEnemyNum = null;
    }

    protected override void OnInit(SkillConditionBase condition)
    {
        _conditionEnemyNum = condition as SkillConditionEnemyNum;
    }
}
