using Excel;
using FightLogic_Hotfix;
using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.Core.Singleton;

public class BuffManager : Singleton<BuffManager>
{
    private Pool<BuffBase> _pool = new Pool<BuffBase>();
    public BuffBase Create()
    {
        return _pool.Obtain();
    }

    public void Reclaim(BuffBase buff)
    {
        _pool.Free(buff);
    }

    public BuffConfig GetBuffConfig(int configId)
    {
        return LogicConfigManager.Instance.BuffConfig_id[configId];
    }

    public BuffCondition GetBuffConditionCfg(int configId)
    {
        return LogicConfigManager.Instance.BuffCondition_id[configId];
    }
}
