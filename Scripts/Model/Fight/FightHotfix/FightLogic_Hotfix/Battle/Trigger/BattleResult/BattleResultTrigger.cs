using FightLogic_Hotfix.Scripts.Battle;
using FightLogic_Hotfix.Scripts.Data;
using System.Collections.Generic;

public enum BattleResultEnum
{
    Draw = -1,
    Null = 0,
    Win = 1,
    Lose = 2,
    Surrender = 3,
}

public enum WinCampEnum
{
    Draw = -1,
    Null = 0,
    BlueCamp = 1,
    RedCamp = 2,
    Surrender = 3,
}

public enum WinCondition
{
    EnemyBaseBroken = 1,//击破敌方基地
    KillAllMonster = 2,//消灭所有怪物
    KillBoss = 3,       //消灭Boss
    SelfBaseBroken = 4,//己方基地被击破（一些活动boss无限血量，及时己方基地被打破，也算胜利）
}

public enum LoseCondition
{
    SelfBaseBroken = 1,//己方基地被击破
}

public enum TimeOutType
{
    None = -1,
    Lose = 0,
    Win = 1,
    CompareBasementHp = 2,
}

public class BattleResultTrigger
{
    private List<BattleResultTriggerListenerBase> _listenerList = new List<BattleResultTriggerListenerBase>();
    private BattleLogic _battleLogic;
    public void Init(BattleLogic battleLogic)
    {
        _battleLogic = battleLogic;
        InitResultTriggerListeners();
    }

    public void Dispose()
    {
        _battleLogic = null;
        DisposeResultTriggerListeners();
    }

    private void InitResultTriggerListeners()
    {
        if ((TimeOutType)_battleLogic.FightMakeConfig.timeouttype != TimeOutType.None)
        {
            BattleResultTriggerListenerBase listener = new BattleResultTriggerListener_TimeOut();
            listener.Init(_battleLogic, BattleResultEnum.Null);
            _listenerList.Add(listener);
        }

        if (_battleLogic.BattleType == C_BattleTypeEnum.PVE)
        {
            InitPVETrigger();
        }
        else if (_battleLogic.BattleType == C_BattleTypeEnum.PVP)
        {
            InitPVPTrigger();
        }
    }

    private void DisposeResultTriggerListeners()
    {
        for (var i = 0; i < _listenerList.Count; i++)
        {
            _listenerList[i].Dispose();
        }
        _listenerList = null;
    }

    private void InitPVETrigger()
    {
        BattleResultTriggerListenerBase listener;
        bool hasSelfBaseBrokenWin = false;
        List<int> winConditions = _battleLogic.FightMakeConfig.winconditions;
        for (var i = 0; i < winConditions.Count; i++)
        {
            var winCondition = (WinCondition)winConditions[i];
            listener = InstanceWinListener(winCondition);
            if (listener != null)
            {
                _listenerList.Add(listener);
                if (winCondition == WinCondition.SelfBaseBroken)
                    hasSelfBaseBrokenWin = true;
            }
        }

        if (!hasSelfBaseBrokenWin)
        {
            listener = InstanceLoseListener(LoseCondition.SelfBaseBroken);
            _listenerList.Add(listener);
        }

        //List<int> loseConditions = _battleLogic.FightMakeConfig.loseconditions;
        //for (var i = 0; i < loseConditions.Count; i++)
        //{
        //    listener = InstanceLoseListener((LoseCondition)loseConditions[i]);
        //    if (listener != null)
        //    {
        //        _listenerList.Add(listener);
        //    }
        //}
    }

    private void InitPVPTrigger()
    {
        BattleResultTriggerListenerBase listener = InstanceWinListener(WinCondition.EnemyBaseBroken);
        _listenerList.Add(listener);

        listener = InstanceLoseListener(LoseCondition.SelfBaseBroken);
        _listenerList.Add(listener);
    }

    private BattleResultTriggerListenerBase InstanceWinListener(WinCondition condition)
    {
        BattleResultTriggerListenerBase listener = null;
        switch (condition)
        {
            case WinCondition.EnemyBaseBroken:
                listener = new BattleResultTriggerListener_EnemyBaseBroken();
                break;
            case WinCondition.KillAllMonster:
                listener = new BattleResultTriggerListener_KillAllMonster();
                break;
            case WinCondition.KillBoss:
                listener = new BattleResultTriggerListener_KillBoss();
                break;
            case WinCondition.SelfBaseBroken:
                listener = new BattleResultTriggerListener_SelfBaseBroken();
                break;
        }
        listener?.Init(_battleLogic, BattleResultEnum.Win);
        return listener;
    }

    private BattleResultTriggerListenerBase InstanceLoseListener(LoseCondition condition)
    {
        BattleResultTriggerListenerBase listener = null;
        switch (condition)
        {
            case LoseCondition.SelfBaseBroken:
                listener = new BattleResultTriggerListener_SelfBaseBroken();
                break;
        }
        listener?.Init(_battleLogic, BattleResultEnum.Lose);
        return listener;
    }
}
