using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.JsonConfig;
using LitJson;

public class SkillEventCameraShake : SkillEventBase
{
    public float duration;
    public float shakeInterval;
    public float strengthX;
    public float strengthY;
    public float rotateStrenth;
    public float startDumpTime;
    public override void FromJsonNode(JsonData json)
    {
        base.FromJsonNode(json);
        duration = json["duration"].toFloat();
        shakeInterval = json["shakeInterval"].toFloat();
        strengthX = json["strengthX"].toFloat();
        strengthY = json["strengthY"].toFloat();
        rotateStrenth = json["rotateStrenth"].toFloat();
        startDumpTime = json["startDumpTime"].toFloat();
    }
}
