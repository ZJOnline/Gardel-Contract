using FightLogic_Model.Scripts.Core.JsonConfig;
using LitJson;
using System.Collections.Generic;

public class MagicCircleInfo
{
    public float lifeTime;
    public AOERangeInfo rangeInfo = new AOERangeInfo();
    public SkillFxInfo effectInfo = new SkillFxInfo();
    public List<SkillTargetConditionBase> targetConditions = new List<SkillTargetConditionBase>();
    public int endExplodeId;
    public bool hasDotHit;
    public bool hasEnterHit;
    public bool hasExitHit;
    
    public float dotInterval;
    public SkillHitBaseNode dotHitNode;
    public SkillHitBaseNode enterHitNode;
    public SkillHitBaseNode exitHitNode;
    

    public void FromJsonNode(JsonData json)
    {
        lifeTime = json["lifeTime"].toFloat();
        rangeInfo.FromJsonNode(json["rangeInfo"]);
        effectInfo.FromJsonNode(json["effectInfo"]);
        //目标条件
        targetConditions.Clear();
        var targetConditionList = json["targetConditions"];
        for (int i = 0; i < targetConditionList.Count; i++)
        {
            var targetCondition = SkillTargetConditionBase.InstanceSkillTargetCondition(targetConditionList[i]);
            targetCondition.FromJsonNode(targetConditionList[i]);
            targetConditions.Add(targetCondition);
        }
        endExplodeId = json["endExplodeId"].toInt();
        hasDotHit = json["hasDotHit"].toBool();
        hasEnterHit = json["hasEnterHit"].toBool();
        hasExitHit = json["hasExitHit"].toBool();
        dotInterval = json["dotInterval"].toFloat();
        dotHitNode = SkillHitBaseNode.InstanceHitNode(json["dotHitNode"]);
        enterHitNode = SkillHitBaseNode.InstanceHitNode(json["enterHitNode"]);
        exitHitNode = SkillHitBaseNode.InstanceHitNode(json["exitHitNode"]);
    }
}
