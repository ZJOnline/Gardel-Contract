using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.JsonConfig;
using LitJson;
using System.ComponentModel;

public enum SkillEventChangePosType
{
    [Description("目标身后")]
    BehindTarget = 0,
    [Description("标记点")]
    MarkPos = 1,
    [Description("目标周围密集处")]
    TargetConcentrated = 2,
    [Description("自己周围密集处")]
    SelfConcentrated = 3,
}

public class SkillEventChangePos : SkillEventBase
{
    public SkillEventChangePosType type;
    public SkillEventChangePosParam_Base param;
    public bool isMark;
    public override void FromJsonNode(JsonData json)
    {
        base.FromJsonNode(json);
        type = (SkillEventChangePosType)json["type"].toInt();
        isMark = json["isMark"].toBool();
        param = SkillEventChangePosParam_Base.Instantiate(type);
        if (param != null)
        {
            param.FromJsonNode(json["param"]);
        }
    }
}

public abstract class SkillEventChangePosParam_Base
{
    public static SkillEventChangePosParam_Base Instantiate(SkillEventChangePosType type)
    {
        switch (type)
        {
            case SkillEventChangePosType.BehindTarget:
                return new SkillEventChangePosParam_BehindTarget();
            case SkillEventChangePosType.TargetConcentrated:
                return new SkillEventChangePosParam_TargetConcentrated();
            case SkillEventChangePosType.SelfConcentrated:
                return new SkillEventChangePosParam_SelfConcentrated();
        }
        return null;
    }

    public abstract void FromJsonNode(JsonData json);
}

public class SkillEventChangePosParam_BehindTarget : SkillEventChangePosParam_Base
{
    public float offset;

    public override void FromJsonNode(JsonData json)
    {
        if (json != null)
        {
            offset = json["offset"].toFloat();
        }
    }
}
public class SkillEventChangePosParam_TargetConcentrated : SkillEventChangePosParam_Base
{
    public float range;
    public TARGET_CAMP_TYPE camp;
    public override void FromJsonNode(JsonData json)
    {
        range = json["range"].toFloat();
        camp = (TARGET_CAMP_TYPE)json["camp"].toInt();
    }
}

public class SkillEventChangePosParam_SelfConcentrated : SkillEventChangePosParam_Base
{
    public float range;
    public float random;
    public TARGET_CAMP_TYPE camp;
    public override void FromJsonNode(JsonData json)
    {
        range = json["range"].toFloat();
        random = json["random"].toFloat();
        camp = (TARGET_CAMP_TYPE)json["camp"].toInt();
    }
}

