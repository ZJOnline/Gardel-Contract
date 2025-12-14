using FightLogic_Model.Scripts.Core.JsonConfig;
using LitJson;

public class SkillMoveInfo
{
    public float velocity;
    public float duration;
    public int returnTimes;

    public void FromJsonNode(JsonData json)
    {
        velocity = json["velocity"].toFloat();
        duration = json["duration"].toFloat();
        returnTimes = json["returnTimes"].toInt();
    }
}
