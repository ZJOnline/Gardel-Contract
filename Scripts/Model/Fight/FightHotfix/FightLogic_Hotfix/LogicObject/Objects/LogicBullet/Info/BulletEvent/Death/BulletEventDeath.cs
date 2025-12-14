using FightLogic_Model.Scripts.Core.JsonConfig;
using LitJson;
using System.ComponentModel;

public enum BulletDeathType
{
    [Description("无")]
    None,
    [Description("弹射")]
    Bounce,
}

public class BulletEventDeath : IBulletEvent
{
    public BulletDeathType deathType;
    public BulletDeathParam_Base deathParam;

    public void FromJsonNode(JsonData json)
    {
        deathType = (BulletDeathType)json["deathType"].toInt();
        deathParam = BulletDeathParam_Base.Instantiate(deathType);
        if (deathParam != null)
        {
            deathParam.FromJsonNode(json["deathParam"]);
        }
    }
}

public abstract class BulletDeathParam_Base
{
    public static BulletDeathParam_Base Instantiate(BulletDeathType type)
    {
        switch (type)
        {
            case BulletDeathType.Bounce:
                return new BulletDeathParam_Bounce();
            default:
                return null;
        }
    }

    public abstract void FromJsonNode(JsonData json);
}

public class BulletDeathParam_Bounce : BulletDeathParam_Base
{
    public int maxTimes;//最大反弹次数
    public float seekRange;//搜索目标范围
    public bool clearMark;//无弹射目标时，是否清除已弹射列表
    public override void FromJsonNode(JsonData json)
    {
        maxTimes = json["maxTimes"].toInt();
        seekRange = json["seekRange"].toFloat();
        clearMark = json["clearMark"].toBool();
    }
}
