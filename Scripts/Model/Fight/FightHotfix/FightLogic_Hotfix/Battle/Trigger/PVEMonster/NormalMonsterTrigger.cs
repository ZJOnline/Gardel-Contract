using FightLogic_Hotfix.Scripts.Battle.Trigger.SubTrigger;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.Data.LogicData;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System;
using System.Collections.Generic;

public class NormalMonsterTrigger : MonsterTriggerBase
{
    private Dictionary<TriggerMonsterType, PVEMonsterSubTrigger_Base> _subTriggerDic;

    protected override void InitSubTrigger()
    {
        _subTriggerDic = new Dictionary<TriggerMonsterType, PVEMonsterSubTrigger_Base>();
        foreach (TriggerMonsterType type in Enum.GetValues(typeof(TriggerMonsterType)))
        {
            var subTrigger = PVEMonsterSubTrigger_Base.InstanceTrigger(type);
            if (subTrigger != null)
            {
                subTrigger.Init(this);
                subTrigger.OnAddMonster = OnAddMonster;
                _subTriggerDic.Add(type, subTrigger);
            }
        }
    }

    public override void TryTrigger()
    {
        foreach (var subTrigger in _subTriggerDic.Values)
        {
            subTrigger.TryTrigger();
        }
    }

    protected override void InitData()
    {
        LogicPetData firstData = null;
        LogicPetData logicPetData;
        MonsterStruct monsterStruct;
        var monsterList = BattleDataConverter.GetFightMakeMonsters(_battleLogic.FightMakeConfig.id, _battleLogic.FightStartData.monsterDynamicLvl);
        bool isDeadMonster = true;
        for (var i = 0; i < monsterList.Count; i++)
        {
            monsterStruct = monsterList[i];
            TriggerMonsterType type = monsterStruct.triggerType;
            logicPetData = BattleDataConverter.GetLogicPetDataByMonsterStruct(monsterStruct, i);
            logicPetData.camp = _battleLogic.EnemyCamp;
            AdjustMonsterProperty(logicPetData, logicPetData.petIndex);

            if (logicPetData.curHp > Fix64.Zero)
            {
                isDeadMonster = false;
                _allMonsterDataList.Add(logicPetData);
                _onReadyMonsterDataList.Add(logicPetData);
                _subTriggerDic[type].AddData(type, monsterStruct.extParams, logicPetData);
            }
            else
            {
                if (isDeadMonster)
                {
                    _subTriggerDic[type].IgnoreData(type, monsterStruct.extParams, logicPetData);
                }
            }

            if (i == 0)
            {
                firstData = logicPetData;
            }
            if (logicPetData.isBoss)
            {
                _bossData = logicPetData;
                _hasBoss = true;
            }
        }
        //没有boss的话，默认第一个怪为boss
        if (!_hasBoss && firstData != null)
        {
            _bossData = firstData;
        }
    }

    /// <summary>
    /// 宠物属性修正
    /// </summary>
    /// <param name="battlePetData"></param>
    private void AdjustMonsterProperty(LogicPetData logicPetData, string petIndex)
    {
        //关卡加成
        BattleDataConverter.PropertyAdjustByConfig(logicPetData.initProValueDic, logicPetData.initProPersentDic, _battleLogic.FightMakeConfig, logicPetData.isBoss);

        //阵营加成
        var extPro = _battleLogic.GetExtendPropertyByCamp(CampEnum.Red);
        PropertyUtil.AddPetProperty(logicPetData.initProValueDic, logicPetData.initProPersentDic, extPro);

        //最终属性
        logicPetData.property = PropertyUtil.GetFinalAttribute(logicPetData.initProValueDic, logicPetData.initProPersentDic);

        //当前血量
        logicPetData.initCurHpRate = _battleLogic.GetMonsterInitHpRate(petIndex);
        logicPetData.curHp = logicPetData.property[AttributeEnum.Health] * logicPetData.initCurHpRate;
    }


    public override void OnUpdate(Fix64 deltaTime)
    {
        foreach (var subTrigger in _subTriggerDic.Values)
        {
            subTrigger.Update(deltaTime);
        }
    }

    protected override void OnDispose()
    {
        foreach (var subTrigger in _subTriggerDic.Values)
        {
            subTrigger.Dispose();
        }
        _subTriggerDic.Clear();
    }

    public override bool HasReadyMonster()
    {
        foreach (var subTrigger in _subTriggerDic.Values)
        {
            if (subTrigger.HasEnemy)
            {
                return true;
            }
        }
        return false;
    }


    protected override int LeftReadyMonsterCount
    {
        get
        {
            int count = 0;
            foreach (var subTrigger in _subTriggerDic.Values)
            {
                count += subTrigger.EnemyCount;
            }
            return count;
        }
    }
}
