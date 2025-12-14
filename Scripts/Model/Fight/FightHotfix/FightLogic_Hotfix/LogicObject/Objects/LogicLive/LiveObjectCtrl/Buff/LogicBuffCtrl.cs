using ETModel;
using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.LogicObject.LogicCtrl;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;

public class LogicBuffCtrl : LiveObjectCtrlBase
{
    private List<BuffBase> _buffList = new List<BuffBase>();
    private Dictionary<int, Fix64> _buffCdDic = new Dictionary<int, Fix64>();
    private Fix64 _tick;
    public LogicBuffCtrl(LogicLiveObject logicObject) : base(logicObject)
    {
    }

    internal override void OnReset()
    {
        _tick = Fix64.Zero;
    }

    protected override void OnDispose()
    {
        for (var i = _buffList.Count - 1; i >= 0; i--)
        {
            Remove(_buffList[i]);
        }
        _buffList.Clear();
        _buffCdDic.Clear();
    }



    protected override void OnUpdate(Fix64 deltaTime)
    {
        _tick += deltaTime;
        for (var i = _buffList.Count - 1; i >= 0 && i < _buffList.Count; i--)
        {
            if (_buffList[i].OnUpdate(deltaTime))
            {
                Remove(_buffList[i]);
            }
        }
    }

    public bool Attach(BuffData data, int count)
    {
        if (data.attacker == null)
            data.attacker = LogicLiveObject;
        if (!AttachPreHandler(data.configId))
            return false;
        BuffBase buffBase = GetBuff(data.configId);
        if (buffBase == null)
        {
            Create(data, count);
        }
        else
        {
            Overlap(buffBase, data, count);
        }
        AttachPostHandler(data, count);
        return true;
    }

    private bool AttachPreHandler(int buffConfigId)
    {
        BuffConfig buffConfig = BuffManager.Instance.GetBuffConfig(buffConfigId);
        if (buffConfig == null)
        {
            Log.Error($"策划大大：此buff未配置：{buffConfigId}");
            return false;
        }
        LogicLiveObject.EventCtrl.Dispatch(LogicEventCtrl.LogicEventId.AttachBuffPre_BeforeCheck, buffConfig);
        if (!CheckBuffValidate(buffConfig))
        {
            return false;
        }
        LogicLiveObject.EventCtrl.Dispatch(LogicEventCtrl.LogicEventId.AttachBuffPre_AfterCheck, buffConfig);
        return true;
    }

    private void AttachPostHandler(BuffData buffData, int count)
    {
        LogicLiveObject.EventCtrl.Dispatch(LogicEventCtrl.LogicEventId.AttachBuffPost, buffData, count);
    }

    private void Create(BuffData data, int count)
    {
        _buffCdDic[data.configId] = _tick;
        var buffBase = BuffManager.Instance.Create();
        _buffList.Add(buffBase);
        buffBase.Initialize(this, data, count);
        LogicLiveObject.CastEvent(LogicObjectEvent.AttachBuff, buffBase);
    }

    private void Overlap(BuffBase buffBase, BuffData data, int count)
    {
        if (buffBase.BuffCondition != null && buffBase.BuffCondition.uniqueattacker && data.attacker != buffBase.Attacker)
            return;
        _buffCdDic[data.configId] = _tick;
        int oldCount = buffBase.RealStackCount;
        buffBase.OverLap(data, count);
        int newCount = buffBase.RealStackCount;
        if (newCount != oldCount)
        {
            LogicLiveObject.CastEvent(LogicObjectEvent.OverlapBuff, buffBase);
        }
    }

    public void Remove(BuffBase buffBase)
    {
        if (buffBase != null)
        {
            buffBase.OnRemoveBefore?.Invoke();
            _buffList.Remove(buffBase);
            LogicLiveObject.CastEvent(LogicObjectEvent.RemoveBuff, buffBase);
            buffBase.OnDispose();
            BuffManager.Instance.Reclaim(buffBase);
        }
    }

    public void RemoveByConfigId(int buffConfigId)
    {
        BuffBase buffBase = GetBuff(buffConfigId);
        if (buffBase != null)
        {
            buffBase.Finish = true;
        }
    }

    public void RemoveByAttacker(LogicLiveObject attacker, int buffConfigId, int count)
    {
        for (var i = _buffList.Count - 1; i >= 0; i--)
        {
            if (_buffList[i].BuffConfigId == buffConfigId)
            {
                _buffList[i].CancleOverLap(attacker, count);
                break;
            }
        }
    }

    /// <summary>
    /// 清除所有debuff
    /// </summary>
    public void ClearAllDebuffs()
    {
        for (var i = _buffList.Count - 1; i >= 0; i--)
        {
            if (_buffList[i].IsDebuff)
            {
                _buffList[i].Finish = true;
            }
        }
    }

    /// <summary>
    /// 清除所有增益buff
    /// </summary>
    public void ClearAllBenifitBuffs()
    {
        for (var i = _buffList.Count - 1; i >= 0; i--)
        {
            if (_buffList[i].BenefitType == 1)
            {
                _buffList[i].Finish = true;
            }
        }
    }

    /// <summary>
    /// 清除所有控制型buff
    /// </summary>
    public void ClearAllControlBuffs()
    {
        for (var i = _buffList.Count - 1; i >= 0; i--)
        {
            if (_buffList[i].IsControlBuff)
            {
                _buffList[i].Finish = true;
            }
        }
    }

    public void ClearBuffsWhenDie()
    {
        for (var i = _buffList.Count - 1; i >= 0; i--)
        {
            if (_buffList[i].IsClearWhenDie)
            {
                _buffList[i].Finish = true;
            }
        }
    }

    public BuffBase GetBuff(int buffConfigId)
    {
        for (var i = 0; i < _buffList.Count; i++)
        {
            if (buffConfigId == _buffList[i].BuffConfigId)
            {
                return _buffList[i];
            }
        }
        return null;
    }

    /// <summary>
    /// 获取buff真实叠加层数
    /// </summary>
    /// <param name="buffConfigId"></param>
    /// <returns></returns>
    public int GetBuffRealStackCount(int buffConfigId)
    {
        BuffBase buff = GetBuff(buffConfigId);
        return buff == null ? 0 : buff.RealStackCount;
    }

    public bool HasBuff(int buffConfigId)
    {
        BuffBase buffBase = GetBuff(buffConfigId);
        return buffBase != null;
    }

    public bool HasBuffByBenefitType(int benefitType)
    {
        for (var i = 0; i < _buffList.Count; i++)
        {
            if (benefitType == _buffList[i].BenefitType)
            {
                return true;
            }
        }
        return false;
    }

    public bool HasBuffByControlType(int controlType)
    {
        for (var i = 0; i < _buffList.Count; i++)
        {
            if (controlType == _buffList[i].ControlType)
            {
                return true;
            }
        }
        return false;
    }

    private bool CheckBuffValidate(BuffConfig buffConfig)
    {
        LogicPet logicPet = LogicLiveObject as LogicPet;
        //免控
        if (buffConfig.iscontrol == 1 && LogicLiveObject.IsControlFree)
        {
            //LogicLiveObject.CastEvent(LogicObjectEvent.FightHud, FIGHT_HUD_TYPE.ControlFree);
            return false;
        }
        //不对boss生效
        if (logicPet != null)
        {
            if (logicPet.IsBoss && LogicConfigManager.Instance.GameConfig.bossfreebuff.Contains(buffConfig.id))
            {
                return false;
            }
        }

        BuffCondition condition = LogicConfigManager.Instance.BuffCondition_id[buffConfig.id];
        if (condition != null)
        {
            //种族不符
            if (condition.pettype != 0 && condition.pettype != LogicLiveObject.Race)
            {
                return false;
            }
            if (logicPet != null)
            {
                //职业不符
                if (condition.petclass != 0 && condition.petclass != (int)logicPet.PetClass)
                {
                    return false;
                }
                //只对前几只上场的宠物生效
                if (condition.onbattleindex > 0 && logicPet.PetData.onBattleIndex > condition.onbattleindex)
                {
                    return false;
                }
            }
            //只对boss生效
            if (condition.isonlyboss)
            {
                if (logicPet != null)
                {
                    if (!logicPet.IsBoss)
                        return false;
                }
                else
                {
                    return false;
                }
            }
        }
        //检测Cd
        if (_buffCdDic.TryGetValue(buffConfig.id, out Fix64 attachTime))
        {
            BuffCondition buffConditionCfg = BuffManager.Instance.GetBuffConditionCfg(buffConfig.id);
            if (buffConditionCfg != null && _tick - attachTime < (Fix64)buffConditionCfg.cd)
            {
                return false;
            }
        }
        return true;
    }

    public void ChangeBuffLifeTime(int buffConfigId, Fix64 changeTime)
    {
        BuffBase buffBase = GetBuff(buffConfigId);
        buffBase?.ChangeLifeTime(changeTime);
    }

    public List<BuffBase> GetAllBuffs()
    {
        return _buffList;
    }
}
