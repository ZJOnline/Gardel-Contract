using Excel;
using FightLogic_Hotfix;
using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.Core.Singleton;
using System.Collections.Generic;

public class ShieldEffectType
{
    public const int SkillEffect = 1;
    public const int ExplodeByShieldHp = 2;
}

public class ShieldManager : Singleton<ShieldManager>
{
    private Pool<LogicShield> _pool = new Pool<LogicShield>();
    public LogicShield Obtain()
    {
        return _pool.Obtain();
    }

    public void Free(LogicShield buff)
    {
        _pool.Free(buff);
    }

    public ShieldEffect_Base ObtainEffect(LogicShield logicShield, List<float> args)
    {
        int type = (int)args[0];
        ShieldEffect_Base effect = null;
        switch(type)
        {
            case ShieldEffectType.SkillEffect:
                effect = new ShieldEffect_SkillEffect();
                break;
            case ShieldEffectType.ExplodeByShieldHp:
                effect = new ShieldEffect_ExplodeByShieldHp();
                break;
        }
        effect.Init(logicShield, args);
        return effect;
    }

    public List<ShieldEffect_Base> ObtainEffects(LogicShield logicShield, List<List<float>> argsList)
    {
        if (argsList == null || argsList.Count == 0)
            return null;
        List<ShieldEffect_Base> list = new List<ShieldEffect_Base>();
        for(var i=0;i<argsList.Count;i++)
        {
            list.Add(ObtainEffect(logicShield, argsList[i]));
        }
        return list;
    }

    public void FreeEffects(List<ShieldEffect_Base> effectList)
    {
        if (effectList == null || effectList.Count == 0)
            return;
        for(var i=0;i<effectList.Count;i++)
        {
            effectList[i].Dispose();
        }
        effectList.Clear();
    }

    public PetSkillShieldConfig GeShieldConfig(int configId)
    {
        return LogicConfigManager.Instance.PetSkillShieldConfig_id[configId];
    }
}