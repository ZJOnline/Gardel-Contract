using FightLogic_Hotfix.Scripts.Battle;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.Data.LogicData;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class LogicChain : LogicSkillObject
{
    LogicChainData _chainData;
    private Fix64 _speed;
    private Fix64 _initOffsetX;
    private Fix64 _initOffsetY;
    private Fix64 _chainDuration;
    private Fix64 _dotInterval;
    private bool _isChain;
    private Fix64 _tick;
    private Fix64 _dotTick;

    public LogicChain(LogicObjectType objectType) : base(objectType)
    {
    }

    public override void OnDispose()
    {
        DoBreak();
        _chainData = null;
        _isChain = false;
        _tick = Fix64.Zero;
        _dotTick = Fix64.Zero;
        base.OnDispose();
    }

    protected override void OnUpdate(Fix64 deltaTime)
    {
        base.OnUpdate(deltaTime);
        UpdatePos(deltaTime);
        UpdateLifeTime(deltaTime);
        UpdateDotHit(deltaTime);
    }

    internal override void OnSetData(BattleLogic battleLogic, LogicDataBase logicData)
    {
        base.OnSetData(battleLogic, logicData);
        _chainData = logicData as LogicChainData;
        _speed = (Fix64)_chainData.chainInfo.speed;
        _chainDuration = (Fix64)_chainData.chainInfo.lifeTime;
        _dotInterval = (Fix64)_chainData.chainInfo.dotInterval;
        InitPos();
    }

    private void InitPos()
    {
        SimpleVector2 offset = _chainData.chainInfo.initRelaPos;
        _initOffsetX = (Fix64)offset.x;
        _initOffsetY = (Fix64)offset.y;
        int sign = Caster.Forward == FaceDir.Right ? 1 : -1;
        LogicPos = Caster.LogicPos + new FixVector3(_initOffsetX * sign, _initOffsetY, Fix64.Zero);
    }

    private void UpdatePos(Fix64 deltaTime)
    {
        if (_isChain)
        {
            LogicPos = _chainData.target.HitPos;
        }
        else
        {
            FixVector3 offset = _chainData.target.HitPos - LogicPos;
            Fix64 sqrDistance = FixVector3.SqrMagnitude(offset);
            Fix64 moveStep = deltaTime * _speed;
            if (sqrDistance > moveStep * moveStep)
            {
                SetLogicPosOnly(LogicPos + offset.GetNormalized() * moveStep);
            }
            else
            {
                SetLogicPosOnly(_chainData.target.HitPos);
                DoChain();
            }
        }
    }

    private void UpdateLifeTime(Fix64 deltaTime)
    {
        if (_isChain)
        {
            _tick += deltaTime;
            if (_tick >= _chainDuration)
            {
                OnDispose();
            }
        }
    }

    private void UpdateDotHit(Fix64 deltaTime)
    {
        if (_isChain && _chainData.chainInfo.hasDotHit)
        {
            _dotTick -= deltaTime;
            if (_dotTick <= Fix64.Zero)
            {
                _dotTick = _dotInterval;
                DoHit(_chainData.chainInfo.dotHitNode);
            }
        }
    }

    private void DoChain()
    {
        _isChain = true;
        if (_chainData.chainInfo.hasChainHit)
        {
            DoHit(_chainData.chainInfo.chainHitNode);
        }
    }

    private void DoBreak()
    {
        _isChain = false;
        if (_chainData.chainInfo.hasBreakHit)
        {
            DoHit(_chainData.chainInfo.breakHitNode);
        }
    }

    private void DoHit(SkillHitBaseNode hitNode)
    {
        var context = BattleLogic.ComputeComponent.OnBeginHit(Caster, _chainData.skillId, _chainData.skillLv);
        BattleLogic.ComputeComponent.OnHit(_chainData.target, hitNode, context);
        BattleLogic.ComputeComponent.OnEndHit(context);
    }

    public LogicChainData ChainData => _chainData;
    public bool IsChain => _isChain;

    public override LogicLiveObject Caster => _chainData.caster;
}
