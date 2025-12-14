using ETModel;
using Excel;
using FightLogic_Hotfix.Scripts.Battle.Trigger.SubTrigger;
using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.Data.LogicData;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;

public class VirtualFightMonsterTrigger : MonsterTriggerBase
{
    private Dictionary<CampEnum, PVEMonsterSubTrigger_Base> _subTriggerDic;
    public override void TryTrigger()
    {
        foreach (var subTrigger in _subTriggerDic.Values)
        {
            subTrigger.TryTrigger();
        }
    }
    protected override void InitSubTrigger()
    {
        _subTriggerDic = new Dictionary<CampEnum, PVEMonsterSubTrigger_Base>();
        AddSubTrigger(CampEnum.Blue);
        AddSubTrigger(CampEnum.Red);
    }

    private void AddSubTrigger(CampEnum camp)
    {
        var subTrigger = new PVEMonsterSubTrigger_TimeFixPos();
        subTrigger.Init(this);
        subTrigger.OnAddMonster = OnAddMonster;
        _subTriggerDic.Add(camp, subTrigger);
    }

    protected override void InitData()
    {
        var virtualFightId = _battleLogic.FightStartData.virtualFightId;
        VirtualFightConfig virtualFightConfig = LogicConfigManager.Instance.VirtualFightConfig_id[virtualFightId];
        LogicPetData logicPetData;

        var selfPets = virtualFightConfig.selfpets;
        for (var i = 0; i < selfPets.Count; i++)
        {
            VirtualFightPet virtualFightPet = LogicConfigManager.Instance.VirtualFightPet_id[selfPets[i]];
            if (virtualFightPet.triggerparam[0] >= 0)
            {
                logicPetData = BattleDataConverter.GetVirtualPet(virtualFightPet, _battleLogic.SelfCamp);
                _subTriggerDic[_battleLogic.SelfCamp].AddData(TriggerMonsterType.TimeFixPos, virtualFightPet.triggerparam, logicPetData);
            }
        }

        LogicPetData firstData = null;
        var enemyPets = virtualFightConfig.enemypets;
        for (var i = 0; i < enemyPets.Count; i++)
        {
            VirtualFightPet virtualFightPet = LogicConfigManager.Instance.VirtualFightPet_id[enemyPets[i]];
            if(virtualFightPet.triggerparam[0] < 0)
            {
                Log.Error($"VirtualFightPet敌方宠物没有配置上阵时间和坐标：{virtualFightPet.id}");
                continue;
            }
            logicPetData = BattleDataConverter.GetVirtualPet(virtualFightPet, _battleLogic.EnemyCamp);
            _subTriggerDic[_battleLogic.EnemyCamp].AddData(TriggerMonsterType.TimeFixPos, virtualFightPet.triggerparam, logicPetData);
            _allMonsterDataList.Add(logicPetData);
            _onReadyMonsterDataList.Add(logicPetData);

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

    protected override int LeftReadyMonsterCount
    {
        get
        {
            return _subTriggerDic[_battleLogic.EnemyCamp].EnemyCount;
        }
    }

    public override bool HasReadyMonster()
    {
        return _subTriggerDic[_battleLogic.EnemyCamp].HasEnemy;
    }

}
