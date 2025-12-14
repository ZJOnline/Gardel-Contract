using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MistUnitHudItem_BuildingPower : MistUnitHudItem
{
    public Text BuildingPowerTitle;
    public Text PowerText;

    protected override void Awake()
    {
        base.Awake();
        BuildingPowerTitle.text = MistBattleEnvironment.LocalStringGetter(2207);
    }
    public void SetPower(string power)
    {
        PowerText.text = power;
    }
}
