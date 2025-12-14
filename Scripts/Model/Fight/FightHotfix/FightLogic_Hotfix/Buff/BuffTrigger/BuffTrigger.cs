using ETHotfix;
using ETModel;
using Excel;
using FightLogic_Hotfix.Scripts.Battle;
using FightLogic_Hotfix.Scripts.Compute;
using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;

public class BuffTriggerContext
{
    /// <summary>
    /// 正在攻击buff拥有者的单位
    /// </summary>
    public LogicLiveObject attacker;
    /// <summary>
    /// buff拥有者正在攻击的单位
    /// </summary>
    public LogicLiveObject attackTarget;
    /// <summary>
    /// 当前上场的宠物
    /// </summary>
    public LogicPet onBattlePet;
    /// <summary>
    /// buff拥有者作为受击者被伤害值
    /// </summary>
    public Fix64 beDamagedValue;
    /// <summary>
    /// buff拥有者作为攻击者伤害值
    /// </summary>
    public Fix64 damageValue;
    /// <summary>
    /// buff拥有者作为受击者被治疗值
    /// </summary>
    public Fix64 beCuredValue;
    /// <summary>
    /// buff拥有者作为释放者治疗值
    /// </summary>
    public Fix64 cureValue;
    /// <summary>
    /// 技能命中上下文
    /// </summary>
    public ComputeContext computeContext;
}

public class BuffTrigger
{
    private BuffBase _buffBase;
    private BuffConfig _buffConfig;
    private BuffTriggerConfig _triggerConfig;
    private BuffTriggerContext _context;
    private BuffTriggerTime_Base _triggerTime;
    private List<BuffTriggerCondition_Base> _conditionList;
    private List<BuffTriggerFunc_Base> _funcList;
    private Fix64 _lastDoFuncTime = -Fix64.Thousand; //上一次触发效果时间
    private int _curDoFuncTimes = 0;//已触发效果次数

    public Fix64 LastDoFuncTime => _lastDoFuncTime;
    public int CurDoFuncTimes => _curDoFuncTimes;
    public BuffTriggerConfig Config => _triggerConfig;
    public BuffBase Buff => _buffBase;

    public BuffTrigger(BuffBase buffBase, BuffTriggerConfig triggerConfig)
    {
        _buffBase = buffBase;
        _buffConfig = buffBase.Config;
        _triggerConfig = triggerConfig;
        _context = new BuffTriggerContext();

        InitTriggerCondition();
        InitTriggerFunc();
        InitTriggerTime();
    }

    public void Dispose()
    {
        DisposeTriggerTime();
        DisposeTriggerCondition();
        DisposeTriggerFunc();
        _buffBase = null;
        _buffConfig = null;
        _triggerConfig = null;
        _context = null;
    }

    private void InitTriggerTime()
    {
        _triggerTime = BuffTriggerManager.Instance.ObtainTime(_triggerConfig.triggertime, _context, _buffBase, this, TryTrigger);
    }

    private void InitTriggerCondition()
    {
        _conditionList = BuffTriggerManager.Instance.ObtainConditionList(_triggerConfig.triggercondition, _context, _buffBase, this);
    }

    private void InitTriggerFunc()
    {
        _funcList = BuffTriggerManager.Instance.ObtainFuncList(_triggerConfig.triggerfunc, _context, _buffBase, this);
    }

    private void DisposeTriggerTime()
    {
        if (_triggerTime != null)
        {
            BuffTriggerManager.Instance.FreeTime(_triggerTime);
            _triggerTime = null;
        }
    }

    private void DisposeTriggerCondition()
    {
        if (_conditionList != null)
        {
            BuffTriggerManager.Instance.FreeConditionList(_conditionList);
            _conditionList = null;
        }
    }

    private void DisposeTriggerFunc()
    {
        if (_funcList != null)
        {
            BuffTriggerManager.Instance.FreeFuncList(_funcList);
            _funcList = null;
        }
    }



    private void TryTrigger()
    {
        if (CheckCondition())
        {
            DoFunc();
        }
    }

    private bool CheckCondition()
    {
        for (var i = 0; i < _conditionList.Count; i++)
        {
            if (!_conditionList[i].OnCheck())
            {
                return false;
            }
        }
        return true;
    }

    private void ResetCondition()
    {
        for (var i = 0; i < _conditionList.Count; i++)
        {
            _conditionList[i].Reset();
        }
    }

    private void DoFunc()
    {
        _lastDoFuncTime = _buffBase.Owner.BattleLogic.BattleTime;
        _curDoFuncTimes++;
        ResetCondition();
        _buffBase.Owner.CastEvent(LogicObjectEvent.BodyEffect, Config.funcfxid);
        for (var i = 0; i < _funcList.Count; i++)
        {
            _funcList[i].Do();
        }
    }

    public LogicLiveObject GetLiveObjectByType(int type)
    {
        LogicLiveObject target = null;
        if (type < 1000)
        {
            switch (type)
            {
                //buff拥有者
                case 0:
                    target = _buffBase.Owner;
                    break;
                //buff释放者
                case 1:
                    target = _buffBase.Attacker;
                    break;
                //正在攻击buff拥有者的宠物
                case 2:
                    target = _context.attacker;
                    break;
                //buff拥有者正在攻击的宠物
                case 3:
                    target = _context.attackTarget;
                    break;
                //当前上场的宠物
                case 4:
                    target = _context.onBattlePet;
                    break;
                //buff拥有者的召唤者
                case 5:
                    if (_buffBase.Owner is LogicSummon logicSummon)
                    {
                        target = logicSummon.Caster;
                    }
                    break;
                //buff拥有者的召唤物
                case 6:
                    var summonList = _buffBase.Owner.GetSummonList();
                    if (summonList != null && summonList.Count > 0)
                    {
                        target = summonList[0];
                    }
                    break;
                //技能命中的第一个目标
                case 101:
                    target = _context.computeContext.skillResult[0].target;
                    break;
            }
            if (target == null)
            {
                Log.Error($"技能触发器目标身份配置错误。BuffId：{_buffBase.BuffConfigId}，TriggerId：{_triggerConfig.triggerid}，目标身份：{type}");
            }
        }
        else
        {
            target = GetTargetByConfig(type);
        }
        return target;
    }

    public List<LogicLiveObject> GetLiveObjectListByType(int type)
    {
        List<LogicLiveObject> targetList = null;
        if (type < 1000)
        {
            switch (type)
            {
                //buff拥有者
                case 0:
                    targetList = new List<LogicLiveObject>() { _buffBase.Owner };
                    break;
                //buff释放者
                case 1:
                    targetList = new List<LogicLiveObject>() { _buffBase.Attacker };
                    break;
                //正在攻击buff拥有者的宠物
                case 2:
                    targetList = new List<LogicLiveObject>() { _context.attacker };
                    break;
                //buff拥有者正在攻击的宠物
                case 3:
                    targetList = new List<LogicLiveObject>() { _context.attackTarget };
                    break;
                //当前上场的宠物
                case 4:
                    targetList = new List<LogicLiveObject>() { _context.onBattlePet };
                    break;
                //buff拥有者的召唤者
                case 5:
                    if (_buffBase.Owner is LogicSummon logicSummon)
                    {
                        targetList = new List<LogicLiveObject>() { logicSummon.Caster };
                    }
                    break;
                //buff拥有者的召唤物
                case 6:
                    var summonList = _buffBase.Owner.GetSummonList();
                    targetList = new List<LogicLiveObject>();
                    if (summonList != null)
                    {
                        targetList.AddRange(summonList);
                    }
                    break;
                //技能命中的目标列表
                case 101:
                    targetList = new List<LogicLiveObject>();
                    List<SkillResult> resultList = _context.computeContext.skillResult;
                    for (var i = 0; i < resultList.Count; i++)
                    {
                        targetList.Add(resultList[i].target);
                    }
                    break;
            }
            if (targetList == null)
            {
                Log.Error($"技能触发器目标身份配置错误。BuffId：{_buffBase.BuffConfigId}，触发时机：{_triggerTime.TimeType}，目标身份列表：{type}");
            }
        }
        else
        {
            targetList = GetTargetsByConfig(type);
        }
        return targetList;
    }

    public bool HasLiveObjectByType(int type, List<LogicLiveObject> list)
    {
        if (type < 1000)
        {
            var target = GetLiveObjectByType(type);
            if (target == null)
                return false;
            for (var i = 0; i < list.Count; i++)
            {
                return target.Gid == list[i].Gid;
            }
        }
        else
        {
            BuffTriggerTarget targetConfig = LogicConfigManager.Instance.GetExcelData<BuffTriggerTarget>()["id"][type];
            var filtList = BuffTriggerTargetCondition.FiltByCondition(this, list, targetConfig.condition);
            return filtList.Count > 0;
        }
        return false;
    }

    private LogicLiveObject GetTargetByConfig(int configId)
    {
        var list = GetTargetsByConfig(configId);
        if (list.Count > 0)
        {
            return list[0];
        }
        return null;
    }

    private List<LogicLiveObject> GetTargetsByConfig(int configId)
    {
        var list = _buffBase.Owner.BattleLogic.AllLiveObjects.ToList();
        BuffTriggerTarget targetConfig = LogicConfigManager.Instance.GetExcelData<BuffTriggerTarget>()["id"][configId];
        list = BuffTriggerTargetCondition.FiltByCondition(this, list, targetConfig.condition);
        list = BuffTriggerTargetPriority.SortByPriority(this, list, targetConfig.priority);
        return list;
    }
}
