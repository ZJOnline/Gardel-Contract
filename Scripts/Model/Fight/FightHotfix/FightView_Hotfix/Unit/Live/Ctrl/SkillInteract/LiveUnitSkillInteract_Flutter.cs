using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class LiveUnitSkillInteract_Flutter : LiveUnitSkillInteract_Base
{
    private FixVector3 _velocity;
    private SkillEventFlutter _eventFlutter;

    private float _standByDuration;
    private float _flutterDuration;
    private float _totalFlutterDuration;

    private float _tick;
    private bool _isStart;
    private FixVector3 _startPos;

    public LiveUnitSkillInteract_Flutter(LiveUnitSkillInteractCtrl ctrl) : base(ctrl)
    {
    }

    public override void OnDispose()
    {
        _eventFlutter = null;
        _isStart = false;
    }

    public override void OnUpdate(float deltaTime)
    {
        if (_isStart)
        {
            _tick += deltaTime;
            if (_tick >= _totalFlutterDuration)
            {
                _isStart = false;
            }
            else if (_tick > _standByDuration)
            {
                Owner.SetPosition3D(_startPos + _velocity * (Fix64)(_tick - _standByDuration));
            }
        }
    }

    public void Start(SkillEventFlutter eventFlutter, FixVector3 velocity)
    {
        _eventFlutter = eventFlutter;
        _velocity = velocity;

        _isStart = true;
        _tick = 0;
        _standByDuration = eventFlutter.standByDuration;
        _flutterDuration = eventFlutter.flutterDuration;
        _totalFlutterDuration = _standByDuration + _flutterDuration;
        _startPos = Owner.LogicLiveObject.LogicPos;
        Owner.SetAnimation(eventFlutter.animationName);
    }
}
