using GameClass;
using System;
using UnityEngine;
using UnityEngine.UI;

public class MistUnitHudItem_KeyCountDown : MistUnitHudItem
{
    public Text KeyTimeRemain;
    public Slider KeyProgress;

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
        int remainTime = (int)_player.BossWaitingRemainTime;
        if (_updateRemainSec != remainTime)
        {
            _updateRemainSec = remainTime;
            var timeSpan = new TimeSpan(0, 0, Mathf.Clamp(_updateRemainSec, 0, int.MaxValue));
            KeyTimeRemain.text = timeSpan.ToAutoHourMinuteSecondString();
        }
        KeyProgress.value = _player.BossWaitingRemainTimePer;
    }
}
