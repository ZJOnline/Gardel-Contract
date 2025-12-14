using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.LogicObject.LiveObjectCtrl.Skill;
using UnityEngine.UI;

public class HudItemFinalSkillCD : BaseHudItem
{
    private Slider _slider;
    private LogicLiveObject _owner;
    private LogicSkill _finalSkill;
    protected override void OnInit()
    {
        _slider = _rectTransform.Find("Slider").GetComponent<Slider>();
        _owner = _ctrl.UnitLive.LogicLiveObject;
        _finalSkill = _owner.GetUltimateSkill();
    }

    protected override void OnDispose()
    {
        _slider = null;
        _owner = null; 
        _finalSkill = null;
    }


    public override float GetHeight()
    {
        return 10f;
    }

    public override void Update(float deltaTime)
    {
        base.Update(deltaTime);
        _slider.value = (float)((_finalSkill.CD - _finalSkill.CDTick) / _finalSkill.CD);
    }
}
