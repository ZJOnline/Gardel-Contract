using System.Collections.Generic;

/// <summary>
/// 默认触发器拥有者为效果释放者；不同触发条件，效果目标者不同
/// </summary>
public class SkillTriggerProcessor_SkillEffect : SkillTriggerProcessorBase
{
    private List<SkillEffectBase> _skillEffectList;
    protected override void OnInit()
    {
        InitSkillEffect();
    }

    protected override void OnDispose()
    {
        DisposeSkillEffect();
    }

    public override void Do(int count)
    {
        for (var i = 0; _skillEffectList != null && i < _skillEffectList.Count; i++)
        {
            _skillEffectList[i].Do(_trigger.Owner, _listener.GetSkillEffectTarget(), count);
        }
    }

    public override void Undo(int count)
    {
        for (var i = 0; i < _skillEffectList.Count; i++)
        {
            _skillEffectList[i].Undo(_trigger.Owner, _listener.GetSkillEffectTarget(), count);
        }
    }

    private void InitSkillEffect()
    {
        _skillEffectList = SkillEffectManager.Instance.ObtainList(_args);
    }

    private void DisposeSkillEffect()
    {
        SkillEffectManager.Instance.FreeList(_skillEffectList);
        _skillEffectList = null;
    }
}
