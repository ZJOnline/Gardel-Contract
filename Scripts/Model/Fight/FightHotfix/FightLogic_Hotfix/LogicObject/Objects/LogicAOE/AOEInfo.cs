using LitJson;

public class AOEInfo : IDeserializeJson
{
    public AOERangeInfo rangeInfo = new AOERangeInfo();
    public AOEEffectInfo effectInfo = new AOEEffectInfo();
    public AOEHitInfo hitInfo = new AOEHitInfo();

    public void FromJsonNode(JsonData json)
    {
        rangeInfo.FromJsonNode(json["rangeInfo"]);
        effectInfo.FromJsonNode(json["effectInfo"]);
        hitInfo.FromJsonNode(json["hitInfo"]);
    }
}
