using ETModel;
using FightLogic_Hotfix.Scripts.Battle.BattleDriver;
using FightLogic_Hotfix.Scripts.Battle.CMD;
using System.Collections.Generic;

public class PureLogicBattleDriver : BaseBattleDriver
{
    private int _frameIndex;
    private List<IFightCMD> _cmdList = new List<IFightCMD>();
    private int _cmdCount;
    protected override void OnStart()
    {
        _frameIndex = -1;
        _battleLogic.EventComponent.Regist(EventId.FightClientCMDSend, OnRecieveCMD);
        while (!_battleLogic.IsFinish)
        {
            _frameIndex++;
            if (_frameIndex > MAX_FRAME)
            {
                Log.Error("战斗超出最大逻辑帧数：" + MAX_FRAME);
                break;
            }
            _cmdCount = _cmdList.Count;
            _updateAction?.Invoke(_cmdList);
            if (_cmdCount > 0)
            {
                _cmdList.RemoveRange(0, _cmdCount);
            }
        }
        Stop();
    }

    protected override void OnStop()
    {
        _battleLogic.EventComponent.UnRegist(EventId.FightClientCMDSend, OnRecieveCMD);
    }


    private void OnRecieveCMD(object data)
    {
        _cmdList.Add(data as IFightCMD);
    }
}
