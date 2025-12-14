using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using LitJson;

public class SkillEventMagicCircle : SkillEventBase
{
    public MagicCircleInfo circleInfo = new MagicCircleInfo();

    public override void FromJsonNode(JsonData json)
    {
        base.FromJsonNode(json);
        circleInfo.FromJsonNode(json["circleInfo"]);
    }
}
