using Excel;
using FightLogic_Hotfix.Scripts.Battle;
using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.Data.LogicData;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.LogicObject.LogicCtrl;
using FightLogic_Hotfix.Scripts.LogicObject.Objects.LogicBullet;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;

public class LogicAroundBulletCtrl : LiveObjectCtrlBase
{
    private bool _isInit;
    private List<LogicBullet> _bulletList = new List<LogicBullet>();
    private List<LogicBullet> _readyList = new List<LogicBullet>();
    private List<LogicBullet> _unreadyList = new List<LogicBullet>();
    private Dictionary<LogicBullet, LogicLiveObject> _readyEmitDic = new Dictionary<LogicBullet, LogicLiveObject>();

    private PetSkillAroundBullet _config;
    private Fix64 _emitInterval;
    private Fix64 _seekTargetRadius;
    private TARGET_CAMP_TYPE _campMask;

    private readonly Fix64 AutoEmitThinkTime = Fix64.One;
    private Fix64 _lastThinkTime = -Fix64.Thousand;
    private Fix64 _lastEmitTime = Fix64.Zero;
    private Fix64 _tick = Fix64.Zero;

    private List<SkillEffectBase> _skillEffectList;

    public LogicAroundBulletCtrl(LogicLiveObject logicObject) : base(logicObject)
    {
    }

    protected override void OnDispose()
    {
        _isInit = false;
        _config = null;
        for (var i = 0; i < _bulletList.Count; i++)
        {
            _bulletList[i].OnDispose();
        }
        _readyList.Clear();
        _unreadyList.Clear();
        _readyEmitDic.Clear();
        if (_skillEffectList != null)
        {
            SkillEffectManager.Instance.FreeList(_skillEffectList);
            _skillEffectList = null;
        }
    }


    protected override void OnUpdate(Fix64 deltaTime)
    {
        if(_isInit)
        {
            _tick += deltaTime;
            UpdateReadyEmit(deltaTime);
            UpdateAutoEmit(deltaTime);
        }
    }

    public void InitAroundBulletCtrl()
    {
        _isInit = true;
    }

    private void UpdateReadyEmit(Fix64 deltaTime)
    {
        if (_readyEmitDic.Count > 0 && _tick - _lastEmitTime >= _emitInterval)
        {
            _lastEmitTime = _tick;
            DoEmit();
        }
    }

    private void UpdateAutoEmit(Fix64 deltaTime)
    {
        if (_config == null)
            return;
        if (_config.isautoemit && _unreadyList.Count > 0)
        {
            if (_tick - _lastThinkTime >= AutoEmitThinkTime)
            {
                bool result = TryAutoEmitOneBullet();
                if (!result)
                {
                    _lastThinkTime = _tick;
                }
            }
        }
    }

    private void InitConfig(int cfgId)
    {
        if (_config == null || _config.id != cfgId)
        {
            _config = LogicConfigManager.Instance.PetSkillAroundBullet_id[cfgId];
            _emitInterval = (Fix64)_config.interval;
            _skillEffectList = SkillEffectManager.Instance.ObtainList(_config.skilleffect);
            _seekTargetRadius = (Fix64)_config.radius;
            _campMask = (TARGET_CAMP_TYPE)_config.camp;
        }
    }

    internal void AddAroundBullet(int cfgId, int num)
    {
        InitConfig(cfgId);
        for (var i = 0; i < num; i++)
        {
            AddOneBullet(cfgId);
        }
    }

    private void AddOneBullet(int cfgId)
    {
        if (_bulletList.Count >= Config.maxnum)
            return;

        LogicBulletData data = new LogicBulletData();
        data.bulletType = BulletType.Around;
        data.caster = LogicLiveObject;
        data.skillEffectListForAround = _skillEffectList;
        data.hitEffectIdForAround = _config.hiteffectid;
        BulletInfo bulletInfo = new BulletInfo();
        data.bulletInfo = bulletInfo;
        bulletInfo.pathType = BULLET_PATH_TYPE.Trace;
        bulletInfo.xLength = 0.5f;
        bulletInfo.zLength = 0.5f;
        bulletInfo.speed = _config.emitspeed;
        bulletInfo.initRelaPos = new SimpleVector2(_config.emitpoint[0], _config.emitpoint[1]);
        bulletInfo.isHitPasser = false;
        bulletInfo.isPenetrate = true;
        bulletInfo.returnCount = 0;
        BulletEventEffect eventEffect = new BulletEventEffect();
        bulletInfo.eventEffect = eventEffect;
        eventEffect.FromConfig(_config.fxid);

        LogicBullet bullet = LogicLiveObject.BattleLogic.CreateLogicObject(data) as LogicBullet;
        _bulletList.Add(bullet);
        _unreadyList.Add(bullet);
        LogicLiveObject.CastEvent(LogicObjectEvent.AddAroundBullet, bullet.Gid, _config);
    }

    public void EmitAllBulletsToTarget(LogicLiveObject target)
    {
        for (var i = 0; i < _bulletList.Count; i++)
        {
            AddToReadyList(_bulletList[i], target);
        }
    }

    private bool TryAutoEmitOneBullet()
    {
        LogicBullet bullet = _unreadyList[0];
        List<LogicLiveObject> targetList = LogicLiveObject.BattleLogic.LogicObjectManager.GetLiveListInCircle(
            LogicLiveObject.LogicPos,
            _seekTargetRadius,
            LogicLiveObject.Gid,
            LogicLiveObject.Camp,
            _campMask,
            false);
        if (targetList != null && targetList.Count > 0)
        {
            AddToReadyList(bullet, targetList[0]);
            return true;
        }
        else
        {
            return false;
        }
    }

    private void AddToReadyList(LogicBullet bullet, LogicLiveObject target)
    {
        if (!_readyEmitDic.ContainsKey(bullet))
        {
            _readyList.Add(bullet);
            _readyEmitDic.Add(bullet, target);
            _unreadyList.Remove(bullet);
        }
    }

    private void DoEmit()
    {
        LogicBullet bullet = _readyList[0];
        bullet.BulletData.target = _readyEmitDic[bullet];
        _readyList.RemoveAt(0);
        _readyEmitDic.Remove(bullet);
        _bulletList.Remove(bullet);
        LogicLiveObject.CastEvent(LogicObjectEvent.RemoveAroundBullet, bullet.Gid);
        bullet.Emit();
    }

    public PetSkillAroundBullet Config => _config;
    public List<LogicBullet> BulletList => _bulletList;
}
