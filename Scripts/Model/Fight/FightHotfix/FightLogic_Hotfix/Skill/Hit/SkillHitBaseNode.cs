using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.JsonConfig;
using LitJson;

public class SkillHitBaseNode : ISkillNodeData, IDeserializeJson
{
    public SKILL_HIT_NODE_TYPE nodeType = SKILL_HIT_NODE_TYPE.ActionHit;

    public virtual void FromJsonNode(JsonData json)
    {
        nodeType = (SKILL_HIT_NODE_TYPE)json["nodeType"].toInt();
    }

    public static SkillHitBaseNode InstanceHitNode(SKILL_HIT_NODE_TYPE nodeType)
    {
        SkillHitBaseNode hitNode = null;
        switch (nodeType)
        {
            case SKILL_HIT_NODE_TYPE.Parallel:
                hitNode = new SkillHitParallelNode();
                break;
            case SKILL_HIT_NODE_TYPE.Random:
                hitNode = new SkillHitRandomNode();
                break;
            case SKILL_HIT_NODE_TYPE.Condition:
                hitNode = new SkillHitConditionNode();
                break;
            case SKILL_HIT_NODE_TYPE.ActionNull:
                hitNode = new SkillHitNullNode();
                break;
            case SKILL_HIT_NODE_TYPE.ActionHit:
                hitNode = new SkillHitHitNode();
                break;
            case SKILL_HIT_NODE_TYPE.ActionOtherSkillHit:
                hitNode = new SkillHitOtherHitNode();
                break;
        }
        hitNode.nodeType = nodeType;
        return hitNode;
    }

    public static SkillHitBaseNode InstanceHitNode(JsonData json)
    {
        if (json == null)
            return null;
        var nodeType = (SKILL_HIT_NODE_TYPE)((int)json["nodeType"]);
        var instance = InstanceHitNode(nodeType);
        instance.FromJsonNode(json);
        return instance;
    }
}
