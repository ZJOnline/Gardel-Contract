using LitJson;

namespace FightLogic_Hotfix.Scripts.Skill.SkillEvent
{
    public class SkillEventAOE : SkillEventBase
    {
        public AOEInfo aoeInfo = new AOEInfo();

        public override void FromJsonNode(JsonData json)
        {
            base.FromJsonNode(json);
            aoeInfo.FromJsonNode(json["aoeInfo"]);
        }
    }
}
