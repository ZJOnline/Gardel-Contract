using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using LitJson;
using FightLogic_Model.Scripts.Core.JsonConfig;

public class SkillConditionCurHp : SkillConditionBase
{
    public COMPARE_OP compareOp = COMPARE_OP.Less;
    public DATA_TYPE dataType = DATA_TYPE.Persent;
    public float value = 50;

    public override void FromJsonNode(JsonData json)
    {
        base.FromJsonNode(json);
        compareOp = (COMPARE_OP)json["compareOp"].toInt();
        dataType = (DATA_TYPE)json["dataType"].toInt();
        value = json["value"].toFloat();
    }
}
