using ETModel;
using ETModel.Proto;
using Excel;
using FightLogic_Hotfix.Scripts.Battle;
using FightLogic_Hotfix.Scripts.Battle.CMD;
using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.Data.LogicData;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public abstract class FightOperationProcessor
{
    protected BattleLogic _battleLogic;
    protected CampEnum _camp;
    protected bool _isEnable = true;

    public FightOperationProcessor(BattleLogic battleLogic, CampEnum camp)
    {
        _battleLogic = battleLogic;
        _camp = camp;
    }

    public virtual void Dispose()
    {
        _battleLogic = null;
    }

    protected virtual void DoDropPet(string petIndex, FixVector3 dropLogicPos)
    {
        LogicPetData petData = _battleLogic.GetRemainCard(_camp, petIndex);
        SendCMD(BattleFrameTypeEnum.BfteDragDropPet, petData.petIndex, dropLogicPos);
    }

    protected bool IsInCDing()
    {
        return _battleLogic.IsDropPetCDing(_camp);
    }

    protected PetBaseProperties GetPetConfigByIndex(string index)
    {
        LogicPetData petData = _battleLogic.GetRemainCard(_camp, index);
        if (petData == null)
            return null;
        PetBaseProperties petConfig = LogicConfigManager.Instance.PetBaseProperties_petid[petData.petCfgId];
        return petConfig;
    }

    protected PetSpineConfig GetSpineConfigByIndex(string index)
    {
        LogicPetData petData = _battleLogic.GetRemainCard(_camp, index);
        if (petData == null)
            return null;
        PetSpineConfig spineConfig = LogicConfigManager.Instance.PetSpineConfig_id[petData.petCfgId];
        return spineConfig;
    }

    protected void SendCMD(BattleFrameTypeEnum type, params object[] data)
    {
        var cmd = FightCMDFactory.Instance.Fetch(type, _camp, data);
        SendCMD(cmd);
    }

    private void SendCMD(IFightCMD fightCMD)
    {
        if (fightCMD.CanExcute(_battleLogic))
        {
            OnSendCMD(fightCMD);
        }
    }

    protected virtual void OnSendCMD(IFightCMD fightCMD)
    {
        if (_battleLogic.BattleType == C_BattleTypeEnum.PVE)
        {
            _battleLogic.EventComponent.Dispatch(EventId.FightClientCMDSend, fightCMD);
        }
        else
        {
            _battleLogic.EventComponent.Dispatch(EventId.PVPSyncCMDToServer, fightCMD);
        }
    }

    public bool Enable
    {
        set
        {
            _isEnable = value;
        }
        get
        {
            return _isEnable;
        }
    }
}
