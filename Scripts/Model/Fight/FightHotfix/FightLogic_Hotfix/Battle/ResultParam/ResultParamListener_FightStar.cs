using ETModel;
using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using System.Collections.Generic;

public class ResultParamListener_FightStar : ResultParamListenerBase
{
    private enum StarType
    {
        Win = 1,
        NoDead,
        InTime,
    }

    private List<BattleStarCondition_Base> _conditionList;

    protected override void OnInit()
    {
        _conditionList = new List<BattleStarCondition_Base>();
        SetCondition(_battleLogic.FightMakeConfig.id);
    }

    protected override void OnDispose()
    {
        if (_conditionList != null)
        {
            for (var i = 0; i < _conditionList.Count; i++)
            {
                _conditionList[i].Dispose();
            }
            _conditionList.Clear();
            _conditionList = null;
        }
    }

    private void SetCondition(int fightMakeId)
    {
        var config = LogicConfigManager.Instance.FightMakeStar_id[fightMakeId];
        if (config == null)
        {
            Log.Error($"策划大大，此战斗未配置星级评价条件FightMakeStar，FightMakeId:{fightMakeId}");
            return;
        }
        List<int> conditionIds = config.starcondition;
        for (var i = 0; i < conditionIds.Count; i++)
        {
            var condition = CreateCondition(conditionIds[i]);
            if (condition != null)
            {
                _conditionList.Add(condition);
            }
        }
    }

    private BattleStarCondition_Base CreateCondition(int id)
    {
        FightMakeStarType config = LogicConfigManager.Instance.FightMakeStarType_id[id];
        StarType type = (StarType)config.type;
        BattleStarCondition_Base condition = null;
        switch (type)
        {
            case StarType.Win:
                condition = new BattleStarConditoin_Win();
                break;
            case StarType.NoDead:
                condition = new BattleStarCondition_NoDead();
                break;
            case StarType.InTime:
                condition = new BattleStarCondition_InTime();
                break;
        }
        if (condition != null)
        {
            condition.Init(_battleLogic, config);
        }
        return condition;
    }

    public Dictionary<int, bool> GetStarDic()
    {
        Dictionary<int, bool> dic = new Dictionary<int, bool>();
        for (var i = 0; i < _conditionList.Count; i++)
        {
            var condition = _conditionList[i];
            dic[condition.ConfigId] = condition.IsMatch();
        }
        return dic;
    }

    public override long GetValue()
    {
        int count = 0;
        for (var i = 0; i < _conditionList.Count; i++)
        {
            if (_conditionList[i].IsMatch())
            {
                count++;
            }
        }
        return count;
    }
}
