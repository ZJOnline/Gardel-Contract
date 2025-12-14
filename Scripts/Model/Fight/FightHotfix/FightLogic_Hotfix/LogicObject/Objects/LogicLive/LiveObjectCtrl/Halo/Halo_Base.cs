using Excel;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;

public abstract class Halo_Base
{
    protected LogicHaloCtrl _ctrl;
    protected PetSkillHaloConfig _config;
    protected Fix64 _range;
    protected TARGET_CAMP_TYPE _campMask;
    protected List<SkillEffectBase> _skillEffectList = new List<SkillEffectBase>();
    private List<SkillTargetConditionBase> _tarCondList = new List<SkillTargetConditionBase>();

    public abstract HaloType HaloType { get; }
    protected abstract void OnInit();
    protected abstract void OnDispose();

    public void Init(LogicHaloCtrl ctrl, PetSkillHaloConfig config)
    {
        _ctrl = ctrl;
        _config = config;
        _range = (Fix64)_config.range;
        _campMask = (TARGET_CAMP_TYPE)_config.campmask;
        _skillEffectList = SkillEffectManager.Instance.ObtainList(config.skilleffect);
        InitTarConditions();
        OnInit();
    }

    public virtual void OnUpdate(Fix64 deltaTime) { }

    public void Dispose()
    {
        OnDispose();
        SkillEffectManager.Instance.FreeList(_skillEffectList);
        _tarCondList.Clear();
        _ctrl = null;
        _config = null;
    }

    protected void DoSkillEffectList(LogicLiveObject target, bool needCheckCondition = true)
    {
        if (needCheckCondition && !CheckTargetCondition(target))
        {
            return;
        }
        for (var i = 0; i < _skillEffectList.Count; i++)
        {
            _skillEffectList[i].Do(Owner, target, 1);
        }
    }

    protected void UndoSkillEffectList(LogicLiveObject target)
    {
        for (var i = 0; i < _skillEffectList.Count; i++)
        {
            _skillEffectList[i].Undo(Owner, target, 1);

        }
    }

    private void InitTarConditions()
    {
        for (var i = 0; i < _config.targetcondition.Count;i++)
        {
            _tarCondList.Add(SkillTargetConditionBase.InstanceSkillTargetCondition(_config.targetcondition[i]));
        }
    }
    protected bool CheckTargetCondition(LogicLiveObject target)
    {
        return SkillTargetConditionCheckUtil.Check(Owner, target, _tarCondList);
    }

    public LogicLiveObject Owner => _ctrl.LogicLiveObject;
    public int ConfigId => _config.id;
}
