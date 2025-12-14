using FightLogic_Model.Scripts.Core.JsonConfig;
using LitJson;

namespace FightLogic_Hotfix.Scripts.Skill.SkillEvent
{
    public class SkillEventState : SkillEventBase
    {
        public SKILL_STATE_TYPE stateType = SKILL_STATE_TYPE.Ready;

        public override void FromJsonNode(JsonData json)
        {
            base.FromJsonNode(json);
            stateType = (SKILL_STATE_TYPE)json["stateType"].toInt();
        }
    }
}
