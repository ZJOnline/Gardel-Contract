using ETModel;
using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System;
using System.Collections.Generic;

public static class BuffId
{
    //击倒buff
    public const int HitDown = 1001;
    //行走时受击buff
    public const int PathHit = 1002;
    //强制受击buff
    public const int ForceHit = 1003;
}


public class BuffBase
{
    protected LogicBuffCtrl _buffCtrl;
    protected BuffData _buffData;
    protected BuffConfig _buffConfig;
    protected BuffCondition _buffCondition;
    private bool _isDebuff;
    private bool _isControlBuff;
    private bool _isClearWhenDie;

    /// <summary>
    /// 释放buff者列表
    /// </summary>
    private Dictionary<LogicLiveObject, int> _attackerDic = new Dictionary<LogicLiveObject, int>();  //key:buff释放者 value:buff层数

    //buff特效
    private BuffEffectGroup _buffEffectGroup;

    //buff添加效果
    private List<SkillEffectBase> _activeSkillEffectList;
    //buff循环效果
    private List<SkillEffectBase> _cycleSkillEffectList;
    //buff触发效果
    private List<BuffTrigger> _buffTriggerList;
    //buff特殊效果
    private BuffFuncBase _buffFunc;
    private BuffStorageContext _storageContext;

    private Fix64 _curLifeTime;
    private Fix64 _originalLifeTime;
    private Fix64 _changeLifeTime;
    private Fix64 _lifeTimeTick;
    private Fix64 _interval;
    private Fix64 _intervalTick;
    protected bool _isFinish;
    protected int _stackCount;      //当前叠加层数（累积叠加的buff层数，无视是否可叠加字段）
    protected int _realStackCount;  //起效果的当前叠加层数（真实叠加层数）
    private bool _isCanOverlap;     //buff效果是否可叠加
    private int _maxCount;          //最大可叠加层数
    private static readonly Fix64 MinBuffLifeTime = (Fix64)0.1;//改变buff持续时间时，设定一个最小阀值

    public Action OnActiveAction;//buff叠加
    public Action OnDisposeAction;//buff销毁时
    public Action OnRemoveBefore;//buff移除前

    public void Initialize(LogicBuffCtrl ctrl, BuffData data, int count)
    {
        _buffCtrl = ctrl;
        _buffData = data;
        _buffConfig = BuffManager.Instance.GetBuffConfig(data.configId);
        _buffCondition = BuffManager.Instance.GetBuffConditionCfg(data.configId);
        _buffEffectGroup = _buffConfig.buffeffectgroupid <= 0 ? null : LogicConfigManager.Instance.BuffEffectGroup_id[_buffConfig.buffeffectgroupid];
        _isDebuff = _buffConfig.isbenefit == 2;
        _isControlBuff = _buffConfig.iscontrol == 1;
        _isClearWhenDie = !_buffConfig.notclearwhendie;

        _isCanOverlap = _buffConfig.maxstackcount > 1;
        _maxCount = Math.Max(1, _buffConfig.maxstackcount);
        _originalLifeTime = (Fix64)_buffConfig.lifetime;
        _interval = (Fix64)_buffConfig.interval;
        _changeLifeTime = Fix64.Zero;
        _lifeTimeTick = Fix64.Zero;
        _intervalTick = Fix64.Zero;

        _storageContext = new BuffStorageContext();
        InitAllEffectList();
        InitBuffFunc();
        InitBuffTrigger();
        OverLap(_buffData, count);
    }

    public void OnDispose()
    {
        OnDisposeAction?.Invoke();
        OnDeactive(_stackCount);
        DisposeBuffTrigger();
        DisposeBuffFunc();
        DisposeAllEffectList();
        _storageContext.Dispose();
        _storageContext = null;
        _buffCtrl = null;
        _buffData = null;
        _buffConfig = null;
        _buffCondition = null;
        _isFinish = false;
        _attackerDic.Clear();
        _stackCount = 0;
        _realStackCount = 0;
    }

    private void InitAllEffectList()
    {
        _activeSkillEffectList = SkillEffectManager.Instance.ObtainList(_buffConfig.addcmd);
        _cycleSkillEffectList = SkillEffectManager.Instance.ObtainList(_buffConfig.cyclecmd);
    }

    private void DisposeAllEffectList()
    {
        SkillEffectManager.Instance.FreeList(_activeSkillEffectList);
        SkillEffectManager.Instance.FreeList(_cycleSkillEffectList);
    }

    private void InitBuffTrigger()
    {
        _buffTriggerList = new List<BuffTrigger>();
        if (_buffConfig.triggerids != null && _buffConfig.triggerids.Count > 0)
        {
            for (var i = 0; i < _buffConfig.triggerids.Count; i++)
            {
                BuffTriggerConfig triggerConfig = LogicConfigManager.Instance.BuffTriggerConfig_triggerid[_buffConfig.triggerids[i]];
                if (triggerConfig == null)
                {
                    Log.Error($"Buff触发器未配置BuffTriggerConfig, BuffId:{BuffConfigId}, TriggerId:{_buffConfig.triggerids[i]}");
                }
                else
                {
                    _buffTriggerList.Add(new BuffTrigger(this, triggerConfig));
                }
            }

        }
    }

    private void DisposeBuffTrigger()
    {
        if (_buffTriggerList != null)
        {
            for (var i = 0; i < _buffTriggerList.Count; i++)
            {
                _buffTriggerList[i].Dispose();
            }
            _buffTriggerList.Clear();
            _buffTriggerList = null;
        }
    }

    private void InitBuffFunc()
    {
        if (_buffConfig.bufffunc != null && _buffConfig.bufffunc.Count > 0)
        {
            _buffFunc = BuffFuncManager.Instance.Obtain(this, _buffConfig.bufffunc, _buffConfig.bufffunctimes);
        }
    }

    private void DisposeBuffFunc()
    {
        if (_buffFunc != null)
        {
            BuffFuncManager.Instance.Free(_buffFunc);
            _buffFunc = null;
        }
    }

    /// <summary>
    /// 叠加1层
    /// </summary>
    /// <param name="buffData"></param>
    public void OverLap(BuffData buffData, int count)
    {
        _buffData = buffData;
        RefreshLifeTime();
        ResetLifeTimeTick();
        AddAttackerBuffStackCount(buffData.attacker, count);
        OnActive(count);
    }

    /// <summary>
    /// 移除某个单位添加的buff
    /// </summary>
    /// <param name="attacker"></param>
    /// <param name="count">小于0时，移除某个单位添加的所有层数</param>
    public void CancleOverLap(LogicLiveObject attacker, int count)
    {
        if (_attackerDic.ContainsKey(attacker))
        {
            if (count < 0 || count > _attackerDic[attacker])
            {
                count = _attackerDic[attacker];
            }
            RemoveAttackerBuffStackCount(attacker, count);
            OnDeactive(count);
            if (_stackCount == 0)
                _isFinish = true;
        }
    }

    private void AddAttackerBuffStackCount(LogicLiveObject attacker, int count = 1)
    {
        if (attacker == null)
            return;
        if (_attackerDic.TryGetValue(attacker, out int value))
        {
            _attackerDic[attacker] = value + count;
        }
        else
        {
            _attackerDic.Add(attacker, count);
        }
    }

    private void RemoveAttackerBuffStackCount(LogicLiveObject attacker, int count = -1)
    {
        if (attacker == null)
            return;
        if (_attackerDic.TryGetValue(attacker, out int stackCount))
        {
            if (count < 0)
            {
                _attackerDic.Remove(attacker);
            }
            else
            {
                _attackerDic[attacker] -= count;
                if (_attackerDic[attacker] <= 0)
                {
                    _attackerDic.Remove(attacker);
                }
            }
        }
    }

    private void RefreshLifeTime()
    {
        _curLifeTime = Fix64.Max(_originalLifeTime + _changeLifeTime, MinBuffLifeTime);
        if (IsControlBuff)
        {
            var tenacity = Owner.GetAttribute(FightLogic_Hotfix.Scripts.Data.AttributeEnum.Tenacity);
            _curLifeTime *= (Fix64.One - tenacity / PropertyUtil.PERSCENT_RATE);
        }
    }

    private void ResetLifeTimeTick()
    {
        _lifeTimeTick = Fix64.Zero;
    }

    public void ChangeLifeTime(Fix64 changeValue)
    {
        //对无限时间buff无效
        if (_originalLifeTime <= Fix64.Zero)
        {
            return;
        }
        _changeLifeTime += changeValue;
        RefreshLifeTime();
    }

    public bool OnUpdate(Fix64 deltaTime)
    {
        if (!_isFinish)
        {
            UpdateCmd(deltaTime);
            UpdateDuration(deltaTime);
            _buffFunc?.OnUpdate(deltaTime);
        }
        return _isFinish;
    }

    private void UpdateDuration(Fix64 deltaTime)
    {
        if (_originalLifeTime <= Fix64.Zero)
            return;
        if (!_isFinish)
        {
            _lifeTimeTick += deltaTime;
            if (_lifeTimeTick >= _curLifeTime)
            {
                _isFinish = true;
            }
        }
    }

    private void UpdateCmd(Fix64 deltaTime)
    {
        if (_interval > Fix64.Zero)
        {
            _intervalTick -= deltaTime;
            if (_intervalTick <= Fix64.Zero)
            {
                _intervalTick += _interval;
                OnCycle();
            }
        }
    }

    private void OnActive(int count)
    {
        _stackCount += count;
        if (_realStackCount < _maxCount)
        {
            int activeCount = Math.Min(_maxCount - _realStackCount, count);
            _realStackCount += activeCount;
            for (var i = 0; i < _activeSkillEffectList.Count; i++)
            {
                _activeSkillEffectList[i].Do(Attacker, Owner, activeCount);
            }
        }
        OnActiveAction?.Invoke();
    }

    private void OnDeactive(int count)
    {
        _stackCount = Math.Max(0, _stackCount - count);
        if (_stackCount < _realStackCount)
        {
            var deactiveCount = _realStackCount - _stackCount;
            _realStackCount = _stackCount;
            for (var i = 0; i < _activeSkillEffectList.Count; i++)
            {
                _activeSkillEffectList[i].Undo(Attacker, Owner, deactiveCount);
            }
        }
    }

    private void OnCycle()
    {
        for (var i = 0; i < _cycleSkillEffectList.Count; i++)
        {
            _cycleSkillEffectList[i].Do(Attacker, Owner, _realStackCount);
        }
    }

    public BuffConfig Config => _buffConfig;
    public BuffCondition BuffCondition => _buffCondition;
    public int BuffConfigId => _buffConfig.id;
    public BuffEffectGroup EffectGroupConfig => _buffEffectGroup;
    public LogicLiveObject Owner => _buffCtrl.LogicLiveObject;
    public LogicLiveObject Attacker => _buffData.attacker;
    public BuffData Data => _buffData;
    public BuffStorageContext StorageContext => _storageContext;
    public BuffFuncBase BuffFunc => _buffFunc;
    public int StackCount => _stackCount;
    public int RealStackCount => _realStackCount;
    public bool IsMaxStack => _realStackCount == _maxCount;
    public bool IsDebuff => _isDebuff;
    public bool IsControlBuff => _isControlBuff;
    public bool IsClearWhenDie => _isClearWhenDie;
    public int BenefitType => _buffConfig.isbenefit;
    public int ControlType => _buffConfig.iscontrol;
    public bool Finish { set => _isFinish = value; }
}
