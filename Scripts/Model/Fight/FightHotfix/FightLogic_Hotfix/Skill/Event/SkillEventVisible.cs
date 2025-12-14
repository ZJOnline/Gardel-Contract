using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.JsonConfig;
using LitJson;

public class SkillEventVisible : SkillEventBase
{
    public bool isVisible;

    public override void FromJsonNode(JsonData json)
    {
        base.FromJsonNode(json);
        isVisible = json["isVisible"].toBool();
    }
}
