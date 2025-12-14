using ETModel;
using FightLogic_Hotfix.Scripts.Core.FSM;
using FightLogic_Hotfix.Scripts.LogicObject;

public class CameraState_Normal : State<FightCameraSM>
{
    private bool _isDragCard;
    private bool _isDragCamera;

    private const int TOTAL_DELAY_FRAME = 120;
    private int _delayFrame;

    private const int TOTAL_CHECK_FRAME = 60;
    private int _checkFrame;
    public CameraState_Normal(FightCameraSM owner) : base(owner)
    {
    }

    public override void OnEnter(object param)
    {
        base.OnEnter(param);

        EventManager.Regist(ETModel.EventId.FightBeginDragCard, OnBeginDragCard);
        EventManager.Regist(ETModel.EventId.FightEndDragCard, OnEndDragCard);
        EventManager.Regist(ETModel.EventId.FightCancelDragCard, OnEndDragCard);
    }

    public override void OnExit()
    {
        base.OnExit();

        EventManager.UnRegist(ETModel.EventId.FightBeginDragCard, OnBeginDragCard);
        EventManager.UnRegist(ETModel.EventId.FightEndDragCard, OnEndDragCard);
        EventManager.UnRegist(ETModel.EventId.FightCancelDragCard, OnEndDragCard);
    }

    public override void Update()
    {
        base.Update();

        var isDragging = UpdateDrag();
        if (isDragging)
            return;

        UpdateAutoFollow();
    }

    private bool UpdateDrag()
    {
        var isDragging = Owner.FightCamera.IsDragging;
        if (isDragging)
        {
            Owner.FightCamera.Drag();
            ResetDelayFrame();
        }
        return isDragging;
    }

    private void UpdateAutoFollow()
    {
        if (!Owner.FightCamera.IsEnableAutoControl || !Owner.BattleLogic.IsAutoFight())
            return;

        if (_isDragCard)
        {
            return;
        }

        
        if (_delayFrame <= 0)
        {
            _checkFrame--;
            if (_checkFrame <= 0)
            {
                _checkFrame = TOTAL_CHECK_FRAME;
                LogicLiveObject logicPet = Owner.BattleLogic.LogicObjectManager.GetFrontPet(Owner.BattleLogic.SelfCamp);
                if (logicPet == null)
                {
                    Owner.FightCamera.Follow((float)Owner.BattleLogic.SelfBasement.LogicPosX);
                }
                else
                {
                    Owner.FightCamera.Follow((float)logicPet.LogicPosX);
                }
            }
        }
        else
        {
            _delayFrame--;
        }
    }


    private void OnBeginDragCard(object data)
    {
        _isDragCard = true;
    }

    private void OnEndDragCard(object data)
    {
        _isDragCard = false;
        ResetDelayFrame();
    }

    private void ResetDelayFrame()
    {
        _delayFrame = TOTAL_DELAY_FRAME;
    }
}
