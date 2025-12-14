using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.JsonConfig;
using LitJson;

public class SkillEventRushTarget : SkillEventBase
{
    //对目标标记buff，冲锋停止时取消效果
    public int markBuffId;
    //蓄力动作
    public string readyAnimation;
    //蓄力时长
    public float readyDuration;
    //冲锋动作
    public string rushAnimation;
    //冲锋速度
    public float rushSpeed;
    //冲锋碰撞宽度
    public float colliderSizeZ;
    //目标选择
    public SkillSeekTargetInfo seekTargetInfo;
    //命中效果
    public SkillHitBaseNode hitNode;

    public SkillEventRushTarget()
    {
        hitNode = SkillHitBaseNode.InstanceHitNode(SKILL_HIT_NODE_TYPE.ActionHit);
        seekTargetInfo = new SkillSeekTargetInfo();
    }

    public override void FromJsonNode(JsonData json)
    {
        base.FromJsonNode(json);
        markBuffId = json["markBuffId"].toInt();
        readyAnimation = json["readyAnimation"].ToString();
        readyDuration = json["readyDuration"].toFloat();
        rushAnimation = json["rushAnimation"].ToString();
        rushSpeed = json["rushSpeed"].toFloat();
        colliderSizeZ = json["colliderSizeZ"].toFloat();
        seekTargetInfo.FromJsonNode(json["seekTargetInfo"]);
        hitNode = SkillHitBaseNode.InstanceHitNode(json["hitNode"]);
    }
}
