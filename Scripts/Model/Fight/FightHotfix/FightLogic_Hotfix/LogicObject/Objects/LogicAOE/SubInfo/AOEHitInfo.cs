using FightLogic_Model.Scripts.Core.JsonConfig;
using LitJson;

public class AOEHitInfo : IDeserializeJson
{
    public int hitTimes = 1;
    public float hitInterval;
    public float hitDelay;
    public int maxHitNum;
    public SkillSeekTargetInfo seekTargetInfo = new SkillSeekTargetInfo();
    public SkillHitBaseNode hitNode;

    public void FromJsonNode(JsonData json)
    {
        hitInterval = json["hitInterval"].toFloat();
        hitTimes = json["hitTimes"].toInt();
        hitDelay = json["hitDelay"].toFloat();
        maxHitNum = json["maxHitNum"].toInt();
        seekTargetInfo.FromJsonNode(json["seekTargetInfo"]);
        hitNode = SkillHitBaseNode.InstanceHitNode(json["hitNode"]);
    }
}
