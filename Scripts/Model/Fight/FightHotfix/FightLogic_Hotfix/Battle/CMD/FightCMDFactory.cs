using ETModel.Proto;
using FightLogic_Hotfix.Scripts.Battle.CMD;
using FightLogic_Hotfix.Scripts.Core.Singleton;
using FightLogic_Hotfix.Scripts.Data;
using System.Collections.Generic;

public class FightCMDFactory : Singleton<FightCMDFactory>
{
    Dictionary<BattleFrameTypeEnum, Stack<IFightCMD>> _pool = new Dictionary<BattleFrameTypeEnum, Stack<IFightCMD>>();
    public IFightCMD Fetch(BattleFrameTypeEnum type, CampEnum camp, params object[] data)
    {
        IFightCMD fightCmd = DoFetch(type);
        fightCmd.SetParam(camp, data);
        return fightCmd;
    }

    public IFightCMD Fetch(BattleOperation battleOperation)
    {
        IFightCMD fightCmd = DoFetch(battleOperation.FramType);
        fightCmd.SetParam(battleOperation);
        return fightCmd;
    }

    public void Recycle(IFightCMD fightCmd)
    {
        fightCmd.Dispose();
        lock(_pool)
        {
            if (!_pool.TryGetValue(fightCmd.FrameType, out Stack<IFightCMD> stack))
            {
                stack = new Stack<IFightCMD>();
                _pool.Add(fightCmd.FrameType, stack);
            }
            stack.Push(fightCmd);
        }
    }

    private IFightCMD DoFetch(BattleFrameTypeEnum type)
    {
        IFightCMD fightCmd;
        lock(_pool)
        {
            if (_pool.TryGetValue(type, out Stack<IFightCMD> stack) && stack.Count > 0)
            {
                fightCmd = stack.Pop();
            }
            else
            {
                fightCmd = InstanceCMD(type);
            }
        }
        fightCmd.SetFrameType(type);
        return fightCmd;
    }

    private IFightCMD InstanceCMD(BattleFrameTypeEnum type)
    {
        switch (type)
        {
            case BattleFrameTypeEnum.BfteDragDropPet:
                return new FightCMD_DragDropPet();
            case BattleFrameTypeEnum.BfteUsePlayerSkill:
                return new FightCMD_UsePlayerSkill();
            case BattleFrameTypeEnum.BfteUseAssistance:
                return new FightCMD_UseAssistance();
            case BattleFrameTypeEnum.BfteUsePetUltimateSkill:
                return new FightCMD_UsePetUltimateSkill();
            case BattleFrameTypeEnum.BfteFinish:
                return new FightCMD_Finish();
            case BattleFrameTypeEnum.BfteOfflineStateChange:
                return new FightCMD_OfflineStateChange();
        }
        return null;
    }

    public IFightCMD OperationToCMD(BattleOperation battleOperation)
    {
        IFightCMD fightCmd = InstanceCMD(battleOperation.FramType);
        fightCmd.SetParam(battleOperation);
        return fightCmd;
    }
}
