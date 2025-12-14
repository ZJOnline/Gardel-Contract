using FightLogic_Model.Scripts.Core.JsonConfig;
using LitJson;
using System.Collections.Generic;

public class SkillTargetCondition_SpecialState : SkillTargetConditionBase
{
    public List<int> stateList;
    private string _stateListStr;
    public override void FromJsonNode(JsonData json)
    {
        base.FromJsonNode(json);
        stateList = json["stateList"].toIntList();
    }

    public void SetStateList(string str)
    {
        if(_stateListStr != str)
        {
            _stateListStr = str;
            stateList = StringTool.String2IntList(_stateListStr);
        }
    }

    public string GetStateListStr()
    {
        if(_stateListStr == null)
        {
            _stateListStr = StringTool.IntList2String(stateList);
        }
        return _stateListStr;
    }
}
