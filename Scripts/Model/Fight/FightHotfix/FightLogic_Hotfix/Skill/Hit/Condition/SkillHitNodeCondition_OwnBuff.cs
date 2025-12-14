using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using LitJson;
using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.JsonConfig;

public class SkillHitNodeCondition_OwnBuff : SkillHitNodeConditionBase
{
    public SkillSideEnum side;
    public List<int> buffList;
    private string _buffListStr;

    public override void FromJsonNode(JsonData json)
    {
        base.FromJsonNode(json);
        side = (SkillSideEnum)json["side"].toInt();
        buffList = json["buffList"].toIntList();
    }

    public void SetBuffList(string str)
    {
        if(_buffListStr != str)
        {
            _buffListStr = str;
            buffList = StringTool.String2IntList(_buffListStr);
        }
    }

    public string GetBuffListStr()
    {
        if(_buffListStr == null)
        {
            _buffListStr = StringTool.IntList2String(buffList);
        }
        return _buffListStr;
    }
}
