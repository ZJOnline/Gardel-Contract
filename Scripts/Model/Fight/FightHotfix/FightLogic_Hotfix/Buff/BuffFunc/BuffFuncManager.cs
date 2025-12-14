using ETModel;
using FightLogic_Hotfix.Scripts.Core.Singleton;
using System.Collections.Generic;

public static class BuffFuncType
{
    /// <summary>
    /// 从尸体召唤
    /// </summary>
    public const int SummonFromCorpse = 1;
    /// <summary>
    /// 灵魂链接战场上属性最高的宠物，分摊受到的伤害
    /// </summary>
    public const int SoulChain = 2;
    /// <summary>
    /// 根据活动boss伤害，添加buff
    /// </summary>
    public const int AddBuffByBossDmg = 3;
    /// <summary>
    /// 对决
    /// </summary>
    public const int Duel = 4;
    /// <summary>
    /// 共享生命
    /// </summary>
    public const int ShareHp = 5;
    /// <summary>
    /// 假死
    /// </summary>
    public const int FakeDead = 6;
    /// <summary>
    /// 变X点属性1时，改变Y点属性2
    /// </summary>
    public const int ChangeProperty = 7;
    /// <summary>
    /// 活动boss属性成长
    /// </summary>
    public const int ActivityBossGrowth = 8;
    /// <summary>
    /// 储存buff拥有者的XX值(XX由值类型决定)，按目标分别储存
    /// </summary>
    public const int StorageValueIndividual = 9;
    /// <summary>
    /// 储存buff期间目标的总XX(XX由类型决定)，所有目标的储存在一起
    /// </summary>
    public const int StorageValueTogether = 10;
    /// <summary>
    /// 根据与buff释放者距离，buff释放者对buff拥有者添加另一个buff
    /// </summary>
    public const int AddBuffByDistance = 11;
    /// <summary>
    /// buff拥有者攻击buff释放者时，减少命中率
    /// </summary>
    public const int ReduceOwnerAccuracy = 12;
}

public class BuffFuncManager : Singleton<BuffFuncManager>
{
    private Dictionary<int, Stack<BuffFuncBase>> _pool = new Dictionary<int, Stack<BuffFuncBase>>();


    private BuffFuncBase InstanceBuffFunc(int type)
    {
        switch (type)
        {
            case BuffFuncType.SummonFromCorpse:
                return new BuffFunc_SummonFromCorpse();
            case BuffFuncType.SoulChain:
                return new BuffFunc_SoulChain();
            case BuffFuncType.AddBuffByBossDmg:
                return new BuffFunc_AddBuffByBossDmg();
            case BuffFuncType.Duel:
                return new BuffFunc_Duel();
            case BuffFuncType.ShareHp:
                return new BuffFunc_ShareHp();
            case BuffFuncType.FakeDead:
                return new BuffFunc_FakeDead();
            case BuffFuncType.ChangeProperty:
                return new BuffFunc_ChangeProperty();
            case BuffFuncType.ActivityBossGrowth:
                return new BuffFunc_ActivityBuffGrowth();
            case BuffFuncType.StorageValueIndividual:
                return new BuffFunc_StorageValueIndividual();
            case BuffFuncType.StorageValueTogether:
                return new BuffFunc_StorageValueTogether();
            case BuffFuncType.AddBuffByDistance:
                return new BuffFunc_AddBuffByDistance();
            case BuffFuncType.ReduceOwnerAccuracy:
                return new BuffFunc_ReduceOwnerAccuracy();
            default:
                Log.Error("配置了无法识别的Buff效果类型：" + type);
                break;
        }
        return null;
    }


    public List<BuffFuncBase> ObtainList(BuffBase buff, List<List<float>> argsList, int times)
    {
        List<BuffFuncBase> list = new List<BuffFuncBase>();
        for (var i = 0; i < argsList.Count; i++)
        {
            list.Add(Obtain(buff, argsList[i], times));
        }
        return list;
    }

    public BuffFuncBase Obtain(BuffBase buff, List<float> args, int times)
    {
        BuffFuncBase buffFunc;
        lock (_pool)
        {
            int type = (int)args[0];
            if (_pool.TryGetValue(type, out Stack<BuffFuncBase> stack) && stack.Count > 0)
            {
                buffFunc = stack.Pop();
            }
            else
            {
                buffFunc = InstanceBuffFunc(type);
            }
            buffFunc.Init(buff, args, times);
        }
        return buffFunc;
    }

    public void FreeList(List<BuffFuncBase> list)
    {
        foreach (var BuffFuncBase in list)
        {
            Free(BuffFuncBase);
        }
        list.Clear();
    }

    public void Free(BuffFuncBase buffFunc)
    {
        lock(_pool)
        {
            buffFunc.Dispose();
            int type = buffFunc.BuffFuncType;
            if (!_pool.TryGetValue(type, out Stack<BuffFuncBase> stack))
            {
                stack = new Stack<BuffFuncBase>();
                _pool.Add(type, stack);
            }
            stack.Push(buffFunc);
        }
    }


}
