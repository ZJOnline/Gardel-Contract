using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.JsonConfig;
using LitJson;

public class SkillEventToAndFroTarget : SkillEventBase
{
    public float duration;
    public float speed;
    public SkillSeekTargetInfo seekTargetInfo = new SkillSeekTargetInfo();

    public override void FromJsonNode(JsonData json)
    {
        duration = json["duration"].toFloat();
        speed = json["duration"].toFloat();
        seekTargetInfo.FromJsonNode(json["seekTargetInfo"]);
    }
}