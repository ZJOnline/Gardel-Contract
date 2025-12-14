using FightLogic_Model.Scripts.Core.JsonConfig;
using LitJson;

public class SkillTargetCondition_HasBuffByBenefitType : SkillTargetConditionBase
{
    public int benefitType;
    public override void FromJsonNode(JsonData json)
    {
        base.FromJsonNode(json);
        benefitType = json["benefitType"].toInt();
    }
}
