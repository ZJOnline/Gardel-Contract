using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.JsonConfig;
using LitJson;

public class BulletInfo
{
    public BULLET_PATH_TYPE pathType;
    public BulletEventTrajectoryBase eventTrajectory;
    public bool selWhenEmit;
    public float xLength;
    public float zLength;

    public float speed;
    public SimpleVector2 initRelaPos;//初始相对位置
    public float initRelaPosZ;//初始相对坐标Z
    public SimpleVector2 initRelaPosRange;//初始相对位置随机范围

    public bool isHitPasser;//是否命中途中敌人
    public bool isPenetrate = true; //是否穿透
    public int returnCount;//往返次数
    public bool isForwardTarget;//是否总是朝向目标

    public BulletEventEffect eventEffect;
    public BulletEventDeath eventDeath;

    public SkillHitBaseNode hitNode;

    public float delayDisposeTime;

    public BulletInfo()
    {
        //特效
        eventEffect = new BulletEventEffect();
        //轨迹
        pathType = BULLET_PATH_TYPE.Trace;
        eventTrajectory = BulletEventTrajectoryBase.Instance(pathType);
        //死亡信息
        eventDeath = new BulletEventDeath();
        //命中
        hitNode = SkillHitBaseNode.InstanceHitNode(SKILL_HIT_NODE_TYPE.ActionHit);
    }

    public void FromJsonNode(JsonData json)
    {
        pathType = (BULLET_PATH_TYPE)json["pathType"].toInt();
        eventTrajectory = BulletEventTrajectoryBase.Instance(pathType, json["eventTrajectory"]);
        selWhenEmit = json["selWhenEmit"].toBool();
        xLength = json["xLength"].toFloat();
        zLength = json["zLength"].toFloat();

        speed = json["speed"].toFloat();
        initRelaPos = json["initRelaPos"].toSV2();
        initRelaPosZ = json["initRelaPosZ"].toFloat();
        initRelaPosRange = json["initRelaPosRange"].toSV2();

        isHitPasser = json["isHitPasser"].toBool();
        isPenetrate = json["isPenetrate"].toBool(true);
        returnCount = json["returnCount"].toInt();
        isForwardTarget = json["isForwardTarget"].toBool();

        eventEffect.FromJsonNode(json["eventEffect"]);
        eventDeath.FromJsonNode(json["eventDeath"]);

        hitNode = SkillHitBaseNode.InstanceHitNode(json["hitNode"]);

        delayDisposeTime = json["delayDisposeTime"].toFloat();
    }
}
