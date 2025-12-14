using GameClass;
using System;
using UnityEngine;
using UnityEngine.UI;

public class MistUnitHudItem_LifeTimeBar : MistUnitHudItem
{
    public Slider LifeTimeBar;
    public Text TxtTime;
    public GameObject DoneIcon;

    int _updateRemainSec = -1;

    protected override void OnReactive()
    {
        if (_unit.UnitType == ETModel.Proto.MistUnitTypeEnum.MutSelfChooseBox)
        {
            _unit.OnComplexPropertyChangedEvent += UpdateDoneIcon;
        }
        UpdateDoneIcon();
        UpdateProgress();
    }


    protected override void OnDispose()
    {
        if (_unit.UnitType == ETModel.Proto.MistUnitTypeEnum.MutSelfChooseBox)
        {
            _unit.OnComplexPropertyChangedEvent -= UpdateDoneIcon;
        }
        _updateRemainSec = -1;
    }

    private void Update()
    {
        if (_isDispose)
            return;
        UpdateProgress();
    }

    private void UpdateDoneIcon()
    {
        if(_unit is SelfChooseBoxUnit chooseBox)
        {
            bool isShow = chooseBox.IsGettedAll;
            DoneIcon.SetActive(isShow);
        }
    }

    private void UpdateProgress()
    {
        int remainSec = (int)(0.001f * (_unit.DeadTimeStamp - MonoCommonTools.DateTimeToTimestampMono(MistBattleEnvironment.ServerTimeGetter.Invoke())));
        if (_updateRemainSec != remainSec)
        {
            _updateRemainSec = remainSec;
            var timeSpan = TimeSpan.FromSeconds(Mathf.Clamp(_updateRemainSec, 0, long.MaxValue));
            TxtTime.text = timeSpan.ToAutoHourMinuteSecondString();
        }
        LifeTimeBar.value = (float)remainSec / _unit.LifeTime;
    }
}
