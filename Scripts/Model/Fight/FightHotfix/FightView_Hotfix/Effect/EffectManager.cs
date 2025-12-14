using ETHotfix;
using FightLogic_Hotfix.Scripts.Core.Singleton;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EffectManager : ITimer
{
    private static EffectManager _instance;

    public static EffectManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = new EffectManager();
            }
            return _instance;
        }
    }

    #region GoRoot

    private static Transform sRoot;
    public static Transform EffectRoot
    {
        get
        {
            if (!sRoot)
            {
                GameObject go = new GameObject("_Effect");
                GameObject.DontDestroyOnLoad(go);
                sRoot = go.transform;
            }
            return sRoot;
        }
    }

    #endregion


    private static long _gid;

    private Stack<Effect> _EffectPool = new Stack<Effect>(128);
    private Dictionary<long, Effect> _UpdateDict = new Dictionary<long, Effect>();
    private Dictionary<long, Effect> _WaitingToRecycleDict = new Dictionary<long, Effect>();
    private Dictionary<long, Effect> _WaitingToUpdateDict = new Dictionary<long, Effect>();
    private List<DelayEffectData> _DelayEffectDataList = new List<DelayEffectData>();

    public EffectManager()
    {
        TimerManager.Instance.AddUpdateAction(this, OnUpdate);
    }

    public Effect CreateEffect()
    {
        Effect effect;
        if (_EffectPool.Count > 0)
        {
            effect = _EffectPool.Pop();
        }
        else
        {
            effect = new Effect();
        }
        effect.OnReset(++_gid);
        return effect;
    }

    public void CreateDelayEffect(EffectStartData effectStart, float delay)
    {
        _DelayEffectDataList.Add(new DelayEffectData
        {
            EffectStartData = effectStart,
            ExpireTime = TimerManager.Instance.timeSinceLevelLoad + delay
        });
    }

    public void AddEffectToUpdateList(Effect effect)
    {
        if (!_WaitingToUpdateDict.ContainsKey(effect.gid))
        {
            _WaitingToUpdateDict.Add(effect.gid, effect);
        }
    }

    public void AddEffectToRecycleList(Effect effect)
    {
        if (!_WaitingToRecycleDict.ContainsKey(effect.gid))
        {
            _WaitingToRecycleDict.Add(effect.gid, effect);
        }
    }

    public void DisposeEffect(long gid)
    {
        Effect effect = GetUpdateEffect(gid);
        if(effect != null)
        {
            effect.OnDispose();
        }
    }

    public void DisposeAllEffect()
    {
        _DelayEffectDataList.Clear();

        Dictionary<long, Effect>.Enumerator e;
        e = _UpdateDict.GetEnumerator();
        while (e.MoveNext())
        {
            e.Current.Value.OnDispose();
        }
        e.Dispose();

        e = _WaitingToUpdateDict.GetEnumerator();
        while (e.MoveNext())
        {
            e.Current.Value.OnDispose();
        }
        e.Dispose();
    }

    public Effect GetUpdateEffect(long gid)
    {
        if (_UpdateDict.ContainsKey(gid))
        {
            return _UpdateDict[gid];
        }
        if (_WaitingToUpdateDict.ContainsKey(gid))
        {
            return _WaitingToUpdateDict[gid];
        }
        return null;
    }

    public void OnUpdate()
    {
        float deltaTime = TimerManager.Instance.deltaTime;

        // delay
        for (int i = _DelayEffectDataList.Count - 1; i >= 0; i--)
        {
            var item = _DelayEffectDataList[i];
            if (item.ExpireTime <= TimerManager.Instance.timeSinceLevelLoad)
            {
                CreateEffect().OnStart(item.EffectStartData);
                _DelayEffectDataList.RemoveAt(i);
            }
        }

        UpdateWaitingToUpdateList();
        UpdateWaitingToRecycleList();

        Dictionary<long, Effect>.Enumerator e = _UpdateDict.GetEnumerator();
        while (e.MoveNext())
        {
            e.Current.Value.OnUpdate(deltaTime);
        }
        e.Dispose();
    }

    private void UpdateWaitingToUpdateList()
    {
        Dictionary<long, Effect>.Enumerator e = _WaitingToUpdateDict.GetEnumerator();
        while (e.MoveNext())
        {
            long gid = e.Current.Key;
            Effect effect = e.Current.Value;
            if (!_WaitingToRecycleDict.ContainsKey(gid))
            {
                _UpdateDict.Add(gid, effect);
            }
        }
        e.Dispose();
        _WaitingToUpdateDict.Clear();
    }

    private void UpdateWaitingToRecycleList()
    {
        Dictionary<long, Effect>.Enumerator e = _WaitingToRecycleDict.GetEnumerator();
        while (e.MoveNext())
        {
            long gid = e.Current.Key;
            Effect effect = e.Current.Value;
            if (_WaitingToUpdateDict.ContainsKey(gid))
            {
                _WaitingToUpdateDict.Remove(gid);
            }
            if (_UpdateDict.ContainsKey(gid))
            {
                _UpdateDict.Remove(gid);
            }
            _EffectPool.Push(effect);
        }
        e.Dispose();
        _WaitingToRecycleDict.Clear();
    }
}
