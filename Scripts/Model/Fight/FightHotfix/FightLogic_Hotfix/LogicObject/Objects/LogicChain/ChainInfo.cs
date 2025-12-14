using FightLogic_Model.Scripts.Core.JsonConfig;
using LitJson;

public class ChainInfo
{
    public float lifeTime;//持续时间
    public float speed;
    public SimpleVector2 initRelaPos;//初始相对位置
    public string chainFxName;//链条特效名
    
    public bool hasDotHit;
    public bool hasChainHit;
    public bool hasBreakHit;

    public float dotInterval;
    public SkillHitBaseNode dotHitNode;
    public SkillHitBaseNode chainHitNode;
    public SkillHitBaseNode breakHitNode;

    public void FromJsonNode(JsonData json)
    {
        lifeTime = json["lifeTime"].toFloat();
        speed = json["speed"].toFloat();
        initRelaPos = json["initRelaPos"].toSV2();
        chainFxName = json["chainFxName"].toString();
        hasDotHit = json["hasDotHit"].toBool();
        hasChainHit = json["hasChainHit"].toBool();
        hasBreakHit = json["hasBreakHit"].toBool();
        dotInterval = json["dotInterval"].toFloat();
        dotHitNode = SkillHitBaseNode.InstanceHitNode(json["dotHitNode"]);
        chainHitNode = SkillHitBaseNode.InstanceHitNode(json["chainHitNode"]);
        breakHitNode = SkillHitBaseNode.InstanceHitNode(json["breakHitNode"]);
    }
}
