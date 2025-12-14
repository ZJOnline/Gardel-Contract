using ETModel;
using FightLogic_Hotfix.Scripts.Core.Singleton;
using System;
using System.Collections.Generic;

public class BuffTriggerTimeType
{
    /// <summary>
    /// buff满层时触发
    /// </summary>
    public const int BuffMaxStack = 1;
    /// <summary>
    /// 被技能伤害前触发
    /// </summary>
    public const int BeSkillDamagedBefore = 2;
    /// <summary>
    /// 技能击杀敌人时触发
    /// </summary>
    public const int SkillKillEnemy = 3;
    /// <summary>
    /// 使用技能时触发
    /// </summary>
    public const int UseSkill = 4;
    /// <summary>
    /// 受到致命伤时
    /// </summary>
    public const int SufferFatal = 5;
    /// <summary>
    /// buff移除时触发
    /// </summary>
    public const int BuffDispose = 6;
    /// <summary>
    /// 死亡时触发
    /// </summary>
    public const int Killed = 7;
    /// <summary>
    /// 技能伤害敌人前触发
    /// </summary>
    public const int SkillDamageBefore = 8;
    /// <summary>
    /// 当前血量发生变化时
    /// </summary>
    public const int CurHpChange = 9;
    /// <summary>
    /// 技能命中后
    /// </summary>
    public const int SkillHitAfter = 10;
    /// <summary>
    /// 受到控制buff前（确定会添加控制buff）
    /// </summary>
    public const int AttachControlBuffBefore = 11;
    /// <summary>
    /// 受到伤害后
    /// </summary>
    public const int BeDamagedAfter = 12;
    /// <summary>
    /// buff移除前
    /// </summary>
    public const int BuffRemoveBefore = 13;
    /// <summary>
    /// 有宠物上场时
    /// </summary>
    public const int PetOnBattle = 14;
    /// <summary>
    /// 被技能治疗前
    /// </summary>
    public const int BeSkillCuredPre = 15;
    /// <summary>
    /// 技能治疗前
    /// </summary>
    public const int SkillCurePre = 16;
    /// <summary>
    /// 被技能治疗后
    /// </summary>
    public const int BeSkillCuredPost = 17;
    /// <summary>
    /// 技能治疗后
    /// </summary>
    public const int SkillCurePost = 18;
    /// <summary>
    /// 尝试添加控制buff前（还未检测此控制buff是否能添加成功）
    /// </summary>
    public const int TryAttachControlBuffBefore = 19;
    /// <summary>
    /// 被暴击伤害后
    /// </summary>
    public const int BeCritDamagedAfter = 20;
    /// <summary>
    /// 触发器初始化时
    /// </summary>
    public const int Init = 21;
    /// <summary>
    /// Buff拥有者召唤物死亡时
    /// </summary>
    public const int SummonDie = 22;
    /// <summary>
    /// 当前Buff添加或叠加时触发
    /// </summary>
    public const int BuffOverlap = 23;
    /// <summary>
    /// Buff拥有者护盾添加前
    /// </summary>
    public const int ShieldAddPre = 24;
    /// <summary>
    /// Buff拥有者护盾移除后
    /// </summary>
    public const int ShieldRemovePost = 25;
    /// <summary>
    /// Buff拥有者添加第一个护盾时
    /// </summary>
    public const int ShieldAddFirst = 26;
    /// <summary>
    /// Buff拥有者最后一个护盾移除时
    /// </summary>
    public const int ShieldRemoveLast = 27;
    /// <summary>
    /// Buff拥有者假死复活时
    /// </summary>
    public const int RebornFromFakeDie = 28;
    /// <summary>
    /// Buff拥有者暴击伤害后
    /// </summary>
    public const int CritDamagePost = 29;
    /// <summary>
    /// Buff拥有者闪避后
    /// </summary>
    public const int MissPost = 30;
    /// <summary>
    /// Buff拥有者击杀敌人时触发
    /// </summary>
    public const int KillEnemy = 31;
}

public class BuffTriggerConditionType
{
    /// <summary>
    /// 概率
    /// </summary>
    public const int Odds = 1;
    /// <summary>
    /// CD
    /// </summary>
    public const int Cd = 2;
    /// <summary>
    /// 拥有特殊状态
    /// </summary>
    public const int OwnSpecialState = 3;
    /// <summary>
    /// 次数
    /// </summary>
    public const int Times = 4;
    /// <summary>
    /// 受到伤害次数
    /// </summary>
    public const int BeDamagedTimes = 5;
    /// <summary>
    /// buff拥有者正在使用的技能Id
    /// </summary>
    public const int CurSkillId = 6;
    /// <summary>
    /// 是否是Buff释放者
    /// </summary>
    public const int IsBuffReleaser = 7;
    /// <summary>
    /// 拥有某类Buff
    /// </summary>
    public const int OwnBuffKind = 8;
    /// <summary>
    /// 单次受到的伤害值与XX最大血量百分比比较
    /// </summary>
    public const int BeDamagedCompareMaxHpRate = 9;
    /// <summary>
    /// 当前血量百分比
    /// </summary>
    public const int CurHpRate = 10;
    /// <summary>
    /// 克制
    /// </summary>
    public const int Restraint = 11;
    /// <summary>
    /// 是第N个上场的宠物
    /// </summary>
    public const int BattleIndex = 12;
    /// <summary>
    /// XX正在使用某类技能
    /// </summary>
    public const int CurSkillKind = 13;
    /// <summary>
    /// 是否同一阵营
    /// </summary>
    public const int SameCamp = 14;
    /// <summary>
    /// XX是否是玩家
    /// </summary>
    public const int IsPlayer = 15;
    /// <summary>
    /// 拥有某个Buff
    /// </summary>
    public const int OwnBuff = 16;
    /// <summary>
    /// XX等级
    /// </summary>
    public const int Level = 17;
    /// <summary>
    /// XX技能等级
    /// </summary>
    public const int SkillLevel = 18;
    /// <summary>
    /// XX是否拥有护盾
    /// </summary>
    public const int OwnShield = 19;
    /// <summary>
    /// XX没有某个buff
    /// </summary>
    public const int NotOwnBuff = 20;
    /// <summary>
    /// 身份1附近是否有身份2
    /// </summary>
    public const int HasTargetAround = 21;
    /// <summary>
    /// 召唤物是否达到最大值
    /// </summary>
    public const int IsSummonFull = 22;
    /// <summary>
    /// XX没有使用某类技能
    /// </summary>
    public const int CurSkillKindNot = 23;
    /// <summary>
    /// XX是否正在使用非普攻技能
    /// </summary>
    public const int UsingNonGeneralSkill = 24;
    /// <summary>
    /// Buff拥有者技能命中后触发的技能Id
    /// </summary>
    public const int SkillHitAfterSkillId = 25;
    /// <summary>
    /// 当前buff层数
    /// </summary>
    public const int BuffRealStack = 26;
    /// <summary>
    /// XX是否是某职业
    /// </summary>
    public const int PetClass = 27;
    /// <summary>
    /// XX是否是某种族
    /// </summary>
    public const int PetType = 28;
    /// <summary>
    /// Buff拥有者累计受到的伤害大于最大生命百分比
    /// </summary>
    public const int AccDmgedMoreThanMaxHpRate = 29;
}

public class BuffTriggerFuncType
{
    /// <summary>
    /// 通用技能命中效果
    /// </summary>
    public const int SkillEffect = 1;
    /// <summary>
    /// 改变buff拥有者受到的伤害
    /// </summary>
    public const int ChangeDamagedValue = 2;
    /// <summary>
    /// 给与XX累计值的（伤害、治疗）
    /// </summary>
    public const int UseStorageToOne = 3;
    /// <summary>
    /// 改变buff拥有者造成的伤害
    /// </summary>
    public const int ChangeDamageValue = 4;
    /// <summary>
    /// 移除当前buff
    /// </summary>
    public const int RemoveCurBuff = 5;
    /// <summary>
    /// 中止技能
    /// </summary>
    public const int AbortSkill = 6;
    /// <summary>
    /// 反击
    /// </summary>
    public const int CounterHit = 7;
    /// <summary>
    /// 技能命中总伤害加入到累计值
    /// </summary>
    public const int StorageSkillTotalDmg = 8;
    /// <summary>
    /// 改变buff拥有者受到的治疗
    /// </summary>
    public const int ChangeCuredValue = 9;
    /// <summary>
    /// 改变buff拥有者造成的治疗
    /// </summary>
    public const int ChangeCureValue = 10;
    /// <summary>
    /// 转移此buff
    /// </summary>
    public const int TransferBuff = 11;
    /// <summary>
    /// 波动buff拥有者造成的伤害
    /// </summary>
    public const int FluctuateDamageValue = 12;
    /// <summary>
    /// 转移buff拥有者受到的伤害
    /// </summary>
    public const int TransferDamagedValue = 13;
    /// <summary>
    /// 消耗身份1最大生命对身份2列表造成伤害，根据造成的伤害在n秒后回复自身一定血量
    /// </summary>
    public const int UseMaxHpToDmg = 14;
}

public class BuffTriggerTargetConditionType
{
    /// <summary>
    /// 阵容
    /// </summary>
    public const int Camp = 1;
}

public class BuffTriggerManager : Singleton<BuffTriggerManager>
{
    private Dictionary<int, Stack<BuffTriggerTime_Base>> _timePool = new Dictionary<int, Stack<BuffTriggerTime_Base>>();
    private Dictionary<int, Stack<BuffTriggerCondition_Base>> _conditionPool = new Dictionary<int, Stack<BuffTriggerCondition_Base>>();
    private Dictionary<int, Stack<BuffTriggerFunc_Base>> _funcPool = new Dictionary<int, Stack<BuffTriggerFunc_Base>>();
    private Dictionary<int, Stack<BuffTriggerTargetCondition_Base>> _targetConditionPool = new Dictionary<int, Stack<BuffTriggerTargetCondition_Base>>();

    private BuffTriggerTime_Base InstanceTime(int type)
    {
        switch (type)
        {
            case BuffTriggerTimeType.BuffMaxStack:
                return new BuffTriggerTime_BuffMaxStack();
            case BuffTriggerTimeType.BeSkillDamagedBefore:
                return new BuffTriggerTime_BeSkillDamagedBefore();
            case BuffTriggerTimeType.SkillKillEnemy:
                return new BuffTriggerTime_SkillKillEnemy();
            case BuffTriggerTimeType.UseSkill:
                return new BuffTriggerTime_UseSkill();
            case BuffTriggerTimeType.SufferFatal:
                return new BuffTriggerTime_SufferFatal();
            case BuffTriggerTimeType.BuffDispose:
                return new BuffTriggerTime_BuffDispose();
            case BuffTriggerTimeType.Killed:
                return new BuffTriggerTime_Killed();
            case BuffTriggerTimeType.SkillDamageBefore:
                return new BuffTriggerTime_SkillDamageBefore();
            case BuffTriggerTimeType.CurHpChange:
                return new BuffTriggerTime_CurHpChange();
            case BuffTriggerTimeType.SkillHitAfter:
                return new BuffTriggerTime_SkillHitAfter();
            case BuffTriggerTimeType.AttachControlBuffBefore:
                return new BuffTriggerTime_AttachControlBuffBefore();
            case BuffTriggerTimeType.BeDamagedAfter:
                return new BuffTriggerTime_BeDamagedAfter();
            case BuffTriggerTimeType.BuffRemoveBefore:
                return new BuffTriggerTime_BuffRemoveBefore();
            case BuffTriggerTimeType.PetOnBattle:
                return new BuffTriggerTime_OnBattle();
            case BuffTriggerTimeType.BeSkillCuredPre:
                return new BuffTriggerTime_BeSkillCuredPre();
            case BuffTriggerTimeType.SkillCurePre:
                return new BuffTriggerTime_SkillCurePre();
            case BuffTriggerTimeType.BeSkillCuredPost:
                return new BuffTriggerTime_BeSkillCuredPost();
            case BuffTriggerTimeType.SkillCurePost:
                return new BuffTriggerTime_SkillCurePost();
            case BuffTriggerTimeType.TryAttachControlBuffBefore:
                return new BuffTriggerTime_TryAttachControlBuffBefore();
            case BuffTriggerTimeType.BeCritDamagedAfter:
                return new BuffTriggerTime_BeCritDamagedAfter();
            case BuffTriggerTimeType.Init:
                return new BuffTriggerTime_Init();
            case BuffTriggerTimeType.SummonDie:
                return new BuffTriggerTime_SummonDie();
            case BuffTriggerTimeType.BuffOverlap:
                return new BuffTriggerTime_BuffOverlap();
            case BuffTriggerTimeType.ShieldAddPre:
                return new BuffTriggerTime_ShieldAddPre();
            case BuffTriggerTimeType.ShieldRemovePost:
                return new BuffTriggerTime_ShieldRemovePost();
            case BuffTriggerTimeType.ShieldAddFirst:
                return new BuffTriggerTime_ShieldAddFirst();
            case BuffTriggerTimeType.ShieldRemoveLast:
                return new BuffTriggerTime_ShieldRemoveLast();
            case BuffTriggerTimeType.RebornFromFakeDie:
                return new BuffTriggerTime_RebornFromFakeDie();
            case BuffTriggerTimeType.CritDamagePost:
                return new BuffTriggerTime_CritDamagePost();
            case BuffTriggerTimeType.MissPost:
                return new BuffTriggerTime_MissPost();
            case BuffTriggerTimeType.KillEnemy:
                return new BuffTriggerTime_KillEnemy();
            default:
                Log.Error("配置了不支持的buff触发时机：" + type);
                return null;
        }
    }

    private BuffTriggerCondition_Base InstanceCondition(int type)
    {
        switch (type)
        {
            case BuffTriggerConditionType.Odds:
                return new BuffTriggerCondition_Odds();
            case BuffTriggerConditionType.Cd:
                return new BuffTriggerCondition_Cd();
            case BuffTriggerConditionType.OwnSpecialState:
                return new BuffTriggerCondition_OwnSpecialState();
            case BuffTriggerConditionType.Times:
                return new BuffTriggerCondition_Times();
            case BuffTriggerConditionType.BeDamagedTimes:
                return new BuffTriggerCondition_BeDamagedTimes();
            case BuffTriggerConditionType.CurSkillId:
                return new BuffTriggerCondition_CurSkillId();
            case BuffTriggerConditionType.IsBuffReleaser:
                return new BuffTriggerCondition_IsBuffReleaser();
            case BuffTriggerConditionType.OwnBuffKind:
                return new BuffTriggerCondition_OwnBuffKind();
            case BuffTriggerConditionType.BeDamagedCompareMaxHpRate:
                return new BuffTriggerCondition_BeDamagedCompareMaxHpRate();
            case BuffTriggerConditionType.CurHpRate:
                return new BuffTriggerCondition_CurHpRate();
            case BuffTriggerConditionType.Restraint:
                return new BuffTriggerCondition_Restraint();
            case BuffTriggerConditionType.BattleIndex:
                return new BuffTriggerCondition_BattleIndex();
            case BuffTriggerConditionType.CurSkillKind:
                return new BuffTriggerCondition_CurSkillKind();
            case BuffTriggerConditionType.SameCamp:
                return new BuffTriggerCondition_SameCamp();
            case BuffTriggerConditionType.IsPlayer:
                return new BuffTriggerCondition_IsPlayer();
            case BuffTriggerConditionType.OwnBuff:
                return new BuffTriggerCondition_OwnBuff();
            case BuffTriggerConditionType.Level:
                return new BuffTriggerCondition_Level();
            case BuffTriggerConditionType.SkillLevel:
                return new BuffTriggerCondition_SkillLevel();
            case BuffTriggerConditionType.OwnShield:
                return new BuffTriggerCondition_OwnShield();
            case BuffTriggerConditionType.NotOwnBuff:
                return new BuffTriggerCondition_NotOwnBuff();
            case BuffTriggerConditionType.HasTargetAround:
                return new BuffTriggerCondition_HasTargetAround();
            case BuffTriggerConditionType.IsSummonFull:
                return new BuffTriggerCondition_IsSummonFull();
            case BuffTriggerConditionType.CurSkillKindNot:
                return new BuffTriggerCondition_CurSkillKindNot();
            case BuffTriggerConditionType.UsingNonGeneralSkill:
                return new BuffTriggerCondition_UsingNonGeneralSkill();
            case BuffTriggerConditionType.SkillHitAfterSkillId:
                return new BuffTriggerCondition_SkillHitAfterSkillId();
            case BuffTriggerConditionType.BuffRealStack:
                return new BuffTriggerCondition_BuffRealStack();
            case BuffTriggerConditionType.PetClass:
                return new BuffTriggerCondition_PetClass();
            case BuffTriggerConditionType.PetType:
                return new BuffTriggerCondition_PetType();
            case BuffTriggerConditionType.AccDmgedMoreThanMaxHpRate:
                return new BuffTriggerCondition_AccDmgedMoreThanMaxHpRate();
            default:
                return null;
        }
    }

    private BuffTriggerFunc_Base InstanceFunc(int type)
    {
        switch (type)
        {
            case BuffTriggerFuncType.SkillEffect:
                return new BuffTriggerFunc_SkillEffect();
            case BuffTriggerFuncType.ChangeDamagedValue:
                return new BuffTriggerFunc_ChangeDamagedValue();
            case BuffTriggerFuncType.UseStorageToOne:
                return new BuffTriggerFunc_UseStorageToOne();
            case BuffTriggerFuncType.ChangeDamageValue:
                return new BuffTriggerFunc_ChangeDamageValue();
            case BuffTriggerFuncType.RemoveCurBuff:
                return new BuffTriggerFunc_RemoveCurBuff();
            case BuffTriggerFuncType.AbortSkill:
                return new BuffTriggerFunc_AbortSkill();
            case BuffTriggerFuncType.CounterHit:
                return new BuffTriggerFunc_CounterHit();
            case BuffTriggerFuncType.StorageSkillTotalDmg:
                return new BuffTriggerFunc_StorageSkillTotalDmg();
            case BuffTriggerFuncType.ChangeCuredValue:
                return new BuffTriggerFunc_ChangeCuredValue();
            case BuffTriggerFuncType.ChangeCureValue:
                return new BuffTriggerFunc_ChangeCureValue();
            case BuffTriggerFuncType.TransferBuff:
                return new BuffTriggerFunc_TransferBuff();
            case BuffTriggerFuncType.FluctuateDamageValue:
                return new BuffTriggerFunc_FluctuateDamageValue();
            case BuffTriggerFuncType.TransferDamagedValue:
                return new BuffTriggerFunc_TransferDamagedValue();
            case BuffTriggerFuncType.UseMaxHpToDmg:
                return new BuffTriggerFunc_UseMaxHpToDmg();
            default:
                return null;
        }
    }

    private BuffTriggerTargetCondition_Base InstanceTargetCondition(int type)
    {
        switch (type)
        {
            case BuffTriggerTargetConditionType.Camp:
                return new BuffTriggerTargetCondition_Camp();
            default:
                return null;
        }
    }


    #region 触发时机
    public BuffTriggerTime_Base ObtainTime(int type, BuffTriggerContext context, BuffBase buffBase, BuffTrigger buffTrigger, Action triggerAction)
    {
        BuffTriggerTime_Base triggerTime;
        lock (_timePool)
        {
            if (_timePool.TryGetValue(type, out Stack<BuffTriggerTime_Base> stack) && stack.Count > 0)
            {
                triggerTime = stack.Pop();
            }
            else
            {
                triggerTime = InstanceTime(type);
            }
            triggerTime.Init(type, context, buffBase, buffTrigger, triggerAction);
        }
        return triggerTime;
    }

    public void FreeTime(BuffTriggerTime_Base triggerTime)
    {
        triggerTime.Dispose();
        int type = triggerTime.TimeType;
        lock (_timePool)
        {
            if (!_timePool.TryGetValue(type, out Stack<BuffTriggerTime_Base> stack))
            {
                stack = new Stack<BuffTriggerTime_Base>();
                _timePool.Add(type, stack);
            }
            stack.Push(triggerTime);
        }
    }
    #endregion


    #region 触发条件
    public List<BuffTriggerCondition_Base> ObtainConditionList(List<List<float>> argsList, BuffTriggerContext context, BuffBase buffBase, BuffTrigger buffTrigger)
    {
        List<BuffTriggerCondition_Base> list = new List<BuffTriggerCondition_Base>();
        for (var i = 0; i < argsList.Count; i++)
        {
            list.Add(ObtainCondition(argsList[i], context, buffBase, buffTrigger));
        }
        return list;
    }

    public BuffTriggerCondition_Base ObtainCondition(List<float> args, BuffTriggerContext context, BuffBase buffBase, BuffTrigger buffTrigger)
    {
        BuffTriggerCondition_Base condition;
        int type = (int)args[0];
        lock (_conditionPool)
        {
            if (_conditionPool.TryGetValue(type, out Stack<BuffTriggerCondition_Base> stack) && stack.Count > 0)
            {
                condition = stack.Pop();
            }
            else
            {
                condition = InstanceCondition(type);
            }
        }
        condition.Init(args, context, buffBase, buffTrigger);
        return condition;
    }

    public void FreeConditionList(List<BuffTriggerCondition_Base> list)
    {
        foreach (var condition in list)
        {
            FreeCondition(condition);
        }
        list.Clear();
    }

    public void FreeCondition(BuffTriggerCondition_Base condition)
    {
        condition.Dispose();
        int type = condition.ConditionType;
        lock (_conditionPool)
        {
            if (!_conditionPool.TryGetValue(type, out Stack<BuffTriggerCondition_Base> stack))
            {
                stack = new Stack<BuffTriggerCondition_Base>();
                _conditionPool.Add(type, stack);
            }
            stack.Push(condition);
        }
    }
    #endregion


    #region 触发效果
    public List<BuffTriggerFunc_Base> ObtainFuncList(List<List<float>> argsList, BuffTriggerContext context, BuffBase buffBase, BuffTrigger buffTrigger)
    {
        List<BuffTriggerFunc_Base> list = new List<BuffTriggerFunc_Base>();
        for (var i = 0; i < argsList.Count; i++)
        {
            list.Add(ObtainFunc(argsList[i], context, buffBase, buffTrigger));
        }
        return list;
    }

    public BuffTriggerFunc_Base ObtainFunc(List<float> args, BuffTriggerContext context, BuffBase buffBase, BuffTrigger buffTrigger)
    {
        BuffTriggerFunc_Base func;
        int type = (int)args[0];
        lock (_funcPool)
        {
            if (_funcPool.TryGetValue(type, out Stack<BuffTriggerFunc_Base> stack) && stack.Count > 0)
            {
                func = stack.Pop();
            }
            else
            {
                func = InstanceFunc(type);
            }
        }
        func.Init(args, context, buffBase, buffTrigger);
        return func;
    }

    public void FreeFuncList(List<BuffTriggerFunc_Base> list)
    {
        foreach (var func in list)
        {
            FreeFunc(func);
        }
        list.Clear();
    }

    public void FreeFunc(BuffTriggerFunc_Base func)
    {
        func.Dispose();
        int type = func.FuncType;
        lock (_funcPool)
        {
            if (!_funcPool.TryGetValue(type, out Stack<BuffTriggerFunc_Base> stack))
            {
                stack = new Stack<BuffTriggerFunc_Base>();
                _funcPool.Add(type, stack);
            }
            stack.Push(func);
        }
    }
    #endregion


    #region 目标条件
    public List<BuffTriggerTargetCondition_Base> ObtainTargetConditionList(List<List<int>> argsList, BuffTrigger buffTrigger)
    {
        List<BuffTriggerTargetCondition_Base> list = new List<BuffTriggerTargetCondition_Base>();
        for (var i = 0; i < argsList.Count; i++)
        {
            list.Add(ObtainTargetCondition(argsList[i], buffTrigger));
        }
        return list;
    }

    public BuffTriggerTargetCondition_Base ObtainTargetCondition(List<int> args, BuffTrigger buffTrigger)
    {
        BuffTriggerTargetCondition_Base condition;
        int type = args[0];
        lock (_targetConditionPool)
        {
            if (_targetConditionPool.TryGetValue(type, out Stack<BuffTriggerTargetCondition_Base> stack) && stack.Count > 0)
            {
                condition = stack.Pop();
            }
            else
            {
                condition = InstanceTargetCondition(type);
            }
        }
        condition.Init(args, buffTrigger);
        return condition;
    }

    public void FreeTargetConditionList(List<BuffTriggerTargetCondition_Base> list)
    {
        foreach (var condition in list)
        {
            FreeTargetCondition(condition);
        }
        list.Clear();
    }

    public void FreeTargetCondition(BuffTriggerTargetCondition_Base condition)
    {
        condition.Dispose();
        int type = condition.ConditionType;
        lock (_targetConditionPool)
        {
            if (!_targetConditionPool.TryGetValue(type, out Stack<BuffTriggerTargetCondition_Base> stack))
            {
                stack = new Stack<BuffTriggerTargetCondition_Base>();
                _targetConditionPool.Add(type, stack);
            }
            stack.Push(condition);
        }
    }
    #endregion
}
