using FightLogic_Model.Scripts.Core.JsonConfig;
using LitJson;
using System.Collections.Generic;

public class SkillTargetPriorityConcentrated : SkillTargetPriorityBase
{
    public float range;
    //目标条件
    public List<SkillTargetConditionBase> targetConditions = new List<SkillTargetConditionBase>();

    public override void FromJsonNode(JsonData json)
    {
        base.FromJsonNode(json);
        range = json["range"].toFloat();
        //目标条件
        targetConditions.Clear();
        var targetConditionList = json["targetConditions"];
        for (int i = 0; i < targetConditionList.Count; i++)
        {
            var targetCondition = SkillTargetConditionBase.InstanceSkillTargetCondition(targetConditionList[i]);
            targetCondition.FromJsonNode(targetConditionList[i]);
            targetConditions.Add(targetCondition);
        }
    }
}
