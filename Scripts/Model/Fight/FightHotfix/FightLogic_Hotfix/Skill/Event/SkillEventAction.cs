using FightLogic_Model.Scripts.Core.JsonConfig;
using LitJson;

namespace FightLogic_Hotfix.Scripts.Skill.SkillEvent
{
    public class SkillEventAction : SkillEventBase
    {
        public string animationName;
        public bool isLoop;//是否循环
        public bool isEndPause;//是否停在最后一帧
        public override void FromJsonNode(JsonData json)
        {
            base.FromJsonNode(json);
            animationName = json["animationName"].toString();
            isLoop = json["isLoop"].toBool(false);
            isEndPause = json["isEndPause"].toBool(false);
        }
    }
}
