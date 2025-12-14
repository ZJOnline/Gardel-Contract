using FightLogic_Model.Scripts.Core.JsonConfig;
using LitJson;

public class SkillTargetCondition_Boss : SkillTargetConditionBase
{
    public bool isBoss;
    public override void FromJsonNode(JsonData json)
    {
        base.FromJsonNode(json);
        isBoss = json["isBoss"].toBool();
    }
}
