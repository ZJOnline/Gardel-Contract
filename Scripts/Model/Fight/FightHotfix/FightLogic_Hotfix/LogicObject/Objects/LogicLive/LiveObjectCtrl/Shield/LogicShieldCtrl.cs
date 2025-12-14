using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.LogicObject.LogicCtrl;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;

public class LogicShieldCtrl : LiveObjectCtrlBase
{
    private List<LogicShield> _shieldList = new List<LogicShield>();
    public LogicShieldCtrl(LogicLiveObject logicObject) : base(logicObject)
    {
    }

    protected override void OnDispose()
    {
        for (int i = _shieldList.Count - 1; i >= 0; i--)
        {
            RemoveShield(_shieldList[i]);
        }
        _shieldList.Clear();
    }


    protected override void OnUpdate(Fix64 deltaTime)
    {
        for (var i = _shieldList.Count - 1; i >= 0; i--)
        {
            if (_shieldList[i].Update(deltaTime))
            {
                RemoveShield(_shieldList[i]);
            }
        }
    }

    internal void AddShield(ShieldData shieldData)
    {
        LogicLiveObject.EventCtrl.Dispatch(LogicEventCtrl.LogicEventId.ShieldAddPre);
        LogicShield logicShield = GetShieldByConfigId(shieldData.configId);
        if (logicShield == null)
        {
            logicShield = ShieldManager.Instance.Obtain();
            logicShield.Init(this, shieldData);
            _shieldList.Add(logicShield);
            LogicLiveObject.CastEvent(LogicObjectEvent.AddShield, logicShield);
            //LogicLiveObject.CastEvent(LogicObjectEvent.FightHudSpecialState, FightSpecialStateEnum.Shield);
            if (_shieldList.Count == 1)
            {
                LogicLiveObject.AddSpecialState(FightSpecialStateEnum.ControlFree);
                LogicLiveObject.EventCtrl.Dispatch(LogicEventCtrl.LogicEventId.ShieldAddFirst);
            }
        }
        else
        {
            logicShield.Reset();
        }
    }

    private void RemoveShield(LogicShield logicShield)
    {
        if (logicShield != null)
        {
            LogicLiveObject.CastEvent(LogicObjectEvent.RemoveShield, logicShield);
            _shieldList.Remove(logicShield);
            logicShield.Dispose();
            ShieldManager.Instance.Free(logicShield);
            if (_shieldList.Count == 0)
            {
                LogicLiveObject.RemoveSpecialState(FightSpecialStateEnum.ControlFree);
                LogicLiveObject.EventCtrl.Dispatch(LogicEventCtrl.LogicEventId.ShieldRemoveLast);
            }
            LogicLiveObject.EventCtrl.Dispatch(LogicEventCtrl.LogicEventId.ShieldRemovePost);
        }
    }

    internal void RemoveShield(int configId)
    {
        LogicShield logicShield = GetShieldByConfigId(configId);
        RemoveShield(logicShield);
    }

    internal void RemoveAllShields()
    {
        for (var i = _shieldList.Count - 1; i >= 0; i--)
        {
            RemoveShield(_shieldList[i]);
        }
    }

    private LogicShield GetShieldByConfigId(int configId)
    {
        for (var i = 0; i < _shieldList.Count; i++)
        {
            if (_shieldList[i].ShieldConfigId == configId)
            {
                return _shieldList[i];
            }
        }
        return null;
    }

    internal Fix64 ShieldDmg(Fix64 damage)
    {
        Fix64 remainDmg = damage;
        for (var i = 0; i < _shieldList.Count; i++)
        {
            remainDmg = _shieldList[i].ShieldDmg(remainDmg);
            if (remainDmg == Fix64.Zero)
            {
                break;
            }
        }
        return remainDmg;
    }

    internal bool HasShield()
    {
        return _shieldList.Count > 0;
    }

    internal List<LogicShield> AllShields => _shieldList;
}
