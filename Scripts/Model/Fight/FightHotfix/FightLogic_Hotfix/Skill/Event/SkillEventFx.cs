using FightLogic_Model.Scripts.Core.JsonConfig;
using LitJson;

namespace FightLogic_Hotfix.Scripts.Skill.SkillEvent
{
    public class SkillEventFx : SkillEventBase
    {
        public SkillBodyFxInfo bodyEffectInfo = new SkillBodyFxInfo();
        public bool isFollowVisible = true;
        public bool isFollowPosition = true;

        public override void FromJsonNode(JsonData json)
        {
            base.FromJsonNode(json);
            bodyEffectInfo.FromJsonNode(json["bodyEffectInfo"]);
            isFollowVisible = json["isFollowVisible"].toBool(true);
            isFollowPosition = json["isFollowPosition"].toBool(true);
        }
    }
}
