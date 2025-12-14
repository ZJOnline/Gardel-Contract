#if UNITY_EDITOR

using FightLogic_Hotfix.Scripts.LogicObject;
using System.Collections.Generic;

public class Editor_StatisticData
{
    public int attackTimes;//攻击次数
    public int hitTimes;//命中次数
}

public class EditorStatisticBattleComponent : BattleComponentBase
{
    private Dictionary<string, Editor_StatisticData> _statisticDic;

    protected override void OnInit()
    {
        _statisticDic = new Dictionary<string, Editor_StatisticData>();
        AddListeners();
    }

    protected override void OnDispose()
    {
        _statisticDic.Clear();
        _statisticDic = null;
        RemoveListeners();
    }

    private void AddListeners()
    {
        _battleLogic.EventComponent.Regist(ETModel.EventId.StatisticAttackTimes, StatisticAttackTimes);
        _battleLogic.EventComponent.Regist(ETModel.EventId.StatisticHitTimes, StatisticHitTimes);
    }

    private void RemoveListeners()
    {
        _battleLogic.EventComponent.UnRegist(ETModel.EventId.StatisticAttackTimes, StatisticAttackTimes);
        _battleLogic.EventComponent.UnRegist(ETModel.EventId.StatisticHitTimes, StatisticHitTimes);
    }

    private void StatisticAttackTimes(object attacker)
    {
        LogicPet attackerPet = attacker as LogicPet;
        if (attackerPet == null)
            return;
        var data = GetData(attackerPet.PetIndex);
        data.attackTimes++;
    }

    private void StatisticHitTimes(object attacker)
    {
        LogicPet attackerPet = attacker as LogicPet;
        if (attackerPet == null)
            return;
        var data = GetData(attackerPet.PetIndex);
        data.hitTimes++;
    }

    public Editor_StatisticData GetData(string petIndex)
    {
        if (string.IsNullOrEmpty(petIndex))
        {
            return null;
        }
        else
        {
            if (_statisticDic.TryGetValue(petIndex, out Editor_StatisticData data))
            {
                return data;
            }
            data = new Editor_StatisticData();
            _statisticDic[petIndex] = data;
            return data;
        }
    }
}
#endif