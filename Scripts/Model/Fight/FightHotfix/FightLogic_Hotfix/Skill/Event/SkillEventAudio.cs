using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.JsonConfig;
using LitJson;

public class SkillEventAudio : SkillEventBase
{
    public int audioId;
    public override void FromJsonNode(JsonData json)
    {
        base.FromJsonNode(json);
        audioId = json["audioId"].toInt();
    }
}
