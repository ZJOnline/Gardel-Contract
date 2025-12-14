using FightLogic_Model.Scripts.Core.JsonConfig;
using LitJson;

public class SkillTargetPrioritySpecialState : SkillTargetPriorityBase
{
    public int state;
    public override void FromJsonNode(JsonData json)
    {
        base.FromJsonNode(json);
        state = json["state"].toInt();
    }
}
