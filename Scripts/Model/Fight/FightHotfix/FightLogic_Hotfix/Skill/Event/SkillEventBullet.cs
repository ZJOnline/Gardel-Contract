using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.JsonConfig;
using LitJson;

public class SkillEventBullet : SkillEventBase
{
    public int maxCount = 1;
    public BulletInfo bulletInfo = new BulletInfo();

    public override void FromJsonNode(JsonData json)
    {
        base.FromJsonNode(json);
        maxCount = json["maxCount"].toInt(1);
        bulletInfo.FromJsonNode(json["bulletInfo"]);
    }
}
