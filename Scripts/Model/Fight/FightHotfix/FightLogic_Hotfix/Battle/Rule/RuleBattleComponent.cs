using FightLogic_Hotfix.Scripts.Battle;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public enum BattleRuleEnum
{
    Normal, //普通战斗
    ActivityBoss,   //活动boss战斗
}

public class RuleBattleComponent : BattleComponentBase
{
    private BattleRuleEnum _ruleType;
    private BattleRuleBase _rule;

    protected override void OnDispose()
    {
        DisposeRule();
    }

    public void SetData(BattleRuleEnum ruleType)
    {
        _ruleType = ruleType;
        InitRule();
    }

    private void InitRule()
    {
        switch (_ruleType)
        {
            case BattleRuleEnum.ActivityBoss:
                _rule = new BattleRuleActivityBoss();
                break;
        }
        _rule?.Init(_battleLogic);
    }

    private void DisposeRule()
    {
        _rule?.Dispose();
        _rule = null;
    }


    public BattleRuleEnum RuleType => _ruleType;

    public Fix64 ActivityBossTotalDmg
    {
        get
        {
            if (_rule != null && _rule is BattleRuleActivityBoss activityBossRule)
            {
                return activityBossRule.TotalDamage;
            }
            return Fix64.Zero;
        }
    }
}
