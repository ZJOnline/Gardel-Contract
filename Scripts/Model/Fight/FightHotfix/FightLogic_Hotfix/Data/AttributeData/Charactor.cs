using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;

public class Charactor
{
    private FightData _fightData;
    private FightSpecialStateData _fightSpecialStateData;

    public Charactor(LogicLiveObject owner, Fix64 curHp, Dictionary<AttributeEnum, Fix64> attrValueDic)
    {
        _fightData = new FightData(owner, curHp, attrValueDic);
        _fightSpecialStateData = new FightSpecialStateData();
    }

    public void Dispose()
    {
        _fightData.Dispose();
        _fightData = null;
        _fightSpecialStateData = null;
    }

    #region 属性
    public bool IsInfiniteHp { get => _fightData.IsInfiniteHp; set => _fightData.IsInfiniteHp = value; }
    public void SetCurHp(Fix64 curHp)
    {
        //免死
        if (curHp <= Fix64.Zero)
        {
            if (HasSpecialState(FightSpecialStateEnum.DeathFree))
            {
                _fightData.SetCurHp(Fix64.One);
                return;
            }
        }
        _fightData.SetCurHp(curHp);
    }

    public void ChangeAttribute(AttributeEnum attrId, Fix64 changeValue, AttrParamEnum paramEnum, ChangeMaxHpEnum changeHpEnum)
    {
        _fightData.ChangeAttribute(attrId, changeValue, paramEnum, changeHpEnum);
    }

    public void SetAttribute(AttributeEnum attrId, Fix64 value)
    {
        _fightData.SetAttribute(attrId, value);
    }

    public void ChangeDisableMaxHp(Fix64 changeValue)
    {
        _fightData.ChangeDisableMaxHp(changeValue);
    }

    public Fix64 GetAttribute(AttributeEnum attrId)
    {
        return _fightData.GetAttribute(attrId);
    }

    public Fix64 GetAttributeValue(AttributeEnum attrId)
    {
        return _fightData.GetAttributeValue(attrId);
    }

    public Fix64 GetCombineAttribute(AttributeEnum attrId)
    {
        return _fightData.GetCombineAttribute(attrId);
    }

    public Dictionary<AttributeEnum, Fix64> GetBaseAttrDic()
    {
        return _fightData.GetBaseAttrDic();
    }


    public Fix64 CurHp => _fightData.CurHp;
    public Fix64 MaxHp => _fightData.MaxHp;
    public Fix64 InitMaxHp => _fightData.InitMaxHp;
    public Fix64 AvaiableMaxHp => _fightData.AvaiableMaxHp;
    public Fix64 Speed => _fightData.Speed;
    public Fix64 AttackSpeed => _fightData.AttackSpeed;
    #endregion

    #region 特殊状态
    public void AddSpecialState(int stateEnum, int count)
    {
        _fightSpecialStateData.AddState(stateEnum, count);
    }

    public void RemoveSpecialState(int stateEnum, int count)
    {
        _fightSpecialStateData.RemoveState(stateEnum, count);
    }

    public bool HasSpecialState(int stateEnum)
    {
        return _fightSpecialStateData.HasState(stateEnum);
    }

    public bool HasSpecialState(FightSpecialStateEnum stateEnum)
    {
        return HasSpecialState((int)stateEnum);
    }

    public bool CanPath_SpecialState => _fightSpecialStateData.CanPath;
    public bool CanUseNormalAttack_SpecialState => _fightSpecialStateData.CanUseNormalSkill;
    public bool CanUseSkill_SpecialState => _fightSpecialStateData.CanUseSkill;
    public bool CanSelect_SpecialState => _fightSpecialStateData.CanBeSelected;
    public bool CanBeDmged_SpecialState => _fightSpecialStateData.CanBeDmged;
    public bool IsPauseAnimation_SpecialState => _fightSpecialStateData.IsPauseAnimation;
    public bool IsPauseSkillCd_SpecialState => _fightSpecialStateData.IsPauseSkillCd;
    public bool IsException => _fightSpecialStateData.IsException;

    #endregion
}

