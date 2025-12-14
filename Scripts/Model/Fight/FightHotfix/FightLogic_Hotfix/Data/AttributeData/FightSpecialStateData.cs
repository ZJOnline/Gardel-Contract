// 战斗特殊状态

using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using System;
using System.Collections.Generic;
using System.ComponentModel;

//与FightSpecialState配置对应
public enum FightSpecialStateEnum
{
    [Description("昏睡")]
    Sleep = 1,
    [Description("石化")]
    Petrify = 2,
    [Description("眩晕")]
    Dizzy = 3,
    [Description("麻痹")]
    Palsy = 4,
    [Description("冰冻")]
    Freeze = 5,
    [Description("重伤")]
    SeriousInjury = 6,
    [Description("沉默")]
    Silence = 7,
    [Description("失明")]
    Blind = 8,
    [Description("束缚")]
    Constraint = 9,
    [Description("免死")]
    DeathFree = 10,
    [Description("免伤")]
    DamageFree = 11,
    [Description("禁锢")]
    Banishment = 12,
    [Description("免控")]
    ControlFree = 13,
    [Description("魅惑")]
    Enchantment = 14,
    [Description("护盾")] //纯用来护盾飘字
    Shield = 15,
    [Description("感电")]
    Electric = 16,
    [Description("恐惧")]
    Fear = 17,
}


public class FightSpecialStateData
{
    private Dictionary<int, int> _stateDic = new Dictionary<int, int>();

    private bool _canPath = true;
    private bool _canUseNormalSkill = true;
    private bool _canUseSkill = true;
    private bool _canBeSelected = true;
    private bool _canBeDmged = true;
    private bool _isPauseAnimation = false;
    private bool _isPauseSkillCd = false;
    private bool _isException = false;


    private static FightSpecialState GetConfig(FightSpecialStateEnum stateEnum)
    {
        return GetConfig((int)stateEnum);
    }

    private static FightSpecialState GetConfig(int stateEnum)
    {
        return LogicConfigManager.Instance.FightSpecialState_id[stateEnum];
    }

    public void AddState(int stateEnum, int count)
    {
        if (_stateDic.TryGetValue(stateEnum, out int value))
        {
            _stateDic[stateEnum] = value + count;
        }
        else
        {
            _stateDic.Add(stateEnum, count);
        }
        UpdateState();
    }

    public void RemoveState(int stateEnum, int count)
    {
        if (_stateDic.TryGetValue(stateEnum, out int value))
        {
            int final = value - count;
            if (final > 0)
            {
                _stateDic[stateEnum] = final;
            }
            else
            {
                _stateDic.Remove(stateEnum);
            }
        }
        UpdateState();
    }

    public bool HasState(int stateEnum)
    {
        if (_stateDic.TryGetValue(stateEnum, out int value))
        {
            return value > 0;
        }
        return false;
    }

    private void UpdateState()
    {
        _canPath = CheckCanPath();
        _canUseNormalSkill = CheckCanUseNormalAttack();
        _canUseSkill = CheckCanUseSkill();
        _canBeSelected = CheckCanBeSelected();
        _canBeDmged = CheckCanBeDmged();
        _isPauseAnimation = CheckIsPauseAnimation();
        _isPauseSkillCd = CheckIsPauseSkillCd();
        _isException = !_canPath && !_canUseNormalSkill && !_canUseSkill;
    }

    private bool CheckCanPath()
    {
        return CheckAction1((config) => { return config.canpath; });
    }

    private bool CheckCanUseNormalAttack()
    {
        return CheckAction1((config) => { return config.canusenormalattack; });
    }

    private bool CheckCanUseSkill()
    {
        return CheckAction1((config) => { return config.canuseskill; });
    }

    /// <summary>
    /// 能否被技能选中
    /// </summary>
    /// <returns></returns>
    private bool CheckCanBeSelected()
    {
        return CheckAction1((config) => { return config.canbeselected ; });
    }

    private bool CheckCanBeDmged()
    {
        return CheckAction1((config) => { return config.canbedmged; });
    }

    private bool CheckIsPauseAnimation()
    {
        return CheckAction2((config) => { return config.ispauseanimation; });
    }

    private bool CheckIsPauseSkillCd()
    {
        return CheckAction2((config) => { return config.ispauseskillcd; });
    }

    /// <summary>
    /// 其中一个为False即为False
    /// </summary>
    /// <param name="action"></param>
    /// <returns></returns>
    public bool CheckAction1(Func<FightSpecialState, bool> action)
    {
        FightSpecialState config;
        foreach (var state in _stateDic)
        {
            config = GetConfig(state.Key);
            if (!action(config))
            {
                return false;
            }
        }
        return true;
    }

    /// <summary>
    /// 其中一个为True则为True
    /// </summary>
    /// <param name="action"></param>
    /// <returns></returns>
    public bool CheckAction2(Func<FightSpecialState, bool> action)
    {
        FightSpecialState config;
        foreach (var state in _stateDic)
        {
            config = GetConfig(state.Key);
            if (action(config))
            {
                return true;
            }
        }
        return false;
    }

    public bool CanPath => _canPath;
    public bool CanUseNormalSkill => _canUseNormalSkill;
    public bool CanUseSkill => _canUseSkill;
    public bool CanBeSelected => _canBeSelected;
    public bool CanBeDmged => _canBeDmged;
    public bool IsPauseAnimation => _isPauseAnimation;
    public bool IsPauseSkillCd => _isPauseSkillCd;
    public bool IsException => _isException;

#if UNITY_EDITOR
    public Dictionary<int, int> StateDic => _stateDic;
#endif
}
