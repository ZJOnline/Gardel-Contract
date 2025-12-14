using FightLogic_Model.Scripts.Core.JsonConfig;
using LitJson;

public class SkillConditionOdds : SkillConditionBase
{
    public float odds = 100;

    public override void FromJsonNode(JsonData json)
    {
        base.FromJsonNode(json);
        odds = json["odds"].toFloat();
    }
}
