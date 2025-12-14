using ETModel;
using FightLogic_Hotfix.Scripts.Core.Singleton;
using System;
using System.Collections.Generic;

/// <summary>
/// 技能效果类型
/// </summary>
public enum SkillEffectType
{
    /// <summary>
    /// 神马都不做，只用来播受击特效
    /// </summary>
    Nothing = 0,
    /// <summary>
    /// 伤害
    /// </summary>
    Damage = 1,
    /// <summary>
    /// 治疗
    /// </summary>
    Cure = 2,
    /// <summary>
    /// 加buff
    /// </summary>
    Buff = 3,
    /// <summary>
    /// 清除所有debuff
    /// </summary>
    ClearAllDebuffs = 4,
    /// <summary>
    /// 加减属性
    /// </summary>
    Property = 5,
    /// <summary>
    /// 添加特殊状态
    /// </summary>
    SpecialState = 6,
    /// <summary>
    /// 减少技能冷却(单次)
    /// </summary>
    ReduceSkillCdTick = 7,
    /// <summary>
    /// 加减普攻距离
    /// </summary>
    NormalSkillRange = 8,
    /// <summary>
    /// 加护盾
    /// </summary>
    Shield = 9,
    /// <summary>
    /// 替换技能
    /// </summary>
    ReplaceSkill = 10,
    /// <summary>
    /// 宠物缩放
    /// </summary>
    Scale = 11,
    /// <summary>
    /// 爆炸
    /// </summary>
    Explode = 12,
    /// <summary>
    /// 光环
    /// </summary>
    Halo = 13,
    /// <summary>
    /// 吸血伤害
    /// </summary>
    SuckDmg = 14,
    /// <summary>
    /// 连击
    /// </summary>
    MultiHit = 15,
    /// <summary>
    /// 使用被动技能
    /// </summary>
    SkillUse = 16,
    /// <summary>
    /// 触发效果
    /// </summary>
    Trigger = 17,
    /// <summary>
    /// 改变buff持续时间
    /// </summary>
    ChangeBuffLifeTime = 18,
    /// <summary>
    /// 减少最大血量的伤害
    /// </summary>
    DmgMaxHp = 19,
    /// <summary>
    /// 召唤
    /// </summary>
    Summon = 20,
    /// <summary>
    /// 对召唤物使用技能命中效果
    /// </summary>
    SkillEffectToSummon = 21,
    /// <summary>
    /// 击倒
    /// </summary>
    HitDown = 22,
    /// <summary>
    /// 击退
    /// </summary>
    KnockBack = 23,
    /// <summary>
    /// 使用储存值进行AOE
    /// </summary>
    StorageToAOE = 24,
    /// <summary>
    /// 清除某些buff
    /// </summary>
    ClearBuffs = 25,
    /// <summary>
    /// 直接杀死
    /// </summary>
    Kill = 26,
    /// <summary>
    /// 封印
    /// </summary>
    Seal = 27,
    /// <summary>
    /// 添加环绕子弹
    /// </summary>
    AddAroundBullet = 28,
    /// <summary>
    /// 发射所有环绕子弹
    /// </summary>
    EmitAllAroundBullets = 29,
    /// <summary>
    /// 嘲讽
    /// </summary>
    Aggro = 30,
    /// <summary>
    /// 吸引
    /// </summary>
    Attract = 31,
    /// <summary>
    /// 移除释放者加的buff
    /// </summary>
    RemoveBuffByAttacker = 32,
    /// <summary>
    /// 移除所有控制型buff
    /// </summary>
    ClearAllControlBuffs = 33,
    /// <summary>
    /// 减少技能冷却百分比（永久）
    /// </summary>
    ReduceSkillCdPersent = 34,
    /// <summary>
    /// 根据某阵营某个种族宠物数量进行翻倍的技能效果
    /// </summary>
    MultipleByRaceNum = 35,
    /// <summary>
    /// 播放受击动作(中击hit)，会停止行走
    /// </summary>
    Hit = 36,
    /// <summary>
    /// 战斗飘字
    /// </summary>
    FightHud = 37,
    /// <summary>
    /// 减少技能冷却百分比（单次，根据技能种类）
    /// </summary>
    ReduceSkillCdTickPersentByKind = 38,
    /// <summary>
    /// 偷取属性
    /// </summary>
    StealProperty = 39,
    /// <summary>
    /// 清除所有增益buff
    /// </summary>
    ClearAllBenifitBuffs = 40,
    /// <summary>
    /// 添加技能
    /// </summary>
    SkillAdd = 41,
    /// <summary>
    /// 移除技能
    /// </summary>
    SkillRemove = 42,
    /// <summary>
    /// 伤害(与周围同阵营宠物平摊)
    /// </summary>
    DmgAverage = 43,
    /// <summary>
    /// 减少技能冷却值(单次，根据技能种类)
    /// </summary>
    ReduceSkillCdTickByKind = 44,
    /// <summary>
    /// 储备子弹
    /// </summary>
    ReserveBullet = 45,
    /// <summary>
    /// 驱散所有护盾
    /// </summary>
    RemoveAllShields = 46,
    /// <summary>
    /// 使用目标单独累计值进行反弹伤害,并为自己回复血量
    /// </summary>
    StorageToRebound = 47,
}

public static class SkillEffectTargetType
{
    public const int None = -1;
    public const int Defender = 0;
    public const int Attacker = 1;
}

[AttributeUsage(AttributeTargets.Class)]
public class SkillEffectAttribute : Attribute
{
    public SkillEffectType SkillEffectType { get; }

    public SkillEffectAttribute(SkillEffectType skillEffectType)
    {
        SkillEffectType = skillEffectType;
    }
}

public class SkillEffectCondition
{

}

public class SkillAbility
{
    private SkillEffectBase _effect;
    private List<SkillEffectCondition> _condition;
}

public class SkillEffectManager : Singleton<SkillEffectManager>
{
    private Dictionary<SkillEffectType, Stack<SkillEffectBase>> _pool = new Dictionary<SkillEffectType, Stack<SkillEffectBase>>();

    private Dictionary<SkillEffectType, Type> _typeDic = new Dictionary<SkillEffectType, Type>();
    public SkillEffectManager()
    {
        var types = GetType().Assembly.GetTypes();
        foreach (var type in types)
        {
            if (type.IsSubclassOf(typeof(SkillEffectBase)))
            {
                var attrs = type.GetCustomAttributes(typeof(SkillEffectAttribute), false);
                if (attrs == null)
                    continue;
                foreach (var attr in attrs)
                {
                    if (attr is SkillEffectAttribute skillEffectAttr)
                    {
                        SkillEffectType skillEffectType = skillEffectAttr.SkillEffectType;
                        if (!_typeDic.ContainsKey(skillEffectType))
                        {
                            _typeDic.Add(skillEffectType, type);
                        }
                        else
                        {
                            Log.Error($"SkillEffect有重复类型：{skillEffectType} {_typeDic[skillEffectType].ToString()} {type.ToString()}");
                        }
                    }

                }
            }
        }
    }

    public List<SkillEffectBase> ObtainList(List<List<float>> argsList)
    {
        List<SkillEffectBase> list = new List<SkillEffectBase>();
        for (var i = 0; i < argsList.Count; i++)
        {
            list.Add(Obtain(argsList[i]));
        }
        return list;
    }

    public SkillEffectBase Obtain(List<float> args)
    {
        SkillEffectBase skillEffect;
        lock (_pool)
        {
            SkillEffectType type = (SkillEffectType)(int)args[0];
            if (_pool.TryGetValue(type, out Stack<SkillEffectBase> stack) && stack.Count > 0)
            {
                skillEffect = stack.Pop();
            }
            else
            {
                skillEffect = InstanceSkillEffect(type);
            }
            skillEffect.Init(args);
        }
        return skillEffect;
    }

    public void FreeList(List<SkillEffectBase> list)
    {
        foreach (var skillEffectBase in list)
        {
            Free(skillEffectBase);
        }
        list.Clear();
    }

    public void Free(SkillEffectBase skillEffect)
    {
        lock (_pool)
        {
            skillEffect.Dispose();
            SkillEffectType type = skillEffect.EffectType;
            if (!_pool.TryGetValue(type, out Stack<SkillEffectBase> stack))
            {
                stack = new Stack<SkillEffectBase>();
                _pool.Add(type, stack);
            }
            stack.Push(skillEffect);
        }
    }

    private SkillEffectBase InstanceSkillEffect(SkillEffectType type)
    {
        SkillEffectType skillEffectType = type;
        if (_typeDic.TryGetValue(skillEffectType, out Type cls))
        {
            return (SkillEffectBase)Activator.CreateInstance(cls);
        }
        Log.Error("配置了无法识别的技能效果类型：" + type);
        return null;
    }
}
