using ETModel;
using ETModel.Proto;
using GameClass;
using System;
using UnityEngine;
using UnityEngine.UI;

public class MistUnitHudItem_Button : MistUnitHudItem
{
    public ButtonEx button;
    public Text buttonTxt;
    private CinemaCameraUITracker _tracker;
    private bool _isUpdate;

    protected override void Awake()
    {
        base.Awake();
        button.onClick.AddListener(OnClickButton);
        InitTracker();
    }

    protected override void OnReactive()
    {
        base.OnReactive();
        _unit.OnPropertyChangedEvent += OnPropertyChange;
        _isUpdate = false;
        SetTracker();
        RefreshButtonText();

        IsGray = false;
        UpdateOasisRecoverTimestamp();
    }

    protected override void OnDispose()
    {
        _unit.OnPropertyChangedEvent -= OnPropertyChange;
        base.OnDispose();
    }

    private void Update()
    {
        if (!_isUpdate)
            return;
        UpdateOasis();
    }

    private void RefreshButtonText()
    {
        //int strId = 0;
        //switch (_unit.UnitType)
        //{
        //    case MistUnitTypeEnum.MutOasis:
        //        strId = 6238;
        //        break;
        //    case MistUnitTypeEnum.MutNpc:
        //        strId = 6239;
        //        break;
        //    case MistUnitTypeEnum.MutSealColumn:
        //        strId = 900087;
        //        break;
        //    case MistUnitTypeEnum.MutBusinessMan:
        //        strId = 900087;
        //        break;
        //    case MistUnitTypeEnum.MutMazeDoor:
        //        strId = 2854;
        //        break;
        //}
        //if (strId > 0)
        //    buttonTxt.text = MistBattleEnvironment.LocalStringGetter(strId);
    }

    private void OnClickButton()
    {
        //switch (_unit.UnitType)
        //{
        //    case MistUnitTypeEnum.MutOasis:
        //        MistBattleEnvironment.Instance.EventInvoker.ClickOasis(_unit.UnitId);
        //        break;
        //    case MistUnitTypeEnum.MutNpc:
        //        NPCUnit npcUnit = _unit as NPCUnit;
        //        EventManager.Dispatch(EventId.ClickNPC, _unit.UnitId, npcUnit.TaskCfgId);
        //        break;
        //    case MistUnitTypeEnum.MutSealColumn:
        //        MistBattleEnvironment.ShowHelpTipView(6253);
        //        break;
        //    case MistUnitTypeEnum.MutBusinessMan:
        //        ClickBusiness();
        //        break;
        //    case MistUnitTypeEnum.MutMazeDoor:
        //        ClickMazeDoor();
        //        break;
        //}
    }


    private void InitTracker()
    {
        _tracker = gameObject.AddComponent<CinemaCameraUITracker>();
    }

    private void SetTracker()
    {
        _tracker.UICamera = MistBattleEnvironment.UICamera;
        _tracker.worldCamera = MistBattleEnvironment.MistCamera;
        var viewer = MistBattleEnvironment.Instance.GetViewerByUnit(_unit);
        if (viewer != null)
        {
            _tracker.trackTarget = viewer.transform;
        }
    }

    private void OnPropertyChange(MistUnitPropTypeEnum prop, long newVlaue, long oldValue)
    {
        //switch (prop)
        //{
        //    case MistUnitPropTypeEnum.MuptOasisRecoverTimestamp:
        //        UpdateOasisRecoverTimestamp();
        //        break;
        //}
    }

    private void UpdateOasisRecoverTimestamp()
    {
        //if (_unit is OasisUnit oasisUnit)
        //{
        //    bool isRecovering = oasisUnit.RecoverTimestamp > MonoCommonTools.DateTimeToTimestampMono(MistBattleEnvironment.ServerTimeGetter.Invoke());
        //    IsGray = isRecovering;
        //    _isUpdate = isRecovering;
        //}

    }


    private void UpdateOasis()
    {
        //if (_unit is OasisUnit oasisUnit)
        //{
        //    int recoverCountDown = (int)(0.001f * (oasisUnit.RecoverTimestamp - MonoCommonTools.DateTimeToTimestampMono(MistBattleEnvironment.ServerTimeGetter.Invoke())));
        //    var timeSpan = TimeSpan.FromMilliseconds(Mathf.Clamp(recoverCountDown, 0, long.MaxValue));
        //    buttonTxt.text = string.Format(TIMEREMAINFORMAT, timeSpan.Minutes, timeSpan.Seconds);
        //}
    }

    //private void ClickBusiness()
    //{
    //    if (_unit is BusinessManUnit businessManUnit)
    //    {
    //        if (businessManUnit.RemainTimes > 0)
    //        {
    //            if (businessManUnit.CardDigit > 0)
    //            {
    //                EventManager.Dispatch(EventId.ShowBusinessManChooseView, _unit.UnitId, businessManUnit.CardDigit);
    //            }
    //            else
    //            {
    //                if (businessManUnit.RemainTimes == businessManUnit.MaxTimes)
    //                {
    //                    EventManager.Dispatch(EventId.ShowBusinessManStartMsgBox, _unit.UnitId);
    //                }
    //                else
    //                {
    //                    EventManager.Dispatch(EventId.ShowBusinessManWinView, _unit.UnitId);
    //                }
    //            }
    //        }
    //        else
    //        {
    //            //MistBattleEnvironment.Instance.RaiseErrorOp(EnumErrorOp.BusinessManNoTimes);
    //        }
    //    }
    //}

    //private void ClickMazeDoor()
    //{
    //    var mazeDoorUnit = _unit as MazeDoorUnit;
    //    EventManager.Dispatch(EventId.ClickMistMazeDoor, mazeDoorUnit.UnitId, mazeDoorUnit.OpenRewardId);
    //}

    private bool _isGray;
    private bool IsGray
    {
        get { return _isGray; }
        set
        {
            if (_isGray != value)
            {
                _isGray = value;
                if (_isGray)
                {
                    UIGray.SetUIGrayInChildren(button.gameObject);
                }
                else
                {
                    UIGray.RecoveryInChildren(button.gameObject);
                }
            }
        }
    }
}
