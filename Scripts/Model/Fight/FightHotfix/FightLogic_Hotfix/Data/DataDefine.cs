using System;
using System.ComponentModel;
/// <summary>
/// 数据结构定义
/// </summary>
namespace FightLogic_Hotfix.Scripts.Data
{
    public enum BattlePlayMode
    {
        None = -1,
        Normal = 0,//正常战斗
        PureLogic,//纯逻辑
        Check,//校验
        ClientPlayback,//本地回放
        ServerPlayback,//服务端回放
        Watch,//实时观战
        EditSkill,//技能编辑
    }

    public enum FaceDir
    {
        None = 0,
        Right = 1,
        Left = 2,
    }

    //操作类型
    public enum OperationType
    {
        None,       //空操作
        PlacePet,   //放置宠物
        UsePlayerSkill,   //使用角色技能
    }


    public enum BattleEvent
    {
        CameraShake,//震屏
        TriggerBattleResult,//触发战斗结算
        PlayAudio,//播放音效
    }

    public enum FIGHT_HUD_PLAYER_TYPE
    {
        Self = 1,
        Enemy = 2,
    }

    /// <summary>
    /// 受击打断类型
    /// </summary>
    public enum HitDisturbType
    {
        ForceDisturb,//强制打断
        PathDisturb,//寻路时打断
        NoDisturb,//不打断（只有在待机动作时才会播放受击动作，并且有时间间隔，不影响技能释放和寻路）
    }

    public enum FIGHT_HUD_TYPE
    {
        [Description("普通伤害")]
        NormalDmg = 1,
        [Description("回血")]
        Cure = 2,
        [Description("暴击")]
        Critical = 3,
        [Description("特殊伤害")]
        Special = 4,
        [Description("属性上升")]
        AttributeUp = 5,
        [Description("属性下降")]
        AttributeDown = 6,
        [Description("特殊状态")]
        SpecialState = 7,
        [Description("通用飘文字")]
        Common = 8,
        [Description("必杀技")]
        UltimateSkill = 9,
        [Description("闪避")]
        Miss = 10,
        [Description("免控")]
        ControlFree = 11,
        [Description("出场技")]
        Born = 12,
    }

    public enum LogicObjectEvent
    {
        //===============子弹 Begin=====================
        BulletReturn,//子弹返回
        BulletEmit,//子弹发射
        //===============子弹 End=======================

        OnBorn,//出生
        ChangeVisible,//是否可视改变
        ZoomScaleChange,//缩放比例改变
        LogicPosChange,//位置瞬间改变
        LogicPosChangeSmooth,//位置平滑改变
        StartPath,//开始寻路
        StopPath,//停止寻路
        Animation,//动作
        WinAnimation,//胜利动作
        HitAnimation,//受击动作
        PauseAnimation,//暂停动作
        ResumeAnimation,//恢复动作
        SkillEffect,//技能特效
        BodyEffect,//身体上播放特效
        HittedEffect,//播放受击特效
        ForwardChange,//朝向改变
        CurHpChange,//当前血量改变
        AttachBuff,//添加buff
        RemoveBuff,//移除buff
        OverlapBuff,//叠加buff
        AddShield,//添加护盾
        RemoveShield,//移除护盾
        FightHudHp,//战斗飘血
        FightHudAttribute,//战斗飘属性变化
        FightHudSpecialState,//战斗飘特殊状态
        FightHudCommon,//战斗飘文字
        FightHud,
        StartRush,//开始冲锋
        StopRush,//结束冲锋
        StartRushPush,//开始冲锋推宠物
        StopRushPush,//结束冲锋推宠物
        BeThrown,//被抛摔
        KnockBack,//被击退
        SkillMove,//技能移动
        Attracted,//被吸引
        AddAroundBullet,//添加环绕子弹
        RemoveAroundBullet,//移除环绕子弹
        SetDeadMatType,//设置死亡材质
        StartFlutter,//开始虎扑
        StopFlutter,//结束虎扑
        StartRushTarget,//开始冲向目标
        StopRushTarget,//结束冲向目标
        SkillFreezeChange,//技能冻结改变
        ReserveBulletNumChange,//储备子弹数量改变
        SetDepthLayer,//设置深度层级

        
    }
}
