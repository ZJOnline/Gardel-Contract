using ETHotfix;
using Excel;
using FightLogic_Hotfix.Scripts.Battle;
using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class SkillTrigger
{
    private LogicLiveObject _owner;//触发器拥有者
    private LogicLiveObject _attacker;//触发器释放者
    private PetSkillTriggerConfig _config;
    private Fix64 _odds;
    private Fix64 _cd;
    private Fix64 _triggerTime;
    private int _triggerCount;
    private SkillTriggerListenerBase _listener;
    private SkillTriggerProcessorBase _processor;
    public SkillTrigger(int configId, LogicLiveObject owner, LogicLiveObject attacker)
    {
        _owner = owner;
        _attacker = attacker;
        _config = LogicConfigManager.Instance.PetSkillTriggerConfig_id[configId];
        _odds = (Fix64)_config.odds;
        _cd = (Fix64)_config.cd;
        _listener = SkillTriggerListenerBase.Instantiate(_config.condition[0]);
        _processor = SkillTriggerProcessorBase.Instantiate(_config.triggertype, _config.triggerparam, this, _listener);
        _listener.Init(this, _config.condition, TryTrigger, RevertTrigger);
    }

    public void Dispose()
    {
        _listener.Dispose();
        _listener = null;
        _processor.Dispose();
        _processor = null;
        _owner = null;
        _attacker = null;
    }

    private bool TryTrigger(int count)
    {
        if (CheckAvaible())
        {
            _triggerCount++;
            _triggerTime = _owner.BattleLogic.BattleTime + _cd;
            Trigger(count);
            return true;
        }
        return false;
    }

    private void Trigger(int count)
    {
        _processor?.Do(count);
    }

    private void RevertTrigger(int count)
    {
        _processor?.Undo(count);
    }

    private bool CheckAvaible()
    {
        return CheckOdds() && CheckCount() && CheckCD() && !_owner.IsDead;
    }

    private bool CheckOdds()
    {
        return _owner.BattleLogic.Random.IsInRate(_odds);
    }

    private bool CheckCount()
    {
        return _config.maxtimes <= 0 || _triggerCount < _config.maxtimes;
    }

    private bool CheckCD()
    {
        if (_cd > Fix64.Zero)
        {
            return _owner.BattleLogic.BattleTime > _triggerTime;
        }
        return true;
    }

    public LogicLiveObject Owner => _owner;
    public LogicLiveObject Attacker => _attacker;
}
