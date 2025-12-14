using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using LitJson;

public class SkillThrowInfo
{
    public ThrowSpeedInfo speedInfo;
    public SkillBodyFxInfo hitTargetFx;//命中特效
    public SkillHitBaseNode hitNode;//落地命中效果

    public SkillThrowInfo()
    {
        speedInfo = new ThrowSpeedInfo();
        hitTargetFx = new SkillBodyFxInfo();
        hitNode = SkillHitBaseNode.InstanceHitNode(SKILL_HIT_NODE_TYPE.ActionHit);
    }

    public void FromJsonNode(JsonData json)
    {
        speedInfo.FromJsonNode(json["speedInfo"]);
        hitTargetFx.FromJsonNode(json["hitTargetFx"]);
        hitNode = SkillHitBaseNode.InstanceHitNode(json["hitNode"]);
    }
}
