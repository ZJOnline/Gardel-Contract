using ETHotfix;
using ETModel;
using FightLogic_Hotfix.Scripts.LogicObject;
using System;
using System.Collections.Generic;

public enum SkillTriggerListenerEnum
{
    CurHp = 1,//当前血量比在一定范围内触发
    ReduceHp = 2,//血量每减少一定百分比触发
    Attacked = 3,//被攻击时触发
    UseSkill = 4,//使用技能时触发
}

public abstract class SkillTriggerListenerBase
{
    protected SkillTrigger _trigger;
    protected List<int> _args;
    private Func<int, bool> _onTrigger;
    private Action<int> _onRevertTrigger;

    protected abstract void OnInit();
    protected abstract void OnDispose();
    public abstract LogicLiveObject GetSkillEffectTarget();

    public void Init(SkillTrigger trigger, List<int> args, Func<int, bool> onTrigger, Action<int> onRevertTrigger)
    {
        _trigger = trigger;
        _args = args;
        _onTrigger = onTrigger;
        _onRevertTrigger = onRevertTrigger;
        OnInit();
    }

    public void Dispose()
    {
        OnDispose();
        _trigger = null;
        _args = null;
        _onTrigger = null;
        _onRevertTrigger = null;
    }

    protected bool OnTrigger(int count = 1)
    {
        if (_onTrigger != null)
        {
            return _onTrigger.Invoke(count);
        }
        return false;
    }

    protected void OnRevertTrigger(int count = 1)
    {
        _onRevertTrigger?.Invoke(count);
    }


    protected LogicLiveObject Owner => _trigger.Owner;

    public static SkillTriggerListenerBase Instantiate(int type)
    {
        SkillTriggerListenerEnum listenerEnum = (SkillTriggerListenerEnum)type;
        SkillTriggerListenerBase listener = null;
        switch (listenerEnum)
        {
            case SkillTriggerListenerEnum.CurHp:
                listener = new SkillTriggerListener_CurHp();
                break;
            case SkillTriggerListenerEnum.ReduceHp:
                listener = new SkillTriggerListener_ReduceHp();
                break;
            case SkillTriggerListenerEnum.Attacked:
                listener = new SkillTriggerListener_Attacked();
                break;
            case SkillTriggerListenerEnum.UseSkill:
                listener = new SkillTriggerListener_UseSkill();
                break;
            default:
                Log.Error("配置了无法识别的触发器条件：" + type);
                break;
        }
        return listener;
    }
}
