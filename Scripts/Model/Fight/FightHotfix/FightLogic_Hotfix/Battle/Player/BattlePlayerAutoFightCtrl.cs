using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class BattlePlayerAutoFightCtrl : BattlePlayerBaseCtrl
{
    static class InternalAutoSwitchType
    {
        public const int Init = 0;
        public const int Offline = 1;
    }

    FightOperationProcessor_InternalAuto _internalAuto;
    FightOperationProcessor_ExternalAuto _externalAuto;
    private int _internalAutoSwitch;

    protected override void OnInit()
    {
        if (_camp == BattleLogic.SelfCamp)//自己，手动控制开启
        {
            BattleLogic.EventComponent.Regist(ETModel.EventId.UpdateAutoFight, ChangeExternalAuto);
            _externalAuto = new FightOperationProcessor_ExternalAuto(BattleLogic, _camp);
            IsExternalAutoOpen = BattleLogic.FightStartData.openExternalAuto;
        }
        _internalAuto = new FightOperationProcessor_InternalAuto(BattleLogic, _camp);
        SetInternalAutoSwitch(InternalAutoSwitchType.Init, PlayerInfo.isInternalAuto);
    }

    protected override void OnDispose()
    {
        if (_camp == BattleLogic.SelfCamp)//自己，手动控制开启
        {
            BattleLogic.EventComponent.UnRegist(ETModel.EventId.UpdateAutoFight, ChangeExternalAuto);
            _externalAuto.Dispose();
            _externalAuto = null;
        }
        _internalAuto.Dispose();
        _internalAuto = null;
    }

    public override void Update(Fix64 deltaTime)
    {
        _internalAuto.Update(deltaTime);
        _externalAuto?.Update(deltaTime);
    }

    private void ChangeExternalAuto(object data)
    {
        IsExternalAutoOpen = (bool)data;
    }

    public void SetOffline(bool isOffline)
    {
        SetInternalAutoSwitch(InternalAutoSwitchType.Offline, isOffline);
    }

    private bool IsInternalAutoOpen => _internalAutoSwitch > 0;

    private void SetInternalAutoSwitch(int switchType, bool isOpen)
    {
        if (isOpen)
        {
            _internalAutoSwitch |= 1 << switchType;
        }
        else
        {
            _internalAutoSwitch &= ~(1 << switchType);
        }
        _internalAuto.Enable = IsInternalAutoOpen;
        if (_externalAuto != null)
        {
            _externalAuto.Enable = IsExternalAutoOpen;
        }
    }

    private bool _isExternalAutoOpen;
    private bool IsExternalAutoOpen
    {
        get { return _externalAuto != null && _isExternalAutoOpen && !IsInternalAutoOpen; }
        set
        {
            _isExternalAutoOpen = value;
            if (_externalAuto != null)
            {
                _externalAuto.Enable = IsExternalAutoOpen;
            }
        }
    }

    public bool IsAuto => IsExternalAutoOpen || IsInternalAutoOpen;
    public bool CanManual => !IsInternalAutoOpen;
}
