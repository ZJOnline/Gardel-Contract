using Excel;
using FightLogic_Hotfix.Scripts.Compute;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.LogicObject.LogicCtrl;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System;
using System.Collections.Generic;

public class LogicEventCtrl : LiveObjectCtrlBase
{
    public enum ReturnEventId
    {
        //被伤害前（各种减伤增伤后）
        BeDamagedPre_AfterProcess,
        //被治疗前（各种减疗增疗后）
        BeCuredPre_AfterProcess,
        //被技能伤害前
        BeSkillDamagedPre,
        //技能伤害前
        SkillDamagePre,
        //被技能治疗前
        BeSkillCuredPre,
        //技能治疗前
        SkillCurePre,
        //被技能治疗后
        BeSkillCuredPost,
        //技能治疗后
        SkillCurePost,
        //受到致命伤害时
        SufferFatal,
        //检测命中前
        CheckAccuracyPre_Defender,
    }

    public enum LogicEventId
    {
        //挂了
        Killed,
        //击杀敌人
        KillEnemy,
        //技能击杀敌人
        SkillKillEnemy,
        //被伤害后
        BeDamagedPost,
        //暴击后
        CritDamagePost,
        //被暴击后
        BeCritDamagedPost,
        //闪避后
        MissPost,
        //技能命中结算后
        SkillHitSettlePost,
        //当前血量变化
        ChangeCurHp,
        //使用技能后
        UseSkillPost,
        //添加buff前（检测合法性之前）
        AttachBuffPre_BeforeCheck,
        //添加buff前（检测合法性之后）
        AttachBuffPre_AfterCheck,
        //添加buff后
        AttachBuffPost,
        //自己的召唤物死了
        SummonDie,
        //添加护盾前
        ShieldAddPre,
        //移除护盾后
        ShieldRemovePost,
        //添加第一个护盾时
        ShieldAddFirst,
        //移除最后一个护盾时
        ShieldRemoveLast,
        //假死复活时
        RebornFromFakeDie,
    }

    private Dictionary<LogicEventId, List<Delegate>> _eventListeners;
    private Dictionary<ReturnEventId, List<Func<LogicLiveObject, Fix64, Fix64>>> _valueEventHandler;
    public event Func<LogicLiveObject, LogicLiveObject, Fix64, FIGHT_HUD_TYPE, bool, Fix64> OnEvent_DmgOrCure;

    public LogicEventCtrl(LogicLiveObject logicObject) : base(logicObject)
    {
        _eventListeners = new Dictionary<LogicEventId, List<Delegate>>();
        _valueEventHandler = new Dictionary<ReturnEventId, List<Func<LogicLiveObject, Fix64, Fix64>>>();
    }

    protected override void OnDispose()
    {
        _eventListeners.Clear();
        _valueEventHandler.Clear();
        OnEvent_DmgOrCure = null;
    }


    public void Regist(LogicEventId type, Action listener)
    {
        RegisterEventListener(type, listener);
    }

    public void UnRegist(LogicEventId type, Action listener)
    {
        DeleteEventListener(type, listener);
    }

    public void Regist<T1>(LogicEventId type, Action<T1> listener)
    {
        RegisterEventListener(type, listener);
    }

    public void UnRegist<T1>(LogicEventId type, Action<T1> listener)
    {
        DeleteEventListener(type, listener);
    }

    public void Regist<T1, T2>(LogicEventId type, Action<T1, T2> listener)
    {
        RegisterEventListener(type, listener);
    }

    public void UnRegist<T1, T2>(LogicEventId type, Action<T1, T2> listener)
    {
        DeleteEventListener(type, listener);
    }

    private void RegisterEventListener(LogicEventId type, Delegate listener)
    {
        if (!_eventListeners.TryGetValue(type, out List<Delegate> listeners))
        {
            listeners = new List<Delegate>();
            _eventListeners[type] = listeners;
        }
        listeners.Add(listener);
    }

    private void DeleteEventListener(LogicEventId type, Delegate listener)
    {
        if (_eventListeners.TryGetValue(type, out List<Delegate> listeners))
        {
            for (int i = listeners.Count - 1; i >= 0; i--)
            {
                if (listeners[i] == listener)
                {
                    listeners.RemoveAt(i);
                }
            }
        }
    }

    public void Dispatch(LogicEventId type)
    {
        if (_eventListeners.TryGetValue(type, out List<Delegate> listeners))
        {
            for (var i = listeners.Count - 1; i >= 0; i--)
            {
                Action listener = listeners[i] as Action;
                listener?.Invoke();
            }
        }
    }

    public void Dispatch<T1>(LogicEventId type, T1 t1)
    {
        if (_eventListeners.TryGetValue(type, out List<Delegate> listeners))
        {
            for (var i = listeners.Count - 1; i >= 0; i--)
            {
                var listener = listeners[i];
                switch (listener)
                {
                    case Action<T1> action1:
                        action1.Invoke(t1);
                        break;
                    case Action action:
                        action.Invoke();
                        break;
                }
            }
        }
    }

    public void Dispatch<T1, T2>(LogicEventId type, T1 t1, T2 t2)
    {
        if (_eventListeners.TryGetValue(type, out List<Delegate> listeners))
        {
            for (var i = listeners.Count - 1; i >= 0; i--)
            {
                var listener = listeners[i];
                switch (listener)
                {
                    case Action<T1, T2> action2:
                        action2.Invoke(t1, t2);
                        break;
                    case Action<T1> action1:
                        action1.Invoke(t1);
                        break;
                    case Action action:
                        action.Invoke();
                        break;
                }
            }
        }
    }

    #region ValueEvent
    public void RegistReturnEvent(ReturnEventId type, Func<LogicLiveObject, Fix64, Fix64> handler)
    {
        if (!_valueEventHandler.TryGetValue(type, out List<Func<LogicLiveObject, Fix64, Fix64>> list))
        {
            list = new List<Func<LogicLiveObject, Fix64, Fix64>>();
            _valueEventHandler[type] = list;
        }
        list.Add(handler);
    }

    public void UnRegistReturnEvent(ReturnEventId type, Func<LogicLiveObject, Fix64, Fix64> handler)
    {
        if (_valueEventHandler.TryGetValue(type, out List<Func<LogicLiveObject, Fix64, Fix64>> list))
        {
            list.Remove(handler);
        }
    }

    public Fix64 DispatchReturnEvent(ReturnEventId type, LogicLiveObject other, Fix64 value)
    {
        if (_valueEventHandler.TryGetValue(type, out List<Func<LogicLiveObject, Fix64, Fix64>> list))
        {
            for (var i = list.Count - 1; i >= 0; i--)
            {
                value = list[i](other, value);
                if (value <= Fix64.Zero)
                {
                    break;
                }
            }
        }
        return value;
    }
    #endregion
}
