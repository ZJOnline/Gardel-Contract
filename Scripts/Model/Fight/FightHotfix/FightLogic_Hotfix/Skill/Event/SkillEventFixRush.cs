using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.JsonConfig;
using LitJson;

public class SkillEventFixRush : SkillEventBase
{
    //蓄力特效
    public SkillBodyFxInfo readyEffect = new SkillBodyFxInfo();
    //蓄力动作
    public string readyAnimation;
    //冲锋特效
    public SkillBodyFxInfo rushEffect = new SkillBodyFxInfo();
    //冲锋动作
    public string rushAnimation;
    //冲锋延迟时间
    public float rushDelayTime;
    //冲锋持续时间
    public float rushDuration;
    //冲锋速度
    public float rushSpeed;
    //是否命中路径中敌人
    public bool isHitOnPathEnemy;
    //是否带走目标
    public bool isCarryTarget;
    //命中效果
    public SkillHitBaseNode hitNode;
    //目标是否拥有不同命中效果
    public bool isHitTarDiff;
    //目标命中效果
    public SkillHitBaseNode targetHitNode;

    public SkillEventFixRush()
    {
        hitNode = SkillHitBaseNode.InstanceHitNode(SKILL_HIT_NODE_TYPE.ActionHit);
    }

    public override void FromJsonNode(JsonData json)
    {
        base.FromJsonNode(json);
        readyEffect.FromJsonNode(json["readyEffect"]);
        readyAnimation = json["readyAnimation"].toString();
        rushEffect.FromJsonNode(json["rushEffect"]);
        rushAnimation = json["rushAnimation"].toString();
        rushDelayTime = json["rushDelayTime"].toFloat();
        rushDuration = json["rushDuration"].toFloat();
        rushSpeed = json["rushSpeed"].toFloat();
        isHitOnPathEnemy = json["isHitOnPathEnemy"].toBool();
        isCarryTarget = json["isCarryTarget"].toBool();
        hitNode = SkillHitBaseNode.InstanceHitNode(json["hitNode"]);
        isHitTarDiff = json["isHitTarDiff"].toBool();
        targetHitNode = SkillHitBaseNode.InstanceHitNode(json["targetHitNode"]);
    }
}
