using ETModel;
using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MistWolfSystem : MistSystemBase
{
    public enum WolfWarnEffectState
    {
        None,
        Warnning,
        Dangours,
    }

    public List<WolfUnit> _wolfList = new List<WolfUnit>();

    private WolfWarnEffectState _curState;
    public WolfWarnEffectState CurState
    {
        get { return _curState; }
        private set
        {
            _curState = value;
            EventManager.Dispatch(EventId.WolfWarnEffectState);
        }
    }

    public MistWolfSystem(MistBattleEnvironment env) : base(env)
    {
    }

    protected override void OnDispose()
    {
        _wolfList.Clear();
    }


    public void Update()
    {
        var state = UpdateState();
        if (CurState != state)
        {
            CurState = state;
        }
    }

    public void AddWolf(WolfUnit wolf)
    {
        _wolfList.Add(wolf);
    }

    public void RemoveWolf(WolfUnit wolf)
    {
        _wolfList.Remove(wolf);
    }

    private WolfWarnEffectState UpdateState()
    {
        WolfWarnEffectState state = WolfWarnEffectState.None;
        foreach (var wolf in _wolfList)
        {
            var newState = AnalyzeState(wolf);
            if (newState == WolfWarnEffectState.Dangours)
                return newState;
            else if (newState == WolfWarnEffectState.Warnning)
                state = newState;
        }
        return state;
    }

    private WolfWarnEffectState AnalyzeState(WolfUnit wolf)
    {
        float distance = Vector2.Distance(MistBattleEnvironment.Instance.LocalPlayer.UnityPosition, wolf.UnityPosition);
        if (distance < wolf.WarningDistance)
        {
            return WolfWarnEffectState.Dangours;
        }
        else if (distance < MistBattleEnvironment.MistLightRange)
        {
            return WolfWarnEffectState.Warnning;
        }
        else
        {
            return WolfWarnEffectState.None;
        }
    }
}
