using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.LogicObject.LogicCtrl;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System;

public class LogicBornCtrl : LiveObjectCtrlBase
{
    private bool _isBorn;
    private Action _onBorn;

    private LiveObjectBornOrDieLifeTime _bornLifeTime = new LiveObjectBornOrDieLifeTime();
    private LiveObjectBornOrDieOutTime _bornOutTime = new LiveObjectBornOrDieOutTime();
    //private LiveObjectBornOrDieAction _bornAction = new LiveObjectBornOrDieAction();
    private LiveObjectBornOrDieFx _bornFx = new LiveObjectBornOrDieFx();
    //private LiveObjectBornOrDieAudio _bornAudio = new LiveObjectBornOrDieAudio();
    private LiveObjectBornOrDieSkill _bornSkill = new LiveObjectBornOrDieSkill();

    public LogicBornCtrl(LogicLiveObject logicObject) : base(logicObject)
    {
        _bornLifeTime.OnInit(this);
        _bornOutTime.OnInit(this);
        //_bornAction.OnInit(this);
        _bornFx.OnInit(this);
        //_bornAudio.OnInit(this);
        _bornSkill.OnInit(this);
    }

    protected override void OnDispose()
    {
        _bornLifeTime.OnDispose();
        _bornOutTime.OnDispose();
        //_bornAction.OnDispose();
        _bornFx.OnDispose();
        //_bornAudio.OnDispose();
    }

    internal override void OnReset()
    {
        _isBorn = false;
    }

    protected override void OnUpdate(Fix64 deltaTime)
    {
        if(!_isBorn)
        {
            _isBorn = true;
            _isBorn &= _bornOutTime.OnUpdate(deltaTime);
            //_isBorn &= _bornAction.OnUpdate(deltaTime);
            _isBorn &= _bornFx.OnUpdate(deltaTime);
            //_isBorn &= _bornAudio.OnUpdate(deltaTime);
            _isBorn &= _bornSkill.OnUpdate(deltaTime);
            if (_isBorn)
            {
                _onBorn?.Invoke();
            }
        }
        else
        {
            _bornLifeTime.OnUpdate(deltaTime);
        }
    }

    internal void InitBornCtrl(int bornId, Action onBorn)
    {
        _onBorn = onBorn;
        DoBorn(bornId);
    }

    internal void Reborn(int bornId)
    {
        _onBorn = null;
        _isBorn = false;
        DoBorn(bornId);
    }

    private void DoBorn(int bornId)
    {
        PetBornConfig config = LogicConfigManager.Instance.PetBornConfig_id[bornId];
        Fix64 outTime = (Fix64)config.outtime;
        _bornLifeTime.OnReset(Fix64.Zero, (Fix64)config.lifetime);
        _bornOutTime.OnReset(Fix64.Zero, outTime);
        //_bornAction.OnReset(Fix64.Zero, outTime, config.actionname);
        _bornFx.OnReset(Fix64.Zero, outTime, config.fxid);
        //_bornAudio.OnReset(Fix64.Zero, outTime, config.audioid);

        var bornSkill = LogicLiveObject.GetBornSkill();
        _bornSkill.OnReset(Fix64.Zero, outTime, bornSkill == null ? 0 : bornSkill.SkillId);
    }

    internal bool IsBorn => _isBorn;
}
