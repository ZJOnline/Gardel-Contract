using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.JsonConfig;
using LitJson;

public class SkillTargetCondition_DistanceSkillPos : SkillTargetConditionBase
{
    public COMPARE_OP compareOp;
    public float distance;

    public override void FromJsonNode(JsonData json)
    {
        base.FromJsonNode(json);
        compareOp = (COMPARE_OP)json["compareOp"].toInt();
        distance = json["distance"].toFloat();
    }
}
