using Excel;
using FightLogic_Hotfix.Scripts.Battle;
using FightLogic_Hotfix.Scripts.Data.LogicData;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.LogicObject.LogicCtrl.Skill;
using FightLogic_Hotfix.Scripts.LogicObject.Objects.LogicLive.LiveObjectCtrl.AI;
using FightLogic_Hotfix.Scripts.LogicObject.Objects.LogicLive.LiveObjectCtrl.Path;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class LogicSummon : LogicLiveObject
{
    private LogicSummonData _summonData;
    private SummonConfig _summonConfig;

    private bool _canPathByConfig;
    private bool _canSelectByConfig;
    public LogicSummon(LogicObjectType objectType) : base(objectType)
    {
        _haloCtrl = new LogicHaloCtrl(this);
        _skillCtrl = new LogicSkillCtrl(this);
        _aiCtrl = new LogicAICtrl(this);
        _bornCtrl = new LogicBornCtrl(this);
        _deathCtrl = new LogicDeathCtrl(this);
        _buffCtrl = new LogicBuffCtrl(this);
        _scaleCtrl = new LogicScaleCtrl(this);
        _pathCtrl = new LogicPathCtrl(this);
    }

    internal override void OnSetData(BattleLogic battleLogic, LogicDataBase logicData)
    {
        _summonData = logicData as LogicSummonData;
        _summonConfig = SummonUtil.GetConfig(_summonData.summonCfgId);
        _canPathByConfig = _summonConfig.canpath == 1;
        _canSelectByConfig = _summonConfig.isselectable == 1;

        base.OnSetData(battleLogic, logicData);

        _skillCtrl.InitSkillCtrl(_summonData.skillList);
        _bornCtrl.InitBornCtrl(_summonData.bornId, OnBorn);
        _scaleCtrl.ChangeZoomScale((Fix64)_summonConfig.scale);
    }

    private void OnBorn()
    {
        EnableAI(_isAIEnable);
        if (_canPathByConfig)
        {
            _pathCtrl.InitPathCtrl(Speed);
        }
        CastEvent(FightLogic_Hotfix.Scripts.Data.LogicObjectEvent.OnBorn);
    }

    public LogicSummonData SummonData => _summonData;
    public SummonConfig SummonConfig => _summonConfig;

    public LogicLiveObject Caster => _summonData.caster;

    public bool IsFollowOwnerDeath => _summonConfig.followownerdeath == 1;

    public override bool CanPath => base.CanPath && _canPathByConfig;
    public override bool IsSelectable => base.IsSelectable && _canSelectByConfig;

    public override int Level => _summonData.caster.Level;
    public override int Rarity => _summonData.caster.Rarity;
    public override int Race => _summonData.caster.Race;
}
