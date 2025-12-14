using LitJson;
using System.Collections.Generic;

public class SkillSeekTargetInfo : IDeserializeJson
{
    //目标条件
    public List<SkillTargetConditionBase> targetConditions = new List<SkillTargetConditionBase>();
    //索敌优先级
    public List<SkillTargetPriorityBase> targetPriorities = new List<SkillTargetPriorityBase>();
    private bool _isRandomPriority;

    public void FromJsonNode(JsonData json)
    {
        //目标条件
        targetConditions.Clear();
        var targetConditionList = json["targetConditions"];
        for (int i = 0; i < targetConditionList.Count; i++)
        {
            var targetCondition = SkillTargetConditionBase.InstanceSkillTargetCondition(targetConditionList[i]);
            targetCondition.FromJsonNode(targetConditionList[i]);
            targetConditions.Add(targetCondition);
        }

        //索敌优先级
        targetPriorities.Clear();
        var targetPriorityList = json["targetPriorities"];
        for (int i = 0; i < targetPriorityList.Count; i++)
        {
            var targetPriority = SkillTargetPriorityBase.InstanceSkillTargetPriority(targetPriorityList[i]);
            targetPriority.FromJsonNode(targetPriorityList[i]);
            targetPriorities.Add(targetPriority);
            if(targetPriority is SkillTargetPriorityRandom)
            {
                _isRandomPriority = true;
            }
        }
    }

    public bool IsRandomPriority()
    {
#if UNITY_EDITOR
        for (int i = 0; i < targetPriorities.Count; i++)
        {
            if (targetPriorities[i] is SkillTargetPriorityRandom)
            {
                return true;
            }
        }
        return false;
#else
        return _isRandomPriority;
#endif
    }
}
