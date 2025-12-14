using System.ComponentModel;

namespace FightLogic_Hotfix.Scripts.Skill.SkillEvent
{
    public enum SkillSideEnum
    {
        [Description("受")]
        Defender = 0,
        [Description("攻")]
        Attacker = 1,
    }

    /// <summary>
    /// 技能索敌范围类型
    /// </summary>
    public enum SKILL_SEEK_RANGE_TYPE
    {
        [Description("自身周边圆形")]
        AroundCircle = 0,
        [Description("自身周边矩形")]
        AroundRectangle = 1,
    }

    /// <summary>
    /// 技能释放条件
    /// </summary>
    public enum SKILL_CONDITION_TYPE
    {
        [Description("并条件")]
        And = -2,
        [Description("或条件")]
        Or = -1,
        [Description("无")]
        None = 0,
        [Description("概率")]
        Odds = 1,
        [Description("当前血量")]
        CurHp = 2,
        [Description("储备子弹数量")]
        ReserveBullet = 3,
        [Description("敌方场上魔灵数量")]
        EnemyNum = 4,
    }

    /// <summary>
    /// 技能筛选目标条件
    /// </summary>
    public enum SKILL_TARGET_CONDITION_TYPE
    {
        [Description("目标阵营")]
        Camp = 0,
        [Description("目标当前血量比较")]
        CurHp = 1,
        [Description("目标属性比较")]
        Property = 2,
        [Description("目标拥有特殊状态")]
        SpecialState = 3,
        [Description("目标拥有buff")]
        Buff = 4,
        [Description("目标拥有buff类型")]
        HasBuffByBenefitType = 5,
        [Description("目标拥有buff控制类型")]
        HasBuffByControlType = 6,
        [Description("目标是否是Boss")]
        Boss = 7,
        [Description("目标与释放者当前距离")]
        Distance = 8,
        [Description("目标与释放者释放技能时距离")]
        DistanceSkillPos = 9,
    }

    /// <summary>
    /// 技能命中目标节点条件
    /// </summary>
    public enum SKILL_HITNODE_CONDITION_TYPE
    {
        [Description("目标阵营")]
        TargetCamp = 0,
        [Description("目标当前血量比较")]
        CurHpCompare = 1,
        [Description("目标属性比较")]
        PropertyCompare = 2,
        [Description("拥有特殊状态")]
        OwnSpecialState = 3,
        [Description("拥有技能")]
        OwnSkill = 4,
        [Description("是否是技能锁定目标")]
        IsSkillTarget = 5,
        [Description("拥有buff")]
        OwnBuff = 6,
        [Description("在目标身后")]
        Behind = 7,
    }

    public enum HP_COMPARE_ENUM
    {
        [Description("目标自身最大血量")]
        SelfMaxHp = 0,
        [Description("攻击者当前血量")]
        AttackerCurHp = 1,
        [Description("攻击者最大血量")]
        AttackerMaxHp = 2,
    }

    public enum COMPARE_OP
    {
        [Description("大于")]
        Greater = 0,
        [Description("大于等于")]
        GreaterOrEqual = 1,
        [Description("小于")]
        Less = 2,
        [Description("小于等于")]
        LessOrEqual = 3,
        [Description("等于")]
        Equal = 4,
        [Description("不等于")]
        NotEqual = 5,
    }

    public enum DATA_TYPE
    {
        [Description("百分比")]
        Persent = 0,
        [Description("值")]
        Value = 1,
    }

    /// <summary>
    /// 选择目标优先级
    /// </summary>
    public enum SKILL_TARGET_PRIORITY_TYPE
    {
        [Description("随机")]
        Random = -1,
        [Description("距离(近优先)")]
        Distance = 0,
        [Description("当前生命(低优先)")]
        CurHp = 1,
        [Description("属性(低优先)")]
        Property = 2,
        [Description("宠物类型")]
        PetType = 3,
        [Description("当前生命比例(低优先)")]
        CurHpRate = 4,
        [Description("释放技能时的距离(近优先)")]
        DistanceSkillPos = 5,
        [Description("单位密集")]
        Concentrated = 6,
        [Description("特殊状态（有优先）")]
        SpecialState = 7,
        [Description("前排")]
        Front = 8,
    }

    /// <summary>
    /// 技能命中效果节点
    /// </summary>
    public enum SKILL_HIT_NODE_TYPE
    {
        [Description("并行节点")]
        Parallel = 1,
        [Description("随机节点")]
        Random = 2,
        [Description("条件节点")]
        Condition = 3,
        [Description("神马都不做")]
        ActionNull = 100,
        [Description("命中效果节点")]
        ActionHit = 101,
        [Description("其他技能命中效果节点")]
        ActionOtherSkillHit = 102,
    }

    /// <summary>
    /// 技能事件
    /// </summary>
    public enum SKILL_EVENT_TYPE
    {
        [Description("动作")]
        Action = 0,
        [Description("特效")]
        FX = 1,
        [Description("AOE")]
        AOE = 2,
        [Description("子弹")]
        Bullet = 3,
        [Description("命中自己")]
        HitSelf = 4,
        [Description("显示")]
        Visible = 5,
        [Description("瞬间改变位置")]
        ChangePos = 6,
        [Description("固定距离冲锋")]
        FixRush = 7,
        [Description("震屏")]
        CameraShake = 8,
        [Description("抛摔")]
        Throw = 9,
        [Description("移动")]
        Move = 10,
        [Description("法阵")]
        MagicCircle = 11,
        [Description("链接")]
        Chain = 12,
        [Description("召唤")]
        Summon = 13,
        [Description("音效")]
        Audio = 14,
        [Description("虎扑")]
        Flutter = 15,
        [Description("冲向目标")]
        RushTarget = 16,
        [Description("在目标间来回移动")]
        ToAndFroTarget = 17,
        [Description("逻辑")]
        State = 101,
        [Description("随机")]
        Random = 102,
        [Description("结束")]
        End = 103,
    }

    /// <summary>
    /// 技能状态
    /// </summary>
    public enum SKILL_STATE_TYPE
    {
        [Description("吟唱")]
        Ready = 0,
        [Description("释放")]
        Release = 1,
        [Description("结束")]
        End = 2,
    }



    /// <summary>
    /// 技能目标阵营
    /// </summary>
    public enum TARGET_CAMP_TYPE
    {
        [Description("全部")]
        All = 0,
        [Description("敌方")]
        Enemy = 1,
        [Description("友方")]
        Friend = 2,
        [Description("自己")]
        Self = 3,
        [Description("友方和自己")]
        FriendAndSelf = 4,
        [Description("不是自己")]
        NotSelf = 5,

    }

    /// <summary>
    /// 技能范围类型
    /// </summary>
    public enum SKILL_RANGE_TYPE
    {
        [Description("全屏")]
        FullScreen = 0,
        [Description("单体")]
        Single = 1,
        [Description("范围")]
        Range = 2,
    }

    /// <summary>
    /// 技能范围子类型
    /// </summary>
    public enum SKILL_RANGE_SUB_TYPE
    {
        [Description("自身前方")]
        SelfFront = 1,
        [Description("自身周边")]
        SelfAround = 2,
        [Description("目标周边")]
        TargetAround = 3,
    }

    /// <summary>
    /// 技能范围形状
    /// </summary>
    public enum SKILL_AOE_RANGE_SHAPE
    {

        [Description("圆形")]
        Circle = 1,
        [Description("矩形")]
        Rectangle = 2,
    }

    /// <summary>
    /// AOE特效类型
    /// </summary>
    public enum SKILL_AOE_EFFECT_TYPE
    {
        [Description("范围")]
        Range = 0,
        [Description("每个受击单位")]
        Everyone = 1,
    }


    /// <summary>
    /// 虎扑方向
    /// </summary>
    public enum FlutterSideEnum
    {
        [Description("远侧")]
        Far,
        [Description("近侧")]
        Near,
    }

    /// <summary>
    /// 改变血量类型
    /// </summary>
    public enum ChangeMaxHpEnum
    {
        [Description("相同数值")]
        SameValue,
        [Description("相同比例")]
        SamePersent,
        [Description("只改变最大血量")]
        OnlyMaxHp,
    }
}
