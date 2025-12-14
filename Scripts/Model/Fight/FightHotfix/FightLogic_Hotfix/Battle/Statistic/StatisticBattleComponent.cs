using ETModel;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.Data.LogicData;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;

public class C_StatisticData
{
    public Fix64 damage;
    public Fix64 damaged;
    public Fix64 cure;
    public Fix64 cured;
}

//public class PetStatisticData
//{
//    public StatisticData statisticData;
//    public LogicPetData petData;
//}

//public class PlayerStatisticData
//{
//    public List<PetStatisticData> dataList;
//    public C_PlayerBaseInfo playerInfo;
//}

//public class BattleStatisticData
//{
//    public long battleId;
//    public int fightMakeId;
//    public List<PlayerStatisticData> playerList;
//    public BattleResultEnum result;
//    public string battleName;
//}

public class StatisticBattleComponent : BattleComponentBase
{
    private Dictionary<string, C_StatisticData> _statisticDic;

    protected override void OnInit()
    {
        _statisticDic = new Dictionary<string, C_StatisticData>();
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
        _battleLogic.EventComponent.Regist(ETModel.EventId.StatisticDamage, StatisticDamage);
        _battleLogic.EventComponent.Regist(ETModel.EventId.StatisticCure, StatisticCure);
    }

    private void RemoveListeners()
    {
        _battleLogic.EventComponent.UnRegist(ETModel.EventId.StatisticDamage, StatisticDamage);
        _battleLogic.EventComponent.UnRegist(ETModel.EventId.StatisticCure, StatisticCure);
    }


    private void StatisticDamage(object attacker, object defender, object damage)
    {
        Fix64 damageValue = (Fix64)damage;
        LogicPet attackerPet = GetTarget(attacker as LogicLiveObject);
        LogicPet defenderPet = GetTarget(defender as LogicLiveObject);
        if (attackerPet != null && defenderPet != null)
        {
            C_StatisticData attackerData = GetData(attackerPet.PetIndex);
            C_StatisticData defenderData = GetData(defenderPet.PetIndex);

            if (attackerData != null) attackerData.damage += damageValue;
            if (defenderData != null) defenderData.damaged += damageValue;
        }
    }

    private void StatisticCure(object attacker, object defender, object cure)
    {
        Fix64 cureValue = (Fix64)cure;
        LogicPet attackerPet = GetTarget(attacker as LogicLiveObject);
        LogicPet defenderPet = GetTarget(defender as LogicLiveObject);
        if (attackerPet != null && defenderPet != null)
        {
            C_StatisticData attackerData = GetData(attackerPet.PetIndex);
            C_StatisticData defenderData = GetData(defenderPet.PetIndex);

            if (attackerData != null) attackerData.cure += cureValue;
            if (defenderData != null) defenderData.cured += cureValue;
        }
    }

    private LogicPet GetTarget(LogicLiveObject liveObject)
    {
        LogicPet target = null;
        switch (liveObject.LogicObjectType)
        {
            case LogicObjectType.Pet:
                target = liveObject as LogicPet;
                break;
            case LogicObjectType.Summon:
                target = (liveObject as LogicSummon).Caster as LogicPet;
                break;
        }
        return target;
    }

    public C_StatisticData GetData(string petIndex)
    {
        if (string.IsNullOrEmpty(petIndex))
        {
            return null;
        }
        else
        {
            if (_statisticDic.TryGetValue(petIndex, out C_StatisticData data))
            {
                return data;
            }
            data = new C_StatisticData();
            _statisticDic[petIndex] = data;
            return data;
        }

    }


    public Dictionary<string, C_StatisticData> StatisticDatas => _statisticDic;
}
