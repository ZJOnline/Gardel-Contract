using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using LitJson;

public class SkillEventMove : SkillEventBase
{
    public SkillMoveInfo moveInfo = new SkillMoveInfo();

    public override void FromJsonNode(JsonData json)
    {
        base.FromJsonNode(json);
        moveInfo.FromJsonNode(json["moveInfo"]);
    }
}
