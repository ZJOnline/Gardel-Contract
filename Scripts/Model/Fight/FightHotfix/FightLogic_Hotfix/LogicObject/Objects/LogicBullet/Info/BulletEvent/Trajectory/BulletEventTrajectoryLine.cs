using FightLogic_Model.Scripts.Core.JsonConfig;
using LitJson;

public class BulletEventTrajectoryLine : BulletEventTrajectoryBase
{
    public float lifeTime;
    public override BulletTrajectoryBase CreateInstance()
    {
        return new BulletTrajectoryLine();
    }

    public override void FromJsonNode(JsonData json)
    {
        base.FromJsonNode(json);
        lifeTime = json["lifeTime"].toFloat();
    }

    public override bool Match(BulletTrajectoryBase instance)
    {
        return instance is BulletTrajectoryLine;
    }
}
