using FightLogic_Model.Scripts.Core.JsonConfig;
using LitJson;
using System.ComponentModel;

public enum BULLET_PATH_TYPE
{
    [Description("追踪")]
    Trace = 0,
    [Description("直线")]
    Line = 1,
}

public abstract class BulletEventTrajectoryBase : IBulletEvent
{
    public float delayEmit;//延迟发射

    public virtual void FromJsonNode(JsonData json)
    {
        delayEmit = json["delayEmit"].toFloat();
    }

    public abstract bool Match(BulletTrajectoryBase instance);
    public abstract BulletTrajectoryBase CreateInstance();

    public static BulletEventTrajectoryBase Instance(BULLET_PATH_TYPE pathType, JsonData json = null)
    {
        BulletEventTrajectoryBase bulletEventTrajectory = null;
        switch (pathType)
        {
            case BULLET_PATH_TYPE.Trace:
                bulletEventTrajectory = new BulletEventTrajectoryTrace();
                break;
            case BULLET_PATH_TYPE.Line:
                bulletEventTrajectory = new BulletEventTrajectoryLine();
                break;
        }

        if (bulletEventTrajectory != null && json != null)
        {
            bulletEventTrajectory.FromJsonNode(json);
        }
        return bulletEventTrajectory;
    }
}
