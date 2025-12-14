using ETModel;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;
using System;
using System.Collections.Generic;

public class EventBattleComponent : BattleComponentBase
{
    //驱动表现层的事件
    public delegate void BattleEventObj(LogicObjectBase logicObject);
    public delegate void BattleEventMisc(BattleEvent eventType, params object[] param);
    private BattleEventObj _evtAddObject;
    private BattleEventObj _evtRemoveObject;
    private BattleEventMisc _evtMisc;
    private Action<int, object[]> _evtDispatch;

    protected override void OnDispose()
    {
        DisposeViewEvent();
        _evtDispatch = null;
        _eventMap.Clear();
        _eventMap = null;
    }

    internal void InitCommonEvent(Action<int, object[]> eventDispatch)
    {
        _evtDispatch = eventDispatch;
    }

    #region 驱动表现层的事件
    internal void InitViewEvent(BattleEventObj addEvent, BattleEventObj removeEvent, BattleEventMisc miscEvent)
    {
        _evtAddObject = addEvent;
        _evtRemoveObject = removeEvent;
        _evtMisc = miscEvent;
    }

    internal void DisposeViewEvent()
    {
        _evtAddObject = null;
        _evtRemoveObject = null;
        _evtMisc = null;
    }

    internal void InvokeAddObj(LogicObjectBase logicObject)
    {
        _evtAddObject?.Invoke(logicObject);
    }

    internal void InvokeRemoveObj(LogicObjectBase logicObject)
    {
        _evtRemoveObject?.Invoke(logicObject);
    }

    internal void CastEvent(BattleEvent evt, params object[] param)
    {
        _evtMisc?.Invoke(evt, param);
    }
    #endregion



    #region 逻辑层内部事件
    Dictionary<int, List<Delegate>> _eventMap = new Dictionary<int, List<Delegate>>();

    public void Regist(int eventIdx, Action callback)
    {
        RegistLocal(eventIdx, callback);
    }
    public void Regist(int eventIdx, Action<object> callback)
    {
        RegistLocal(eventIdx, callback);
    }
    public void Regist(int eventIdx, Action<object, object> callback)
    {
        RegistLocal(eventIdx, callback);
    }
    public void Regist(int eventIdx, Action<object, object, object> callback)
    {
        RegistLocal(eventIdx, callback);
    }
    public void Regist(int eventIdx, Action<object[]> callback)
    {
        RegistLocal(eventIdx, callback);
    }

    private void RegistLocal(int eventIdx, Delegate callback)
    {
        if (_isDispose)
            return;
        int idx = eventIdx;

        List<Delegate> callbackList = null;
        if (_eventMap.ContainsKey(idx))
        {
            callbackList = _eventMap[idx];
        }
        else
        {
            callbackList = new List<Delegate>();
            _eventMap.Add(idx, callbackList);
        }

        if (callbackList.Contains(callback))
        {
            Log.Warning($"已存在该回调!eventIdx: {eventIdx},callback: {callback}");
            return;
        }

        callbackList.Add(callback);
    }

    public void UnRegist(int eventIdx, Action callback)
    {
        UnRegistLocal(eventIdx, callback);
    }
    public void UnRegist(int eventIdx, Action<object> callback)
    {
        UnRegistLocal(eventIdx, callback);
    }
    public void UnRegist(int eventIdx, Action<object, object> callback)
    {
        UnRegistLocal(eventIdx, callback);
    }
    public void UnRegist(int eventIdx, Action<object, object, object> callback)
    {
        UnRegistLocal(eventIdx, callback);
    }

    public void UnRegist(int eventIdx, Action<object[]> callback)
    {
        UnRegistLocal(eventIdx, callback);
    }

    private bool UnRegistLocal(int eventIdx, Delegate callback)
    {
        if (_isDispose)
            return true;
        int idx = eventIdx;
        if (!_eventMap.ContainsKey(idx))
            return false;

        var callbackList = _eventMap[idx];
        bool removeSucceed = callbackList.Remove(callback);

        return removeSucceed;
    }


    public void Dispatch(int eventIdx, params object[] param)
    {
        if (_isDispose)
            return;
        int idx = eventIdx;
        if (_eventMap.TryGetValue(idx, out List<Delegate> callbackList))
        {
            for (int i = callbackList.Count - 1; i >= 0; i--)
            {
                try
                {
                    switch (callbackList[i])
                    {
                        case Action action:
                            action.Invoke();
                            break;
                        case Action<object> action:
                            if (param.Length > 0)
                                action.Invoke(param[0]);
                            break;
                        case Action<object, object> action:
                            if (param.Length > 1)
                                action.Invoke(param[0], param[1]);
                            break;
                        case Action<object, object, object> action:
                            if (param.Length > 2)
                                action.Invoke(param[0], param[1], param[2]);
                            break;
                        case Action<object[]> action:
                            action.Invoke(param);
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Log.Error(ex);
                }
            }
        }
        _evtDispatch?.Invoke(eventIdx, param);
    }
    #endregion

}
