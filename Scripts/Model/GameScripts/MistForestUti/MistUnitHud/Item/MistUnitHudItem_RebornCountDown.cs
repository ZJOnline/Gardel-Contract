using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MistUnitHudItem_RebornCountDown : MistUnitHudItem
{
    public Text TxtTimeRemain;
    public Slider SliderProgress;

    int _updateRemainSec = -1;


    protected override void OnDispose()
    {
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
        int alreadyDeadSec = (int)(0.001f * (MonoCommonTools.DateTimeToTimestampMono(MistBattleEnvironment.ServerTimeGetter.Invoke()) - _unit.DeadTimeStamp));
        int rebornSec = _unit.RebornTime;
        int remainSec = rebornSec - alreadyDeadSec;
        if (_updateRemainSec != remainSec)
        {
            _updateRemainSec = remainSec;
            var timeSpan = TimeSpan.FromSeconds(Mathf.Clamp(_updateRemainSec, 0, long.MaxValue));
            TxtTimeRemain.text = MistBattleEnvironment.LocalStringGetter(782127) + timeSpan.ToAutoHourMinuteSecondString();
        }
        SliderProgress.value = (float)remainSec / rebornSec;
    }
}
