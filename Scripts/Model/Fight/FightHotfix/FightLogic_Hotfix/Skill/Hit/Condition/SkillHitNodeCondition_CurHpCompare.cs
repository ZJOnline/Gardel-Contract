using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.JsonConfig;
using LitJson;

public class SkillHitNodeCondition_CurHpCompare : SkillHitNodeConditionBase
{
    public COMPARE_OP compareOp;
    public HP_COMPARE_ENUM hpCompareEnum;
    public DATA_TYPE dataType;
    public float value;

    public override void FromJsonNode(JsonData json)
    {
        base.FromJsonNode(json);
        compareOp = (COMPARE_OP)json["compareOp"].toInt();
        hpCompareEnum = (HP_COMPARE_ENUM)json["hpCompareEnum"].toInt();
        dataType = (DATA_TYPE)json["dataType"].toInt();
        value = json["value"].toFloat();
    }
}
