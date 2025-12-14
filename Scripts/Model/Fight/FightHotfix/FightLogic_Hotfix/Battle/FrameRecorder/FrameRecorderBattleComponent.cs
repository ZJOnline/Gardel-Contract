using ETModel.Proto;
using FightLogic_Hotfix.Scripts.Battle.CMD;
using Google.Protobuf.Collections;
using System.Collections.Generic;

public class FrameRecorderBattleComponent : BattleComponentBase
{
    private RepeatedField<SC_FrameData> _frameList;
    private Dictionary<int, SC_FrameData> _frameDic;

    protected override void OnInit()
    {
        _frameList = new RepeatedField<SC_FrameData>();
        _frameDic = new Dictionary<int, SC_FrameData>();
    }

    protected override void OnDispose()
    {
        _frameList.Clear();
        _frameList = null;
        _frameDic.Clear();
        _frameDic = null;
    }

    public void Record(int frameIndex, List<IFightCMD> cmdList)
    {
        if (cmdList == null)
            return;
        for (var i = 0; i < cmdList.Count; i++)
        {
            Record(frameIndex, cmdList[i]);
        }
    }

    public void Record(int frameIndex, IFightCMD cmd)
    {
        if(cmd != null)
        {
            if(!_frameDic.TryGetValue(frameIndex, out SC_FrameData keyFrame))
            {
                keyFrame = new SC_FrameData();
                keyFrame.FrameIndex = frameIndex;
                _frameList.Add(keyFrame);
                _frameDic.Add(frameIndex, keyFrame);
            }
            if(keyFrame.Operation == null)
            {
                keyFrame.Operation = new RepeatedField<BattleOperation>();
            }
            keyFrame.Operation.Add(cmd.ToOperation());
        }
    }

    public RepeatedField<SC_FrameData> GetKeyFrames()
    {
        return _frameList;
    }
}
