using Excel;
using FightLogic_Hotfix.Scripts.Battle;
using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.Data.LogicData;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;

public class LogicMagicCircle : LogicSkillObject
{
    private static readonly Fix64 CHECK_INTERVAL = (Fix64)0.3;

    private LogicMagicCircleData _magicCircleData;
    private MagicCircleInfo _circleInfo;
    private PetSkillConfig _skillConfig;
    private SkillEffect_Explode _endExplodeSkillEffect;
    private Fix64 _lifeTime;
    private Fix64 _radius;
    private Fix64 _xLength;
    private Fix64 _zLength;
    private Fix64 _centerOffsetX;
    private Fix64 _dotInterval;

    private Fix64 _lifeTick;
    private Fix64 _checkTick;
    private Fix64 _dotTick;

    private List<LogicLiveObject> _targetList = new List<LogicLiveObject>();
    public LogicMagicCircle(LogicObjectType objectType) : base(objectType)
    {
    }

    public override void OnDispose()
    {
        AllTargetsExit();
        _skillConfig = null;
        if (_endExplodeSkillEffect != null)
        {
            SkillEffectManager.Instance.Free(_endExplodeSkillEffect);
            _endExplodeSkillEffect = null;
        }
        base.OnDispose();
    }


    internal override void OnSetData(BattleLogic battleLogic, LogicDataBase logicData)
    {
        base.OnSetData(battleLogic, logicData);
        _magicCircleData = logicData as LogicMagicCircleData;
        _skillConfig = LogicConfigManager.Instance.PetSkillConfig_skillid[_magicCircleData.skillId];

        _circleInfo = _magicCircleData.circleInfo;
        _radius = (Fix64)_circleInfo.rangeInfo.radias;
        _xLength = (Fix64)_circleInfo.rangeInfo.xLength;
        _zLength = (Fix64)_circleInfo.rangeInfo.zLength;
        _centerOffsetX = (Fix64)_circleInfo.rangeInfo.centerOffsetX;
        _lifeTime = (Fix64)_circleInfo.lifeTime;
        _dotInterval = (Fix64)_circleInfo.dotInterval;

        _lifeTick = Fix64.Zero;
        _checkTick = Fix64.Zero;
        _dotTick = Fix64.Zero;

        if (_circleInfo.endExplodeId > 0)
        {
            List<float> abilityList = new List<float>() { (int)SkillEffectType.Explode, 0, _circleInfo.endExplodeId };
            _endExplodeSkillEffect = SkillEffectManager.Instance.Obtain(abilityList) as SkillEffect_Explode;
        }

        InitPos();
    }

    private void InitPos()
    {
        if (_magicCircleData.fixedLocation == null)
        {
            var rangeSubType = _circleInfo.rangeInfo.rangeSubType;
            var logicCaster = _magicCircleData.caster;
            switch (rangeSubType)
            {
                case SKILL_RANGE_SUB_TYPE.SelfAround:
                    if (logicCaster != null)
                    {
                        LogicPos = logicCaster.LogicPos;
                    }
                    break;
                case SKILL_RANGE_SUB_TYPE.TargetAround:
                    var target = logicCaster.GetSkillTarget(_magicCircleData.skillId);
                    if (target != null)
                    {
                        LogicPos = target.LogicPos;
                    }
                    break;
                case SKILL_RANGE_SUB_TYPE.SelfFront:
                    var zPos = logicCaster.LogicPosZ;
                    var xOffset = _xLength / 2;
                    xOffset *= logicCaster.Forward == FaceDir.Right ? 1 : -1;
                    var xPos = logicCaster.LogicPosX + xOffset;
                    LogicPos = new FixVector3(xPos, Fix64.Zero, zPos);
                    break;
            }
            LogicPos += new FixVector3(_centerOffsetX, Fix64.Zero, Fix64.Zero);
        }
        else
        {
            LogicPos = _magicCircleData.fixedLocation.Value;
        }
    }

    protected override void OnUpdate(Fix64 deltaTime)
    {
        base.OnUpdate(deltaTime);
        UpdatePos(deltaTime);
        UpdateTargets(deltaTime);
        UpdateDot(deltaTime);
        UpdateLifeTime(deltaTime);
    }

    private void UpdatePos(Fix64 deltaTime)
    {
        if (_circleInfo.rangeInfo.isFollow)
        {
            InitPos();
        }
    }

    private void UpdateTargets(Fix64 deltaTime)
    {
        _checkTick -= deltaTime;
        if (_checkTick <= Fix64.Zero)
        {
            _checkTick = CHECK_INTERVAL;
            var selectTargets = SelectTargets();
            var removeList = new List<LogicLiveObject>(_targetList);
            LogicLiveObject target;
            if (selectTargets != null)
            {
                for (var i = 0; i < selectTargets.Count; i++)
                {
                    target = selectTargets[i];
                    if (_targetList.Contains(target))
                    {
                        removeList.Remove(target);
                    }
                    else
                    {
                        TargetEnter(target);
                    }
                }
            }
            for (var i = 0; i < removeList.Count; i++)
            {
                TargetExit(removeList[i]);
            }
        }
    }

    private void UpdateDot(Fix64 deltaTime)
    {
        _dotTick -= deltaTime;
        if (_dotTick <= Fix64.Zero)
        {
            _dotTick = _dotInterval;
            HitAll(_circleInfo.dotHitNode);
        }
    }

    private void UpdateLifeTime(Fix64 deltaTime)
    {
        _lifeTick += deltaTime;
        if (_lifeTick >= _lifeTime)
        {
            OnFinish();
        }
    }

    private void OnFinish()
    {
        OnEndExplode();
        OnDispose();
    }

    private void TargetEnter(LogicLiveObject target)
    {
        HitOne(target, _circleInfo.enterHitNode);
        _targetList.Add(target);
    }

    private void TargetExit(LogicLiveObject target)
    {
        HitOne(target, _circleInfo.exitHitNode);
        _targetList.Remove(target);
    }

    private void AllTargetsExit()
    {
        for (var i = _targetList.Count - 1; i >= 0; i--)
        {
            TargetExit(_targetList[i]);
        }
    }

    private List<LogicLiveObject> SelectTargets()
    {
        MagicCircleInfo circleInfo = _magicCircleData.circleInfo;
        List<LogicLiveObject> targetList = null;
        switch (circleInfo.rangeInfo.rangeType)
        {
            case SKILL_RANGE_TYPE.FullScreen:
                targetList = BattleLogic.LogicObjectManager.GetLiveListInAll(Caster.Gid, Caster.Camp, TARGET_CAMP_TYPE.All, _skillConfig.nothitbasement);
                break;
            case SKILL_RANGE_TYPE.Range:
                switch (circleInfo.rangeInfo.shape)
                {
                    case SKILL_AOE_RANGE_SHAPE.Circle:
                        targetList = BattleLogic.LogicObjectManager.GetLiveListInCircle(LogicPos, _radius, Caster.Gid, Caster.Camp, TARGET_CAMP_TYPE.All, _skillConfig.nothitbasement);
                        break;
                    case SKILL_AOE_RANGE_SHAPE.Rectangle:
                        targetList = BattleLogic.LogicObjectManager.GetLiveListInRectangle(LogicPos, _xLength, _zLength, Caster.Gid, Caster.Camp, TARGET_CAMP_TYPE.All, _skillConfig.nothitbasement);
                        break;
                }
                break;

        }
        targetList = SkillTargetConditionCheckUtil.Filt(Caster, targetList, circleInfo.targetConditions);
        return targetList;
    }

    private void HitAll(SkillHitBaseNode hitNode)
    {
        if (hitNode == null && _targetList.Count > 0)
            return;
        var context = BattleLogic.ComputeComponent.OnBeginHit(Caster, _magicCircleData.skillId, _magicCircleData.skillLv);
        BattleLogic.ComputeComponent.OnHit(_targetList, hitNode, context);
        BattleLogic.ComputeComponent.OnEndHit(context);
    }

    private void HitOne(LogicLiveObject target, SkillHitBaseNode hitNode)
    {
        if (hitNode == null)
            return;
        var context = BattleLogic.ComputeComponent.OnBeginHit(Caster, _magicCircleData.skillId, _magicCircleData.skillLv);
        BattleLogic.ComputeComponent.OnHit(target, hitNode, context);
        BattleLogic.ComputeComponent.OnEndHit(context);
    }

    private void OnEndExplode()
    {
        _endExplodeSkillEffect?.DoExplode(this, Caster, 1, null);
    }

    public LogicMagicCircleData MagicCircleData => _magicCircleData;

    public override LogicLiveObject Caster => _magicCircleData.caster;
}
