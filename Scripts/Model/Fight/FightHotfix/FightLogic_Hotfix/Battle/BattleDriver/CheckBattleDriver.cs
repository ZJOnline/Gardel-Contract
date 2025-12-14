using ETModel;
using ETModel.Proto;
using FightLogic_Hotfix.Scripts.Battle.BattleDriver;
using FightLogic_Hotfix.Scripts.Battle.CMD;
using System.Collections.Generic;

public class CheckBattleDriver : BaseBattleDriver
{
    private int _frameIndex;
    private List<IFightCMD> _cachCmdList = new List<IFightCMD>();
    protected override void OnStart()
    {
        _frameIndex = -1;
        while (!_battleLogic.IsFinish)
        {
            _frameIndex++;
            if (_frameIndex > MAX_FRAME)
            {
                Log.Error("战斗超出最大逻辑帧数：" + MAX_FRAME);
                break;
            }
            if (_battleLogic.FightStartData.frameDic.TryGetValue(_frameIndex, out SC_FrameData keyFrame))
            {
                for (int i = 0, count = keyFrame.Operation.Count; i < count; i++)
                {
                    _cachCmdList.Add(FightCMDFactory.Instance.Fetch(keyFrame.Operation[i]));
                }
                _updateAction(_cachCmdList);
                for (int i = 0, count = _cachCmdList.Count; i < count; i++)
                {
                    FightCMDFactory.Instance.Recycle(_cachCmdList[i]);
                }
                _cachCmdList.Clear();
            }
            else
            {
                _updateAction(null);
            }

        }
        Stop();
    }

    protected override void OnStop()
    {
    }
}
