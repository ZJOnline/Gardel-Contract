using FightLogic_Model.Scripts.Core.JsonConfig;
using LitJson;
using System.ComponentModel;

public enum BulletTraceAimEnum
{
    [Description("受击点")]
    HitPoint = 0,
    [Description("脚下原点")]
    RootPoint = 1,
}

public class BulletEventTrajectoryTrace : BulletEventTrajectoryBase
{
    public BulletTraceAimEnum aimEnum;
    public bool updateRotate = true;
    public override void FromJsonNode(JsonData json)
    {
        base.FromJsonNode(json);
        aimEnum = (BulletTraceAimEnum)json["aimEnum"].toInt();
        updateRotate = json["updateRotate"].toBool(true);
    }

    public override bool Match(BulletTrajectoryBase instance)
    {
        return instance is BulletTrajectoryTrace;
    }

    public override BulletTrajectoryBase CreateInstance()
    {
        return new BulletTrajectoryTrace();
    }

}
