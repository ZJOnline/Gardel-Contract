using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class LogicSkillInteract_Flutter : LogicSkillInteract_Base
{
    private SkillEventFlutter _eventFlutter;
    private int _skillId;
    private int _skillLvl;

    private Fix64 _standByDuration;
    private Fix64 _flutterDuration;
    private Fix64 _totalFlutterDuration;
    private Fix64 _hitTime;

    private bool _isStartHit;
    private Fix64 _hitTicker;
    private bool _isStartFlutter;
    private Fix64 _flutterTick;
    private FixVector3 _startPos;
    private FixVector3 _endPos;
    private FixVector3 _velocity;
    private LogicLiveObject _target;



    public LogicSkillInteract_Flutter(LogicSkillInteractCtrl ctrl) : base(ctrl)
    {
    }

    protected override void OnDispose()
    {
        _eventFlutter = null;
        _target = null;
    }

    public override void Stop()
    {
        StopFlutter();
        StopHit();
    }

    public override void Update(Fix64 deltaTime)
    {
        UpdateFlutter(deltaTime);
        UpdateHitTick(deltaTime);
    }

    private void UpdateFlutter(Fix64 deltaTime)
    {
        if (_isStartFlutter)
        {
            _flutterTick += deltaTime;
            if (_flutterTick >= _totalFlutterDuration)
            {
                Owner.LogicPos = _endPos;
                Owner.FaceTo(_target);
                StopFlutter();
            }
            else if (_flutterTick > _standByDuration)
            {
                Owner.SetLogicPosCheckBound(_startPos + _velocity * (_flutterTick - _standByDuration), false, PosBoundType.All);
            }
        }
    }

    private void UpdateHitTick(Fix64 deltaTime)
    {
        if (_isStartHit)
        {
            _hitTicker += deltaTime;
            if (_hitTicker >= _hitTime)
            {
                StopHit();
                var context = Owner.BattleLogic.ComputeComponent.OnBeginHit(Owner, _skillId, _skillLvl);
                Owner.BattleLogic.ComputeComponent.OnHit(_target, _eventFlutter.hitNode, context);
                Owner.BattleLogic.ComputeComponent.OnEndHit(context);
            }
        }
    }

    public void Start(SkillEventFlutter eventFlutter, int skillLvl)
    {
        _eventFlutter = eventFlutter;
        _skillId = _eventFlutter.GetSkillInfo().skillId;
        _skillLvl = skillLvl;
        _target = Owner.GetFlutterTarget(_skillId, eventFlutter.isIgnoreHitted);

        if (_target == null)
        {
            Owner.AbortSkill(_skillId);
            return;
        }
        Owner.FaceTo(_target);

        _isStartHit = true;
        _hitTicker = Fix64.Zero;
        _isStartFlutter = true;
        _flutterTick = Fix64.Zero;
        _standByDuration = (Fix64)_eventFlutter.standByDuration;
        _flutterDuration = (Fix64)_eventFlutter.flutterDuration;
        _totalFlutterDuration = _standByDuration + _flutterDuration;
        _hitTime = (Fix64)_eventFlutter.hitTime;

        _startPos = Owner.LogicPos;
        int sign = 1;
        if (_startPos.x - _target.LogicPos.x > Fix64.Zero)
        {
            sign = _eventFlutter.side == FlutterSideEnum.Far ? -1 : 1;
        }
        else
        {
            sign = _eventFlutter.side == FlutterSideEnum.Far ? 1 : -1;
        }
        _endPos = Owner.GetNearPosWithTarget(_target, Fix64.Zero, sign);
        _velocity = (_endPos - Owner.LogicPos) / _flutterDuration;

        Owner.AddSpecialState(FightSpecialStateEnum.ControlFree);
        Owner.CastEvent(LogicObjectEvent.StartFlutter, _eventFlutter, _velocity);
    }

    private void StopFlutter()
    {
        if (_isStartFlutter)
        {
            _isStartFlutter = false;
            Owner.RemoveSpecialState(FightSpecialStateEnum.ControlFree);
            Owner.CastEvent(LogicObjectEvent.StopFlutter);
        }
    }

    private void StopHit()
    {
        if (_isStartHit)
        {
            _isStartHit = false;
        }
    }
}
