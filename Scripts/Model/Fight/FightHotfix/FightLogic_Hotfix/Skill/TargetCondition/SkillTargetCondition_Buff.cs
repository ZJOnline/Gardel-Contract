using FightLogic_Model.Scripts.Core.JsonConfig;
using LitJson;
using System.Collections.Generic;

public class SkillTargetCondition_Buff : SkillTargetConditionBase
{
    public List<int> buffList;
    private string _buffListStr;
    public override void FromJsonNode(JsonData json)
    {
        base.FromJsonNode(json);
        buffList = json["buffList"].toIntList();
    }

    public void SetBuffList(string str)
    {
        if (_buffListStr != str)
        {
            _buffListStr = str;
            buffList = StringTool.String2IntList(_buffListStr);
        }
    }

    public string GetBuffListStr()
    {
        if (_buffListStr == null)
        {
            _buffListStr = StringTool.IntList2String(buffList);
        }
        return _buffListStr;
    }

    protected override void FromConfig(List<int> config)
    {
        base.FromConfig(config);
        buffList = new List<int>();
        for (var i = 1; i < config.Count; i++)
        {
            buffList.Add(config[i]);
        }
    }
}
