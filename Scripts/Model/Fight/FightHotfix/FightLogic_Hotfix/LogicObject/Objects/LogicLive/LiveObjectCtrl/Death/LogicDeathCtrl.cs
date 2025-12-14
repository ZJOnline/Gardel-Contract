using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.LogicObject.LogicCtrl;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System;
using System.Collections.Generic;

public class FakeDeadData
{
    public int deathId;//进入假死时，死亡表现id
    public int fakeDeathId;//假死时真的死了，死亡表现id
    public int rebornId;//假死复活时，复活表现id
    public Fix64 fakeDeadHpRate;//假死时继承血量百分比
    public Fix64 rebornHpRate;//复活时继承血量百分比
    public int fakeDeadBuffId;//假死时添加BuffId（重生时会自动移除）
}

public class LogicDeathCtrl : LiveObjectCtrlBase
{
    private bool _isDead;
    private bool _isCasterDispose;
    private bool _isFakeDead;
    private FakeDeadData _fakeDeadData;
    private Fix64 _realMaxHp;

    private LiveObjectBornOrDieOutTime _dieOutTime = new LiveObjectBornOrDieOutTime();
    private LiveObjectBornOrDieAction _dieAction = new LiveObjectBornOrDieAction();
    private LiveObjectBornOrDieFx _dieFx = new LiveObjectBornOrDieFx();
    private LiveObjectBornOrDieMaterial _dieMaterial = new LiveObjectBornOrDieMaterial();
    private LiveObjectBornOrDieSkill _dieSkill = new LiveObjectBornOrDieSkill();


    public LogicDeathCtrl(LogicLiveObject logicObject) : base(logicObject)
    {
        _dieOutTime.OnInit(this);
        _dieAction.OnInit(this);
        _dieFx.OnInit(this);
        _dieMaterial.OnInit(this);
        _dieSkill.OnInit(this);
    }

    protected override void OnDispose()
    {
        _dieOutTime.OnDispose();
        _dieAction.OnDispose();
        _dieFx.OnDispose();
        _dieMaterial.OnDispose();
        _dieSkill.OnDispose();
        ClearPreDeadHandler();
    }

    internal override void OnReset()
    {
        _isDead = false;
        _isCasterDispose = false;
    }

    protected override void OnUpdate(Fix64 deltaTime)
    {
        if (!_isCasterDispose)
        {
            if (_isDead)
            {
                _isCasterDispose = true;
                _isCasterDispose &= _dieOutTime.OnUpdate(deltaTime);
                _isCasterDispose &= _dieAction.OnUpdate(deltaTime);
                _isCasterDispose &= _dieFx.OnUpdate(deltaTime);
                _isCasterDispose &= _dieMaterial.OnUpdate(deltaTime);
                _isCasterDispose &= _dieSkill.OnUpdate(deltaTime);
                if (_isCasterDispose)
                {
                    LogicLiveObject.OnRemove();
                }
            }
            else if (_isFakeDead)
            {
                _dieAction.OnUpdate(deltaTime);
                _dieFx.OnUpdate(deltaTime);
                _dieMaterial.OnUpdate(deltaTime);
                _dieSkill.OnUpdate(deltaTime);
                if (_dieOutTime.OnUpdate(deltaTime))
                {
                    RebornFromFakeDie();
                }
            }
        }
    }

    /// <summary>
    /// 真死
    /// </summary>
    /// <param name="deathId"></param>
    internal void InitDieCtrl(int deathId)
    {
        _isDead = true;
        if (_isFakeDead)
        {
            deathId = _fakeDeadData.fakeDeathId;
        }
        PetDieConfig config = LogicConfigManager.Instance.PetDieConfig_id[deathId];

        _dieOutTime.OnReset(Fix64.Zero, (Fix64)config.outtime);
        _dieAction.OnReset(Fix64.Zero, (Fix64)config.outtime, config.actionname);
        _dieFx.OnReset(Fix64.Zero, (Fix64)config.outtime, config.fxid);
        _dieMaterial.OnReset((Fix64)config.matbegintime, (Fix64)config.matduration, config.mattype);
        _dieSkill.OnReset(Fix64.Zero, (Fix64)config.skillduration, config.skillid);
    }

    /// <summary>
    /// 假死
    /// </summary>
    /// <param name="deathId"></param>
    internal void InitFakeDieCtrl(FakeDeadData fakeDeadData)
    {
        _isFakeDead = true;
        _fakeDeadData = fakeDeadData;
        if (fakeDeadData.fakeDeadBuffId > 0)
        {
            BuffProcessor.AttachBuff(LogicLiveObject, fakeDeadData.fakeDeadBuffId, LogicLiveObject, 1);
        }
        _realMaxHp = LogicLiveObject.MaxHp;
        Fix64 newMaxHp = _realMaxHp * fakeDeadData.fakeDeadHpRate / PropertyUtil.PERSCENT_RATE;
        LogicLiveObject.SetAttribute(AttributeEnum.Health, _realMaxHp);
        LogicLiveObject.SetCurHp(newMaxHp);
        PetDieConfig config = LogicConfigManager.Instance.PetDieConfig_id[fakeDeadData.deathId];

        _dieOutTime.OnReset(Fix64.Zero, (Fix64)config.outtime);
        _dieAction.OnReset(Fix64.Zero, (Fix64)config.outtime, config.actionname);
        _dieFx.OnReset(Fix64.Zero, (Fix64)config.outtime, config.fxid);
        _dieMaterial.OnReset((Fix64)config.matbegintime, (Fix64)config.matduration, config.mattype);
        _dieSkill.OnReset(Fix64.Zero, (Fix64)config.skillduration, config.skillid);
    }

    /// <summary>
    /// 假死后复活
    /// </summary>
    private void RebornFromFakeDie()
    {
        _isFakeDead = false;
        if(_fakeDeadData.fakeDeadBuffId > 0)
        {
            LogicLiveObject.RemoveBuffByAttacker(LogicLiveObject, _fakeDeadData.fakeDeadBuffId, 1);
        }
        LogicLiveObject.Reborn(_fakeDeadData.rebornId);
        LogicLiveObject.SetCurHp(_realMaxHp * _fakeDeadData.rebornHpRate / PropertyUtil.PERSCENT_RATE);
        PetBornConfig config = LogicConfigManager.Instance.PetBornConfig_id[_fakeDeadData.rebornId];
        LogicLiveObject.CastEvent(LogicObjectEvent.Animation, config.actionname, AnimationLoopEnum.No, AnimationAddIdleEnum.AddIdle);
        LogicLiveObject.EventCtrl.Dispatch(LogicEventCtrl.LogicEventId.RebornFromFakeDie);
    }

    #region 死亡预处理
    private List<Func<bool>> _preDeadHandler;
    public bool PreDeadHandle()
    {
        if (_preDeadHandler != null)
        {
            for (var i = _preDeadHandler.Count - 1; i >= 0; i--)
            {
                bool isReadDead = _preDeadHandler[i].Invoke();
                if (!isReadDead)
                    return false;
            }
        }
        return true;
    }

    public void RegistPreDeadHandler(Func<bool> func)
    {
        if (_preDeadHandler == null)
        {
            _preDeadHandler = new List<Func<bool>>();
        }
        if (!_preDeadHandler.Contains(func))
        {
            _preDeadHandler.Add(func);
        }
    }

    public void UnRegistPreDeadHandler(Func<bool> func)
    {
        if (_preDeadHandler != null && _preDeadHandler.Contains(func))
        {
            _preDeadHandler.Remove(func);
        }
    }

    private void ClearPreDeadHandler()
    {
        _preDeadHandler?.Clear();
    }
    #endregion

    public bool IsDead => _isDead;
    public bool IsFakeDead => _isFakeDead;
}
