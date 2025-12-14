using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MistUnitHudItem_CasterBar : MistUnitHudItem
{
    public Slider CasterBar;
    public Text CastName;

    private PlayerUnit _player;

    protected override void OnReactive()
    {
        _player = _unit as PlayerUnit;
        CastName.text = MistBattleEnvironment.LocalStringGetter(_player.BuffSlot.ProgressBuff.BuffConfig.name);
    }

    protected override void OnDispose()
    {
        _player = null;
    }

    private void Update()
    {
        if (!_isDispose)
            CasterBar.value = 1 - _player.BuffSlot.ProgressBuff.LifePer;
    }
}
