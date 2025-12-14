using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.JsonConfig;
using LitJson;

public class SkillTargetCondition_Camp : SkillTargetConditionBase
{
    public TARGET_CAMP_TYPE camp;
    public override void FromJsonNode(JsonData json)
    {
        base.FromJsonNode(json);
        camp = (TARGET_CAMP_TYPE)json["camp"].toInt();
    }
}
