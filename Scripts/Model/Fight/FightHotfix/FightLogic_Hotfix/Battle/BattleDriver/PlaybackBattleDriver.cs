#if !FightLogic
using ETModel.Proto;
using FightLogic_Hotfix.Scripts.Battle.BattleDriver;
using FightLogic_Hotfix.Scripts.Battle.CMD;
using FightLogic_Hotfix.Scripts.Data;
using System.Collections.Generic;

public class PlaybackBattleDriver : BaseBattleDriver, ITimer
{
    private float _tick;
    private const float TIME_STEP = 1f / GameDefine.FramePerSecond;//逻辑帧一帧时间
    private List<IFightCMD> _cachCmdList = new List<IFightCMD>();
    private int _frameIndex;

    protected DriverTimeSpace _timeSpace;

    public override DriverTimeSpace TimeSpace => _timeSpace;
    protected override void OnInit()
    {
        _frameIndex = 0;
        _timeSpace = new DriverTimeSpace();
    }

    protected override void OnDispose()
    {
        _timeSpace.Dispose();
        _timeSpace = null;
    }

    protected override void OnStart()
    {
        _tick = 0;
        TimerManager.Instance.AddUpdateAction(this, OnUpdate);
    }

    protected override void OnStop()
    {
        TimerManager.Instance.RemoveUpdateAction(this, OnUpdate);
    }

    private void OnUpdate()
    {
        if (_isPauseLogic)
            return;
        float deltaTime = TimerManager.Instance.deltaTime;
        if (_battleLogic.IsReady)
        {
            deltaTime *= TimeSpace.TimeScale;
        }
        UpdateRunFrame(deltaTime);
    }

    private void UpdateRunFrame(float deltaTime)
    {
        _tick += deltaTime;
        while (_tick >= TIME_STEP)
        {
            RunOneFrame();
            _tick -= TIME_STEP;
        }
    }

    private void RunOneFrame()
    {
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
        _frameIndex++;
    }

    public override void Pause()
    {
        _timeSpace.Pause();
    }

    public override void Resume()
    {
        _timeSpace.Resume();
    }
}
#endif