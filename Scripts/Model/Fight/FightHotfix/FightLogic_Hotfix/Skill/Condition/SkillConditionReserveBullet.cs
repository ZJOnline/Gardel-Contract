using FightLogic_Model.Scripts.Core.JsonConfig;
using LitJson;

public class SkillConditionReserveBullet : SkillConditionBase
{
    public int needNum = 1;

    public override void FromJsonNode(JsonData json)
    {
        base.FromJsonNode(json);
        needNum = json["value"].toInt();
    }
}
