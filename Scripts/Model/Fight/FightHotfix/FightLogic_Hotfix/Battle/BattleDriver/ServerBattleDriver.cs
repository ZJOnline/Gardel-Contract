#if !FightLogic
using ETModel;
using ETModel.Proto;
using FightLogic_Hotfix.Scripts.Battle.BattleDriver;
using FightLogic_Hotfix.Scripts.Battle.CMD;
using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.Data;
using Google.Protobuf.Collections;
using System.Collections.Generic;

public class ServerBattleDriver : BaseBattleDriver, ITimer
{
    private float _tick;
    private const float TIME_STEP = 1f / GameDefine.FramePerSecond;
    private Dictionary<int, SC_FrameData> _frameDic = new Dictionary<int, SC_FrameData>();//服务器发来，尚未执行的操作帧
    private List<IFightCMD> _cachCmdList = new List<IFightCMD>();
    private int _frameIndex;

    protected DriverTimeSpace _timeSpace;
    public override DriverTimeSpace TimeSpace => _timeSpace;

    protected override void OnInit()
    {
        _frameIndex = 0;
        _timeSpace = new DriverTimeSpace();
        EventManager.Regist(EventId.FightServerCMDSend, OnRecieveCMD);
    }

    protected override void OnDispose()
    {
        EventManager.UnRegist(EventId.FightServerCMDSend, OnRecieveCMD);
        _timeSpace.Dispose();
        _timeSpace = null;
    }

    protected override void OnStart()
    {
        TimerManager.Instance.AddUpdateAction(this, OnUpdate);
    }

    protected override void OnStop()
    {
        _frameDic.Clear();
        _cachCmdList.Clear();
        TimerManager.Instance.RemoveUpdateAction(this, OnUpdate);
    }

    private void OnUpdate()
    {
        TimeSpace.TimeScale = GetSpeedScale();
        _tick += (TimerManager.Instance.deltaTime * TimeSpace.TimeScale);
        while (_tick >= TIME_STEP)
        {
            RunOneFrame();
            _tick -= TIME_STEP;
        }
    }

    private void RunOneFrame()
    {
        if (_frameDic.TryGetValue(_frameIndex, out SC_FrameData frameData))
        {
            if (frameData != null)
            {
                for (int i = 0, count = frameData.Operation.Count; i < count; i++)
                {
                    _cachCmdList.Add(FightCMDFactory.Instance.Fetch(frameData.Operation[i]));
                }
            }
            _updateAction(_cachCmdList);
            for (int i = 0, count = _cachCmdList.Count; i < count; i++)
            {
                FightCMDFactory.Instance.Recycle(_cachCmdList[i]);
            }
            _cachCmdList.Clear();
            _frameDic.Remove(_frameIndex);
            _frameIndex++;
        }
    }

    private void OnRecieveCMD(object data)
    {
        SC_FrameData frameData = data as SC_FrameData;
        _frameDic[frameData.FrameIndex] = frameData;
    }

    public override void RevertCMDDuringBattle(int lastFrameIndex, RepeatedField<SC_FrameData> dataList)
    {
        Dictionary<int, SC_FrameData> dataDic = new Dictionary<int, SC_FrameData>();
        SC_FrameData data;
        for (var i = 0; i < dataList.Count; i++)
        {
            data = dataList[i];
            dataDic[data.FrameIndex] = data;
        }
        for (var i = _frameIndex; i <= lastFrameIndex; i++)
        {
            if (!_frameDic.ContainsKey(i))
            {
                if (dataDic.TryGetValue(i, out SC_FrameData frameData))
                {
                    _frameDic.Add(i, frameData);
                }
                else
                {
                    _frameDic.Add(i, null);
                }
            }
        }
    }

    public override void RevertCMD(int lastFrameIndex, RepeatedField<SC_FrameData> dataList)
    {
        if (_frameIndex > lastFrameIndex)
            return;
        Dictionary<int, SC_FrameData> dataDic = new Dictionary<int, SC_FrameData>();
        foreach (var data in dataList)
        {
            dataDic[data.FrameIndex] = data;
        }

        for (var j = _frameIndex; j <= lastFrameIndex; j++)
        {
            if (dataDic.TryGetValue(j, out SC_FrameData frameData))
            {
                for (int i = 0, count = frameData.Operation.Count; i < count; i++)
                {
                    _cachCmdList.Add(FightCMDFactory.Instance.Fetch(frameData.Operation[i]));
                }
                _updateAction?.Invoke(_cachCmdList);
                for (int i = 0, count = _cachCmdList.Count; i < count; i++)
                {
                    FightCMDFactory.Instance.Recycle(_cachCmdList[i]);
                }
                _cachCmdList.Clear();
            }
            else
            {
                _updateAction?.Invoke(null);
            }
        }
        _frameIndex = lastFrameIndex + 1;
    }

    private float GetSpeedScale()
    {
        return Game.BattleConfig.PVPFrameCurve.Evaluate(_frameDic.Count) * LogicConfigManager.Instance.GameConfig.fightbasespeed;
    }
}
#endif