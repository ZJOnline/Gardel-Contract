using FightLogic_Hotfix.Scripts.Battle.Trigger.SubTrigger;
using FightLogic_Hotfix.Scripts.Data.LogicData;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System;
using System.Collections.Generic;

/// <summary>
/// 刷怪类型
/// </summary>
public enum TriggerMonsterType
{
    /// <summary>
    /// 按时间刷怪(自动位置）
    /// </summary>
    TimeAutoPos,
    /// <summary>
    /// 按战线刷怪（伏兵）
    /// </summary>
    BattleLine,
    /// <summary>
    /// 按时间刷怪（固定位置）
    /// </summary>
    TimeFixPos,
}

public class MonsterTriggerData_Base
{
    public LogicPetData petData;
}

public abstract class PVEMonsterSubTrigger_Base
{
    protected MonsterTriggerBase _trigger;
    protected List<MonsterTriggerData_Base> _enemyList = new List<MonsterTriggerData_Base>();
    private List<MonsterTriggerData_Base> _triggerList = new List<MonsterTriggerData_Base>();

    protected abstract void OnInit();
    protected abstract void OnSetTriggerParam(MonsterTriggerData_Base triggerData, List<float> data);
    protected abstract bool CanTrigger(MonsterTriggerData_Base triggerData);
    protected abstract bool AnalyzeMonsterPos(MonsterTriggerData_Base triggerData, out FixVector3 pos);
    protected abstract void OnUpdate(Fix64 deltaTime);
    protected abstract void OnDispose();
    protected virtual void OnIgnoreData(MonsterTriggerData_Base triggerData) { }

    public Action<LogicPetData, FixVector3> OnAddMonster;

    public void Init(MonsterTriggerBase trigger)
    {
        _trigger = trigger;
        _trigger.BattleLogic.EventComponent.Regist(ETModel.EventId.KillMonster, OnKillMonster);
        OnInit();
    }


    public virtual void Dispose()
    {
        OnDispose();
        _trigger.BattleLogic.EventComponent.UnRegist(ETModel.EventId.KillMonster, OnKillMonster);
        if (_enemyList != null)
        {
            _enemyList.Clear();
            _enemyList = null;
        }
        _trigger = null;
    }

    private void OnKillMonster()
    {
        if (!_trigger.HasBattleMosnter() && HasEnemy)
        {
            MonsterTriggerData_Base data = _enemyList[0] as MonsterTriggerData_Base;
            if (AddMonster(data))
            {
                _enemyList.RemoveAt(0);
            }
        }
    }

    public MonsterTriggerData_Base AddData(TriggerMonsterType type, List<float> param, LogicPetData logicPetData)
    {
        if (_enemyList == null)
        {
            _enemyList = new List<MonsterTriggerData_Base>();
        }
        MonsterTriggerData_Base triggerData = GetData(type, param, logicPetData);
        _enemyList.Add(triggerData);
        return triggerData;
    }

    public void IgnoreData(TriggerMonsterType type, List<float> param, LogicPetData logicPetData)
    {
        MonsterTriggerData_Base triggerData = GetData(type, param, logicPetData);
        OnIgnoreData(triggerData);
    }

    private MonsterTriggerData_Base GetData(TriggerMonsterType type, List<float> param, LogicPetData logicPetData)
    {
        MonsterTriggerData_Base triggerData = InstanceData(type);
        triggerData.petData = logicPetData;
        OnSetTriggerParam(triggerData, param);
        return triggerData;
    }

    public void TryTrigger()
    {
        if (_trigger.BattleLogic.IsFinish)
            return;
        if (_trigger.BattleLogic.IsOnBattlePetLimit(_trigger.BattleLogic.EnemyCamp))
            return;
        for (int i = 0, count = _enemyList.Count; i < count; i++)
        {
            MonsterTriggerData_Base data = _enemyList[i] as MonsterTriggerData_Base;
            if (CanTrigger(data))
            {
                _triggerList.Add(data);
            }
        }
        for (int i = 0, count = _triggerList.Count; i < count; i++)
        {
            if (AddMonster(_triggerList[i]))
            {
                _enemyList.Remove(_triggerList[i]);
            }
        }
        _triggerList.Clear();
    }

    private bool AddMonster(MonsterTriggerData_Base triggerData)
    {
        if (_trigger.BattleLogic.IsOnBattlePetLimit(triggerData.petData.camp))
            return false;
        if (AnalyzeMonsterPos(triggerData, out FixVector3 pos))
        {
            OnAddMonster(triggerData.petData, pos);
            return true;
        }
        return false;
    }

    public void Update(Fix64 deltaTime)
    {
        if (_enemyList != null && _enemyList.Count > 0)
        {
            OnUpdate(deltaTime);
        }
    }


    public bool HasEnemy => _enemyList != null && _enemyList.Count > 0;

    public int EnemyCount => _enemyList == null ? 0 : _enemyList.Count;

    public static PVEMonsterSubTrigger_Base InstanceTrigger(TriggerMonsterType type)
    {
        switch (type)
        {
            case TriggerMonsterType.TimeAutoPos:
                return new PVEMonsterSubTrigger_TimeAutoPos();
            case TriggerMonsterType.BattleLine:
                return new PVEMonsterSubTrigger_BattleLine();
            case TriggerMonsterType.TimeFixPos:
                return new PVEMonsterSubTrigger_TimeFixPos();
        }
        return null;
    }

    public static MonsterTriggerData_Base InstanceData(TriggerMonsterType type)
    {
        switch (type)
        {
            case TriggerMonsterType.TimeAutoPos:
                return new MonsterTriggerData_TimeAutoPos();
            case TriggerMonsterType.BattleLine:
                return new MonsterTriggerData_BattleLine();
            case TriggerMonsterType.TimeFixPos:
                return new MonsterTriggerData_TimeFixPos();
        }
        return null;
    }
}
