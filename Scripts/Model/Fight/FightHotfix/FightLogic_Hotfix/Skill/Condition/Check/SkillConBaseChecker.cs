using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.LogicObject.LiveObjectCtrl.Skill;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using System;

public abstract class SkillConBaseChecker
{
    protected Action _triggerAction;
    protected LogicSkill _logicSkill;
    public void Init(LogicSkill logicSkill, SkillConditionBase condition, Action triggerAction)
    {
        _logicSkill = logicSkill;
        _triggerAction = triggerAction;
        OnAddCommonListeners();
        if (_triggerAction != null)
        {
            OnAddTriggerListeners();
        }
        OnInit(condition);
    }

    public void Dispose()
    {
        OnDispose();
        OnRemoveCommonListeners();
        if (_triggerAction != null)
        {
            OnRemoveTriggerListerns();
            _triggerAction = null;
        }
        _logicSkill = null;
    }

    protected void Trigger()
    {
        if (_triggerAction != null && IsMatch())
        {
            _triggerAction.Invoke();
        }
    }

    /// <summary>
    /// 是否达到条件
    /// </summary>
    /// <returns></returns>
    public abstract bool IsMatch();
    protected abstract void OnInit(SkillConditionBase condition);
    protected abstract void OnDispose();
    protected virtual void OnAddCommonListeners() { }
    protected virtual void OnRemoveCommonListeners() { }
    protected virtual void OnAddTriggerListeners() { }
    protected virtual void OnRemoveTriggerListerns() { }

    public LogicLiveObject Caster => _logicSkill.Caster;


    public static SkillConBaseChecker InstanceChecker(LogicSkill logicSkill, SkillConditionBase condition, Action triggerAction)
    {
        SkillConBaseChecker checker = null;
        var conditionType = condition.conditionType;
        switch (conditionType)
        {
            case SKILL_CONDITION_TYPE.None:
                checker = new SkillConNoneChecker();
                break;
            case SKILL_CONDITION_TYPE.And:
                checker = new SkillConAndChecker();
                break;
            case SKILL_CONDITION_TYPE.Or:
                checker = new SkillConOrChecker();
                break;
            case SKILL_CONDITION_TYPE.Odds:
                checker = new SkillConOddsChecker();
                break;
            case SKILL_CONDITION_TYPE.CurHp:
                checker = new SkillConCurHpChecker();
                break;
            case SKILL_CONDITION_TYPE.ReserveBullet:
                checker = new SkillConReserveBullectChecker();
                break;
            case SKILL_CONDITION_TYPE.EnemyNum:
                checker = new SkillConEnemyNumChecker();
                break;
        }
        checker.Init(logicSkill, condition, triggerAction);
        return checker;
    }
}
