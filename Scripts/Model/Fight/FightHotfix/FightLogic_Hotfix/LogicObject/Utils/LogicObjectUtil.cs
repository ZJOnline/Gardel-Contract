using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject.Objects.LogicBullet;
using FightLogic_Hotfix.Scripts.LogicObject.Objects.LogicLive;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace FightLogic_Hotfix.Scripts.LogicObject
{
    public enum LogicObjectType
    {
        UnKnown,
        Pet = 1,//宠物
        Basement = 2,//基地
        Summon = 3,//召唤物
        Player = 4,//玩家
        AOE = 100,//范围攻击
        Bullet = 101,//子弹
        MagicCircle = 102,//法阵
        Chain = 103,//链条
        UIModel = 10000,
    }

    public static class LogicObjectUtil
    {
        internal static LogicObjectBase InstanceObject(LogicObjectType objectType)
        {
            switch (objectType)
            {
                case LogicObjectType.Pet:
                    return new LogicPet(objectType);
                case LogicObjectType.Basement:
                    return new LogicBasement(objectType);
                case LogicObjectType.Summon:
                    return new LogicSummon(objectType);
                case LogicObjectType.Player:
                    return new LogicPlayer(objectType);
                case LogicObjectType.AOE:
                    return new LogicAOE(objectType);
                case LogicObjectType.Bullet:
                    return new LogicBullet(objectType);
                case LogicObjectType.MagicCircle:
                    return new LogicMagicCircle(objectType);
                case LogicObjectType.Chain:
                    return new LogicChain(objectType);
                case LogicObjectType.UIModel:
                    return new LogicUIModel(objectType);
                default:
                    return new LogicPet(objectType);
            }
        }

        internal static bool IsTargetCamp(TARGET_CAMP_TYPE campMask, long selfGid, CampEnum selfCamp, long targetGid, CampEnum targetCamp)
        {
            switch (campMask)
            {
                case TARGET_CAMP_TYPE.All:
                    return true;
                case TARGET_CAMP_TYPE.Enemy:
                    return selfCamp != targetCamp;
                case TARGET_CAMP_TYPE.Friend:
                    return selfCamp == targetCamp && selfGid != targetGid;
                case TARGET_CAMP_TYPE.FriendAndSelf:
                    return selfCamp == targetCamp;
                case TARGET_CAMP_TYPE.Self:
                    return selfGid == targetGid;
                case TARGET_CAMP_TYPE.NotSelf:
                    return selfGid != targetGid;
            }
            return false;
        }

        internal static bool IsTargetCamp(TARGET_CAMP_TYPE campMask, LogicLiveObject self, LogicLiveObject target)
        {
            return IsTargetCamp(campMask, self.Gid, self.Camp, target.Gid, target.Camp);
        }

        internal static TARGET_CAMP_TYPE GetReverseTargetCamp(TARGET_CAMP_TYPE campMask)
        {
            switch (campMask)
            {
                case TARGET_CAMP_TYPE.All:
                    return TARGET_CAMP_TYPE.All;
                case TARGET_CAMP_TYPE.Enemy:
                    return TARGET_CAMP_TYPE.Friend;
                case TARGET_CAMP_TYPE.Friend:
                case TARGET_CAMP_TYPE.FriendAndSelf:
                case TARGET_CAMP_TYPE.Self:
                    return TARGET_CAMP_TYPE.Enemy;
                case TARGET_CAMP_TYPE.NotSelf:
                    return TARGET_CAMP_TYPE.Self;
            }
            return TARGET_CAMP_TYPE.All;
        }

        internal static bool IsTargetInRange(LogicLiveObject self, LogicLiveObject target, Fix64 range)
        {
            if (range <= Fix64.Zero)
                return true;
            Fix64 sqrDistance = FixVector3.SqrDistance(self.LogicPos, target.LogicPos);
            return sqrDistance <= range * range;
        }
    }
}
