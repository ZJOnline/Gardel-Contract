using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MistUnitHudItem_BeWanted : MistUnitHudItem
{
    public Text TxtTimeRemain;
    public Slider Slider;

    private PlayerUnit _player;
    int _updateRemainSec = -1;

    protected override void OnReactive()
    {
        _player = _unit as PlayerUnit;
    }

    protected override void OnDispose()
    {
        _player = null;
        _updateRemainSec = -1;
    }

    private void Update()
    {
        if (_isDispose)
            return;
        UpdateProgress();
    }

    private void UpdateProgress()
    {
        int remainTimeInt = (int)_player.BeWantedRemainTime;
        if (_updateRemainSec != remainTimeInt)
        {
            _updateRemainSec = remainTimeInt;
            var timeSpan = new TimeSpan(0, 0, Mathf.Clamp(_updateRemainSec, 0, int.MaxValue));
            TxtTimeRemain.text = timeSpan.ToAutoHourMinuteSecondString();
        }
        Slider.value = _player.BeWantedRemainTimePer;
    }
}
