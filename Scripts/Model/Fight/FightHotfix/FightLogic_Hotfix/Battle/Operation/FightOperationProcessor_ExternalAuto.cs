using FightLogic_Hotfix.Scripts.Battle;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System;
using System.Collections.Generic;

public class FightOperationProcessor_ExternalAuto : FightOperationProcessor_Auto
{
    //拖拽中的卡牌锁定住，不能自动上阵
    protected List<string> _lockList = new List<string>();
    //记录自动战斗时，因cd中未能手动拖放成功的宠物，待cd完成时立马上阵该宠物
    private string _recordPetIndex;
    private FixVector3 _recordDropPos;

    private static Random _random = new Random(DateTime.Now.Second);

    public FightOperationProcessor_ExternalAuto(BattleLogic battleLogic, CampEnum camp) : base(battleLogic, camp)
    {
        _battleLogic.EventComponent.Regist(ETModel.EventId.FightBeginDragCard, OnBeginDragPet);
        _battleLogic.EventComponent.Regist(ETModel.EventId.FightEndDragCard, OnEndDragPet);
        _battleLogic.EventComponent.Regist(ETModel.EventId.FightCancelDragCard, OnEndDragPet);
        _battleLogic.EventComponent.Regist(ETModel.EventId.FightRecordManualDropPet, OnRecordManualDropPet);
    }

    public override void Dispose()
    {
        _battleLogic.EventComponent.UnRegist(ETModel.EventId.FightBeginDragCard, OnBeginDragPet);
        _battleLogic.EventComponent.UnRegist(ETModel.EventId.FightEndDragCard, OnEndDragPet);
        _battleLogic.EventComponent.UnRegist(ETModel.EventId.FightCancelDragCard, OnEndDragPet);
        _battleLogic.EventComponent.UnRegist(ETModel.EventId.FightRecordManualDropPet, OnRecordManualDropPet);
        base.Dispose();
    }

    private void OnBeginDragPet(object data)
    {
        if (_camp == _battleLogic.SelfCamp)
        {
            string index = data.ToString();
            if (!_lockList.Contains(index))
            {
                _lockList.Add(index);
            }
        }

    }
    private void OnEndDragPet(object data)
    {
        if (_camp == _battleLogic.SelfCamp)
        {
            string index = data.ToString();
            while (_lockList.Contains(index))
            {
                _lockList.Remove(index);
            }
        }
    }

    private void OnRecordManualDropPet(object index, object pos)
    {
        if (_camp == _battleLogic.SelfCamp)
        {
            _recordPetIndex = index.ToString();
            _recordDropPos = (FixVector3)pos;
        }
    }

    private bool UpdateManualTrigger()
    {
        if (string.IsNullOrEmpty(_recordPetIndex))
        {
            return false;
        }
        else
        {
            DoDropPet(_recordPetIndex, _recordDropPos);
            _recordPetIndex = null;
            _battleLogic.EventComponent.Dispatch(ETModel.EventId.ChangeAutoFight, false);
            return true;
        }
    }

    protected override bool CheckUpdateAutoTrigger()
    {
        return base.CheckUpdateAutoTrigger() && !UpdateManualTrigger();
    }

    protected override bool CheckPetValidate(string petIndex)
    {
        return base.CheckPetValidate(petIndex) && !_lockList.Contains(petIndex);
    }

    protected override Fix64 RandomPosZ()
    {
        return  (Fix64)_random.Next((int)_battleLogic.PathContext.StartPosZ, (int)_battleLogic.PathContext.EndPosZ);
    }
}
