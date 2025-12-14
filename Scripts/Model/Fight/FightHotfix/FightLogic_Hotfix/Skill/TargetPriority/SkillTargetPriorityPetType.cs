using FightLogic_Model.Scripts.Core.JsonConfig;
using LitJson;
using System.Collections.Generic;

public class SkillTargetPriorityPetType : SkillTargetPriorityBase
{
    public List<int> typeList;
    private string _typeListStr;
    public override void FromJsonNode(JsonData json)
    {
        base.FromJsonNode(json);
        typeList = json["typeList"].toIntList();
    }

    public void SetTypeList(string str)
    {
        if (_typeListStr != str)
        {
            _typeListStr = str;
            typeList = StringTool.String2IntList(_typeListStr);
        }
    }

    public string GetTypeListStr()
    {
        if (_typeListStr == null)
        {
            _typeListStr = StringTool.IntList2String(typeList);
        }
        return _typeListStr;
    }
}
