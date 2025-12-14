using ETModel;
using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.Core.Singleton;
using System.Collections.Generic;

/// <summary>
/// 光环类型
/// </summary>
public enum HaloType
{
    /// <summary>
    /// 目标进入范围生效，出范围失效
    /// </summary>
    TargetEnter,
    /// <summary>
    /// 目标死亡生效
    /// </summary>
    TargetDead,
    /// <summary>
    /// 目标被击杀
    /// </summary>
    TargetKilled,
}


public class HaloManager : Singleton<HaloManager>
{
    #region 光环
    private Dictionary<HaloType, Stack<Halo_Base>> _pool = new Dictionary<HaloType, Stack<Halo_Base>>();
    public Halo_Base Obtain(HaloType haloType)
    {
        Halo_Base halo;
        lock (_pool)
        {
            if (_pool.TryGetValue(haloType, out Stack<Halo_Base> stack) && stack.Count > 0)
            {
                halo = stack.Pop();
            }
            else
            {
                halo = InstanceHalo(haloType);
            }
        }
        return halo;
    }

    public void Free(Halo_Base halo)
    {
        HaloType haloType = halo.HaloType;
        lock (_pool)
        {
            if (!_pool.TryGetValue(haloType, out Stack<Halo_Base> stack))
            {
                stack = new Stack<Halo_Base>();
                _pool.Add(haloType, stack);
            }
            stack.Push(halo);
        }
    }

    private Halo_Base InstanceHalo(HaloType haloType)
    {
        switch (haloType)
        {
            case HaloType.TargetEnter:
                return new Halo_TargetEnter();
            case HaloType.TargetDead:
                return new Halo_TargetDead();
            case HaloType.TargetKilled:
                return new Halo_TargetKilled();
            default:
                Log.Error("配置了无法识别的技能光环类型：" + haloType);
                break;
        }
        return null;
    }
    #endregion


    #region 配置
    public PetSkillHaloConfig GetConfig(int haloConfigId)
    {
        return LogicConfigManager.Instance.PetSkillHaloConfig_id[haloConfigId];
    }
    #endregion
}
