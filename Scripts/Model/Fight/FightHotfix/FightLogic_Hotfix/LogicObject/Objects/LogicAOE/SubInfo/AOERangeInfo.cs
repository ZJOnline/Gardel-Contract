using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.JsonConfig;
using LitJson;

public class AOERangeInfo : IDeserializeJson
{
    //中心点偏移
    public float centerOffsetX;

    public SKILL_RANGE_TYPE rangeType = SKILL_RANGE_TYPE.Range;
    public SKILL_RANGE_SUB_TYPE rangeSubType = SKILL_RANGE_SUB_TYPE.SelfAround;
    public SKILL_AOE_RANGE_SHAPE shape = SKILL_AOE_RANGE_SHAPE.Circle;

    //圆形参数
    public float radias;//半径

    // 矩形参数
    public float xLength;//x轴长度
    public float zLength;//z轴长度

    //是否跟随
    public bool isFollow;

    public void FromJsonNode(JsonData json)
    {
        centerOffsetX = json["centerOffsetX"].toFloat();
        rangeType = (SKILL_RANGE_TYPE)json["rangeType"].toInt();
        rangeSubType = (SKILL_RANGE_SUB_TYPE)json["rangeSubType"].toInt();
        shape = (SKILL_AOE_RANGE_SHAPE)json["shape"].toInt();

        radias = json["radias"].toFloat();
        xLength = json["xLength"].toFloat();
        zLength = json["zLength"].toFloat();

        isFollow = json["isFollow"].toBool();
    }
}
