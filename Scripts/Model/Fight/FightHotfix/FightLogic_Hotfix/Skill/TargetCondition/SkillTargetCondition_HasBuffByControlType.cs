using FightLogic_Model.Scripts.Core.JsonConfig;
using LitJson;

public class SkillTargetCondition_HasBuffByControlType : SkillTargetConditionBase
{
    public int controlType;
    public override void FromJsonNode(JsonData json)
    {
        base.FromJsonNode(json);
        controlType = json["controlType"].toInt();
    }
}
