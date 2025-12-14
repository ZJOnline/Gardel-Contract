using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.JsonConfig;
using LitJson;

public class SkillHitNodeCondition_PropertyCompare : SkillHitNodeConditionBase
{
    public AttributeEnum attributeId = AttributeEnum.Attack;
    public COMPARE_OP compareOp;
    public DATA_TYPE dataType = DATA_TYPE.Value;
    public float value;

    public override void FromJsonNode(JsonData json)
    {
        base.FromJsonNode(json);
        attributeId = (AttributeEnum)json["attributeId"].toInt();
        compareOp = (COMPARE_OP)json["compareOp"].toInt();
        dataType = (DATA_TYPE)json["dataType"].toInt();
        value = json["value"].toFloat();
    }
}
