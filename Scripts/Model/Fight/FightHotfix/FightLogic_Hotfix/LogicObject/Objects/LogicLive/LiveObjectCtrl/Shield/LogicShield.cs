using Excel;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;

public class ShieldData
{
    public int configId;
    public LogicLiveObject attacker;
}

public enum ShieldInitHpType
{
    Infinit = 1,//无限
    AttackerMaxHpRate = 2,//施法者最大血量比例
    SelfMaxHpRate = 3,//自身最大血量比例
    AttackerAtkRate = 4,//施法者攻击力比例
}

public class LogicShield
{
    private LogicShieldCtrl _shieldCtrl;
    private ShieldData _shieldData;
    private PetSkillShieldConfig _config;

    private List<ShieldEffect_Base> _brokenEffectList;
    private List<ShieldEffect_Base> _timeoutEffectList;

    private bool _isFinish;
    private Fix64 _tick;
    private Fix64 _remainHp;
    private Fix64 _reduceRate;
    private Fix64 _convertHpRate;

    public void Init(LogicShieldCtrl ctrl, ShieldData data)
    {
        _shieldCtrl = ctrl;
        _shieldData = data;
        _config = ShieldManager.Instance.GeShieldConfig(data.configId);
        _reduceRate = (Fix64)_config.reducerate;
        _convertHpRate = (Fix64)_config.converthprate;
        InitEffect();
        Reset();
    }

    public void Reset()
    {
        _isFinish = false;
        _tick = (Fix64)_config.duration;
        InitRemainHp();
    }

    private void InitRemainHp()
    {
        switch ((ShieldInitHpType)_config.inithptype)
        {
            case ShieldInitHpType.Infinit:
                _remainHp = -Fix64.One;
                break;
            case ShieldInitHpType.AttackerMaxHpRate:
                _remainHp = _shieldData.attacker.MaxHp * _config.inithprate;
                break;
            case ShieldInitHpType.SelfMaxHpRate:
                _remainHp = _shieldCtrl.LogicLiveObject.MaxHp * _config.inithprate;
                break;
            case ShieldInitHpType.AttackerAtkRate:
                _remainHp = _shieldData.attacker.GetAttribute(AttributeEnum.Attack) * _config.inithprate;
                break;
        }
    }

    public void Dispose()
    {
        DisposeEffect();
    }

    public bool Update(Fix64 deltaTime)
    {
        UpdateDuration(deltaTime);
        return _isFinish;
    }

    private void UpdateDuration(Fix64 deltaTime)
    {
        if (_tick > Fix64.Zero)
        {
            _tick -= deltaTime;
            if (_tick <= Fix64.Zero)
            {
                DoTimeOutEffect();
                _isFinish = true;
            }
        }
    }


    public Fix64 ShieldDmg(Fix64 damage)
    {
        //吸收
        damage = ReduceDmg(damage);
        //转化
        damage = ConvertDmg(damage);
        if (_remainHp == Fix64.Zero)
        {
            DoBrokenEffect();
            _isFinish = true;
        }
        return damage;
    }

    private Fix64 ReduceDmg(Fix64 damage)
    {
        if (_reduceRate > Fix64.Zero)
        {
            Fix64 reduceDmg = damage * _reduceRate;
            reduceDmg = CalculateRealReduceDmg(reduceDmg);
            damage -= reduceDmg;

        }
        return damage;
    }

    private Fix64 ConvertDmg(Fix64 damage)
    {
        if (_convertHpRate > Fix64.Zero)
        {
            Fix64 convertDmg = damage * _convertHpRate;
            convertDmg = CalculateRealReduceDmg(convertDmg);
            _shieldCtrl.LogicLiveObject.Cured(convertDmg, FIGHT_HUD_TYPE.Cure, _shieldCtrl.LogicLiveObject);
            damage -= convertDmg;
        }
        return damage;
    }

    /// <summary>
    /// 返回实际吸收的血量
    /// </summary>
    /// <param name="reduceDmg"></param>
    /// <returns></returns>
    private Fix64 CalculateRealReduceDmg(Fix64 reduceDmg)
    {
        Fix64 realReduceDmg;
        if (_remainHp < Fix64.Zero)
        {
            realReduceDmg = reduceDmg;
        }
        else
        {
            if (_remainHp >= reduceDmg)
            {
                realReduceDmg = reduceDmg;
                _remainHp -= reduceDmg;
            }
            else
            {
                realReduceDmg = _remainHp;
                _remainHp = Fix64.Zero;
            }
        }
        return realReduceDmg;
    }

    private void InitEffect()
    {
        _brokenEffectList = ShieldManager.Instance.ObtainEffects(this, _config.brokeneffect);
        _timeoutEffectList = ShieldManager.Instance.ObtainEffects(this, _config.timeouteffect);
    }

    private void DisposeEffect()
    {
        ShieldManager.Instance.FreeEffects(_brokenEffectList);
        _brokenEffectList = null;
        ShieldManager.Instance.FreeEffects(_timeoutEffectList);
        _timeoutEffectList = null;
    }

    /// <summary>
    /// 打破效果
    /// </summary>
    private void DoBrokenEffect()
    {
        if (_brokenEffectList == null)
            return;
        for (var i = 0; i < _brokenEffectList.Count; i++)
        {
            _brokenEffectList[i].Do();
        }
    }

    /// <summary>
    /// 时间到效果
    /// </summary>
    private void DoTimeOutEffect()
    {
        if (_timeoutEffectList == null)
            return;
        for (var i = 0; i < _timeoutEffectList.Count; i++)
        {
            _timeoutEffectList[i].Do();
        }
    }

    public int ShieldConfigId => _config.id;
    public PetSkillShieldConfig ShieldConfig => _config;
    public ShieldData Data => _shieldData;

    public LogicLiveObject Owner => _shieldCtrl.LogicLiveObject;
    public Fix64 RemainHp => _remainHp;
}
