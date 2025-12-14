using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;

public class SkillEffectParam
{
    public Fix64 dmgAddRate;//伤害加成百分比
}

/// <summary>
/// 技能效果
/// </summary>
public abstract class SkillEffectBase
{
    protected abstract void OnInit();
    protected abstract void OnDispose();
    protected abstract void OnDo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count, SkillEffectParam param = null);
    protected abstract void OnUndo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count);

    protected List<float> _args;
    private SkillEffectType _type;
    //0受击者 1攻击者
    private int _targetType;

    public void Init(List<float> args)
    {
        _args = args;
        _type = (SkillEffectType)(int)_args[0];
        _targetType = (int)_args[1];
        OnInit();
    }

    public void Do(LogicLiveObject attacker, LogicLiveObject defender, int count, SkillEffectParam param = null)
    {
        LogicLiveObject target = GetTarget(attacker, defender);
        if (target != null)
        {
            OnDo(target, attacker, defender, count, param);
        }
    }

    public void Undo(LogicLiveObject attacker, LogicLiveObject defender, int count)
    {
        LogicLiveObject target = GetTarget(attacker, defender);
        if (target != null)
        {
            OnUndo(target, attacker, defender, count);
        }
    }

    public void Dispose()
    {
        _args = null;
        OnDispose();
    }

    public LogicLiveObject GetTarget(LogicLiveObject attacker, LogicLiveObject defender)
    {
        return GetTarget(_targetType, attacker, defender);
    }

    protected static LogicLiveObject GetTarget(int targetType, LogicLiveObject attacker, LogicLiveObject defender)
    {
        LogicLiveObject target;
        switch (targetType)
        {
            case SkillEffectTargetType.Attacker:
                target = attacker;
                break;
            case SkillEffectTargetType.Defender:
                target = defender;
                break;
            default:
                return null;
        }
        if (target == null || target.IsDispose)
        {
            return null;
        }
        if(target.LogicObjectType == LogicObjectType.Player)
        {
            return attacker.LogicObjectType == LogicObjectType.Player ? target : null;
        }
        return target;
    }

    public SkillEffectType EffectType => _type;
    public int TargetType => _targetType;

    /// <summary>
    /// 是否记录此效果同时命中数
    /// </summary>
    public virtual bool IsRecordHitCount => false;
}
