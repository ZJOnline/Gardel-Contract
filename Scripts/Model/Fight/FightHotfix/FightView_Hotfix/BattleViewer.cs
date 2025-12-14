using ETModel;
using FightLogic_Hotfix.Scripts.Battle;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.LogicObject.Objects.LogicLive;
using FightLogic_Model.Scripts.Core.Math;
using System;
using UnityEngine;

//一场战斗的表现（对应BattleLogic）
public class BattleViewer : ITimer
{
    private BattleLogic _battleLogic;
    private FightMap _fightMap;
    private FightOperationProcessor_Manual _manualOpProcessor;
    private bool _isTest;
    private ITimeSpace _timeSpace;
    private bool _isFinish;
    private bool _isSkip;
    private bool _isDispose;

    public void Init(BattleLogic battleLogic, ITimeSpace timeSpace, bool isTest = false)
    {
        _isTest = isTest;
        _isSkip = false;
        _timeSpace = timeSpace;
        ShowHud();
        InitBattleLogic(battleLogic);
        InitMap();
        InitLogicObjects();
        InitCamera();
        InitOpProcessor();
        if (!_isTest)
        {
            InitUI();
        }
        TimerManager.Instance.AddLateUpdateAction(this, OnUpdate);
        IsFinish = battleLogic.IsFinish;
    }

    public void Dispose()
    {
        _timeSpace = null;
        EffectManager.Instance.DisposeAllEffect();
        DisposeMap();
        DisposeCamera();
        DisposeOpProcessor();
        DisposeLogicObjects();
        DisposeBattleLogic();
        if (!_isTest)
        {
            DisposeUI();
        }
        TimerManager.Instance.RemoveLateUpdateAction(this, OnUpdate);
        _isDispose = true;
    }

    public void Skip()
    {
        if (!_isSkip)
        {
            _isSkip = true;
            DisposeBattleEvent();
            DisposeLogicObjects();
        }
    }

    #region 初始化&销毁
    private void ShowHud()
    {
        HudItemUtil.ShowHudRoot(true);
        HudItemUtil.ShowFightHudRoot(true);
    }
    private void InitBattleLogic(BattleLogic battleLogic)
    {
        _battleLogic = battleLogic;
        InitBattleEvent();
    }
    private void DisposeBattleLogic()
    {
        DisposeBattleEvent();
        _battleLogic = null;
    }

    private void InitBattleEvent()
    {
        _battleLogic.InitViewEvent(LogicEventAddObject, LogicEventRemoveObject, LogicEventMisc);
    }

    private void DisposeBattleEvent()
    {
        _battleLogic.DisposeViewEvent();
    }

    private void InitMap()
    {
        _fightMap = new FightMap();
        _fightMap.Init(_battleLogic);
    }
    private void DisposeMap()
    {
        _fightMap.Dispose();
    }

    private void InitUI()
    {

    }
    private void DisposeUI()
    {

    }

    private void InitLogicObjects()
    {
        DictList<long, LogicObjectBase> logicObjects = _battleLogic.AllObjects;
        LogicObjectBase logicObject;
        for (int i = 0, count = logicObjects.Count; i < count; i++)
        {
            logicObject = logicObjects.GetValueByIndex(i);
            OnAddLogicObject(logicObject);
        }
    }
    private void DisposeLogicObjects()
    {
        UnitManager.Instance.RemoveAllUnits();
    }

    private void InitCamera()
    {
        FightViewer.ShowFightCamara(true);
    }

    private void DisposeCamera()
    {
        FightViewer.ShowFightCamara(false);
    }

    private void InitOpProcessor()
    {
        _manualOpProcessor = new FightOperationProcessor_Manual(_battleLogic, _battleLogic.SelfCamp);
    }

    private void DisposeOpProcessor()
    {
        if (_manualOpProcessor != null)
        {
            _manualOpProcessor.Dispose();
            _manualOpProcessor = null;
        }
    }
    #endregion

    private void OnUpdate()
    {
        if (_timeSpace != null)
        {
            float deltaTime = _timeSpace.TimeScale * TimerManager.Instance.deltaTime;
            _fightMap.OnUpdate(deltaTime);
        }
    }

    #region LogicEvent
    private void LogicEventAddObject(LogicObjectBase logicObject)
    {
        OnAddLogicObject(logicObject);
    }

    private void LogicEventRemoveObject(LogicObjectBase logicObject)
    {
        OnRemoveLogicObject(logicObject);
    }

    private void OnAddLogicObject(LogicObjectBase logicObject)
    {
        UnitManager.Instance.CreateUnit(logicObject, _timeSpace, UnitKind.Battle);
    }

    private void OnRemoveLogicObject(LogicObjectBase logicObject)
    {
        UnitManager.Instance.RemoveUnit(logicObject.Gid, UnitKind.Battle);
    }

    private void LogicEventMisc(BattleEvent eventType, params object[] param)
    {
        switch (eventType)
        {
            case BattleEvent.CameraShake:
                LogicEvent_CameraShake(param);
                break;
            case BattleEvent.TriggerBattleResult:
                bool isTimeout = (bool)param[0];
                bool isGm = (bool)param[1];
                LogicEvent_BattleFinish(isTimeout, isGm).Coroutine();
                break;
            case BattleEvent.PlayAudio:
                PlayAudio((int)param[0], true);
                break;
        }
    }

    private void LogicEvent_CameraShake(object[] param)
    {
        float duration = (float)param[0];
        float interval = (float)param[1];
        float strengthX = (float)param[2];
        float strengthY = (float)param[3];
        float rotateStrenth = (float)param[4];
        float startDumpTime = (float)param[5];
        FightViewer.FightCamera.Shake(duration, interval, strengthX, strengthY, rotateStrenth, startDumpTime);
    }

    private async ETVoid LogicEvent_BattleFinish(bool isTimeOut, bool isGM)
    {
        try
        {
            ProcessLiveObjectsWhenBattleFinish();

            if (_battleLogic.WinCamp == (int)WinCampEnum.Surrender || isGM)
            {
                IsFinish = true;
                return;
            }

            if (isTimeOut)
            {
                await 1f;
                IsFinish = true;
                return;
            }
            await BreakBasement();

        }
        catch (Exception e)
        {
            Log.Error(e);
        }
        finally
        {
            IsFinish = true;
        }
    }

    private async ETTask BreakBasement()
    {
        UnitBasement deadBasementUnit = GetDeadBasement();
        if (deadBasementUnit != null)
        {
            //摄像机对准基地
            FightViewer.FightCamera.IsEnableDrag = false;
            FightViewer.FightCamera.IsEnableAutoControl = false;
            FightViewer.FightCamera.SmoothSetPos(deadBasementUnit.Position.x, null);

            //基地抖动
            BasementShake(deadBasementUnit);
            await 2f;

            //基地爆炸
            BasementExplode(deadBasementUnit);
            await 1f;
        }
        else
        {
            await 3f;
        }
    }

    private void ProcessLiveObjectsWhenBattleFinish()
    {
        LogicLiveObject logicLiveObject;
        for (int i = 0, count = _battleLogic.AllLiveObjects.Count; i < count; i++)
        {
            logicLiveObject = _battleLogic.AllLiveObjects.GetValueByIndex(i);
            if (!logicLiveObject.IsDead)
            {
                if ((int)logicLiveObject.Camp == _battleLogic.WinCamp)
                {
                    logicLiveObject.ChangeToWinState();
                }
                else
                {
                    logicLiveObject.EnableAI(false);
                    //UnitLive unitLive = UnitManager.Instance.GetUpdateUnit(logicLiveObject.Gid) as UnitLive;
                    //unitLive.Disappear();
                }
            }
        }
    }

    private void BasementShake(UnitBasement deadBasementUnit)
    {
        if (!_isDispose)
        {
            EventManager.Dispatch(EventId.PlaySound, 9, false);
            deadBasementUnit.SetAnimation(AnimationName.Walk);
            EffectUtil.CreateBodyEffect(deadBasementUnit.Gid, "scenes_basement_bomb01_00", 3, 0);
        }
    }

    private void BasementExplode(UnitBasement deadBasementUnit)
    {
        if (!_isDispose)
        {
            deadBasementUnit.SetAnimation(AnimationName.Dead);
            FightViewer.FightCamera.Shake(1, 0.03f, 0, 0.04f, 0, -1);
            EffectUtil.CreateBodyEffect(deadBasementUnit.Gid, "scenes_basement_bomb02_00", 2, 0);
        }
    }

    private UnitBasement GetDeadBasement()
    {
        var enemyBasement = _battleLogic.EnemyBasement;
        var selfBassement = _battleLogic.SelfBasement;
        LogicBasement deadBasement = null;
        UnitBasement deadBasementUnit = null;
        if (selfBassement != null && selfBassement.IsDead)
        {
            deadBasement = selfBassement;
        }
        else if (enemyBasement != null && enemyBasement.IsDead)
        {
            deadBasement = enemyBasement;
        }
        if (deadBasement != null)
        {
            deadBasementUnit = UnitManager.Instance.GetUpdateUnit(deadBasement.Gid) as UnitBasement;
        }
        return deadBasementUnit;
    }
    #endregion


    public void PlayAudio(int audioId, bool isSkillAudio)
    {
        EventManager.Dispatch(EventId.PlaySound, audioId, isSkillAudio);
    }

    public void SetBattleLineTempShow(bool isShow)
    {
        _fightMap.SetBattleLineTempShow(isShow);
    }

    public void ShowBattleRegion(float relativeX, float width, Color color)
    {
        _fightMap.ShowBattleRegion(relativeX, width, color);
    }

    public void HideBattleRegion()
    {
        _fightMap.HideBattleRegion();
    }

    public bool IsFinish
    {
        get { return _isFinish; }
        private set
        {
            if (_isFinish != value)
            {
                _isFinish = value;
            }
        }
    }

    public bool IsSkip => _isSkip;
}
