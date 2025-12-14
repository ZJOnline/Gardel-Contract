using GameClass;
using UnityEngine.UI;

public class MistUnitHudItem_HpBar : MistUnitHudItem
{
    public Slider PetHPBar;

    protected override void OnReactive()
    {
        _unit.OnPropertyChangedEvent += DataContext_OnPropertyChangedEvent;
        UpdateProgress();
    }

    protected override void OnDispose()
    {
        _unit.OnPropertyChangedEvent -= DataContext_OnPropertyChangedEvent;
    }

    private void UpdateProgress()
    {
        PetHPBar.value = _unit.RemainHpRate;
    }

    private void DataContext_OnPropertyChangedEvent(ETModel.Proto.MistUnitPropTypeEnum propType, long oldValue, long newValue)
    {
        if (propType == ETModel.Proto.MistUnitPropTypeEnum.MuptUnitRemainHp
            || propType == ETModel.Proto.MistUnitPropTypeEnum.MuptUnitMaxHp)
        {
            UpdateProgress();
        }
    }
}
