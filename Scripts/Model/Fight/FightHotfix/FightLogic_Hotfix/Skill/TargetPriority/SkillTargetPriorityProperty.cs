using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Model.Scripts.Core.JsonConfig;
using LitJson;

public class SkillTargetPriorityProperty : SkillTargetPriorityBase
{
    public AttributeEnum attributeId = AttributeEnum.Attack;

    public override void FromJsonNode(JsonData json)
    {
        base.FromJsonNode(json);
        attributeId = (AttributeEnum)json["attributeId"].toInt();
    }
}
