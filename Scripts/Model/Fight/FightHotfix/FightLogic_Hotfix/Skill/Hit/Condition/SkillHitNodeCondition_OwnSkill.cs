using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.JsonConfig;
using LitJson;

public class SkillHitNodeCondition_OwnSkill : SkillHitNodeConditionBase
{
    public SkillSideEnum side;
    public int skillId;
    public override void FromJsonNode(JsonData json)
    {
        base.FromJsonNode(json);
        side = (SkillSideEnum)json["side"].toInt();
        skillId = json["skillId"].toInt();
    }
}
