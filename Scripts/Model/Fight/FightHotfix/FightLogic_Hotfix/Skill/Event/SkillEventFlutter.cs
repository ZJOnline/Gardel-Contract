using FightLogic_Model.Scripts.Core.JsonConfig;
using LitJson;
using System.ComponentModel;

namespace FightLogic_Hotfix.Scripts.Skill.SkillEvent
{
    public class SkillEventFlutter : SkillEventBase
    {
        public bool isMarkPos;
        public string animationName;
        public float standByDuration;//准备时长
        public float flutterDuration;//扑出时长
        public float hitTime;//命中延迟时间
        public bool isIgnoreHitted = true;//是否忽略已被扑过的目标
        public FlutterSideEnum side;
        public SkillHitBaseNode hitNode = SkillHitBaseNode.InstanceHitNode(SKILL_HIT_NODE_TYPE.ActionHit);

        public override void FromJsonNode(JsonData json)
        {
            base.FromJsonNode(json);
            isMarkPos = json["isMarkPos"].toBool();
            animationName = json["animationName"].toString();
            standByDuration = json["standByDuration"].toFloat();
            flutterDuration = json["flutterDuration"].toFloat();
            hitTime = json["hitTime"].toFloat();
            isIgnoreHitted = json["isIgnoreHitted"].toBool();
            side = (FlutterSideEnum)json["side"].toInt();
            hitNode = SkillHitBaseNode.InstanceHitNode(json["hitNode"]);
        }
    }
}