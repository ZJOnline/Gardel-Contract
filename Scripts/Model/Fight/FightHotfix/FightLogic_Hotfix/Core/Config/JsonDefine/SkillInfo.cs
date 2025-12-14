using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.JsonConfig;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using LitJson;
using System.Collections.Generic;

namespace FightLogic_Hotfix.Scripts.Skill
{
    public class SkillInfo : IDeserializeJson
    {
        //技能id
        public int skillId = 0;

        //技能范围
        public SKILL_SEEK_RANGE_TYPE skillRangeType = SKILL_SEEK_RANGE_TYPE.AroundCircle;
        public float skillRange = 0;
        public float skillRangeZ = 0;

        //释放条件
        public SkillConditionBase skillCondition = SkillConditionBase.InstanceSkillCondition(SKILL_CONDITION_TYPE.None);
        //public List<SkillConditionBase> skillConditions = new List<SkillConditionBase>();

        //索敌
        public SkillSeekTargetInfo seekTargetInfo = new SkillSeekTargetInfo();

        //技能逻辑
        public List<SkillEventBase> skillEvents = new List<SkillEventBase>();

        private Fix64 _skillRangeChangeValue = Fix64.Zero;

        public void FromJsonNode(JsonData json)
        {
            skillId = json["skillId"].toInt();

            skillRangeType = (SKILL_SEEK_RANGE_TYPE)json["skillRangeType"].toInt();
            //技能范围
            skillRange = json["skillRange"].toFloat();
            skillRangeZ = json["skillRangeZ"].toFloat();

            //释放条件
            var skillConditionJson = json["skillCondition"];
            if(skillConditionJson == null)
            {
                skillCondition = SkillConditionBase.InstanceSkillCondition(SKILL_CONDITION_TYPE.None);
            }
            else
            {
                skillCondition = SkillConditionBase.InstanceSkillCondition(skillConditionJson);
            }

            //skillConditions.Clear();
            //var conditionList = json["skillConditions"];
            //for (int i = 0; i < conditionList.Count; i++)
            //{
            //    var skillCondition = SkillConditionBase.InstanceSkillCondition(conditionList[i]);
            //    skillCondition.FromJsonNode(conditionList[i]);
            //    skillConditions.Add(skillCondition);
            //}

            //索敌
            seekTargetInfo.FromJsonNode(json["seekTargetInfo"]);

            //技能逻辑
            skillEvents.Clear();
            var eventList = json["skillEvents"];
            for (int i = 0; i < eventList.Count; i++)
            {
                var skillEvent = SkillEventBase.InstanceSkillEvent(eventList[i]);
                skillEvent.SetSkillInfo(this);
                skillEvent.FromJsonNode(eventList[i]);
                skillEvents.Add(skillEvent);
            }
        }

        public void ChangeSkillRange(Fix64 changeValue)
        {
            _skillRangeChangeValue += changeValue;
        }

        public Fix64 GetRealSkillRange()
        {
            return skillRange + _skillRangeChangeValue;
        }
    }
}
