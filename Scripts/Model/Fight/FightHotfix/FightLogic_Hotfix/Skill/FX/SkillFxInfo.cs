using FightLogic_Model.Scripts.Core.JsonConfig;
using LitJson;

public class SkillFxInfo : IDeserializeJson
{
    public string effectName;
    public float effectTime;

    public void FromJsonNode(JsonData json)
    {
        effectName = json["effectName"].toString();
        effectTime = json["effectTime"].toFloat();
    }
}

public class SkillBodyFxInfo : IDeserializeJson
{
    public SkillFxInfo effectInfo = new SkillFxInfo();
    public int pointIndex;

    public void FromJsonNode(JsonData json)
    {
        effectInfo.FromJsonNode(json["effectInfo"]);
        pointIndex = json["pointIndex"].toInt();
    }
}
