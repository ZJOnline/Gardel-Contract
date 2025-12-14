#if !FightLogic
using ETModel;
using ETModel.Proto;
using FightLogic_Hotfix.Scripts.Battle.BattleDriver;
using FightLogic_Hotfix.Scripts.Battle.CMD;
using FightLogic_Hotfix.Scripts.Data;
using Google.Protobuf.Collections;
using System;
using System.Collections.Generic;

public class ClientBattleDriver : BaseBattleDriver, ITimer
{
    private float _tick;
    private const float TIME_STEP = 1f / GameDefine.FramePerSecond;//逻辑帧一帧时间
    private const int HEART_BEAT_INTERVAL = GameDefine.FramePerSecond * 5; //每5秒与服务端同步一次空指令
    private List<IFightCMD> _cmdList = new List<IFightCMD>();//未执行的操作帧
    private List<CS_FrameData> _recordCmdList = new List<CS_FrameData>();//记录所有操作帧
    private List<IFightCMD> _cachCmdList = new List<IFightCMD>();
    private int _cmdCount;
    private int _frameIndex;
    private int _heartBeatFrame;

    private bool _isSkip;

    protected DriverTimeSpace _timeSpace;

    public override DriverTimeSpace TimeSpace => _timeSpace;
    protected override void OnInit()
    {
        _isSkip = false;
        _frameIndex = 0;
        _heartBeatFrame = 0;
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
        EventManager.Regist(EventId.FightClientCMDSend, OnRecieveCMD);
        TimerManager.Instance.AddUpdateAction(this, OnUpdate);
    }

    protected override void OnStop()
    {
        EventManager.UnRegist(EventId.FightClientCMDSend, OnRecieveCMD);
        TimerManager.Instance.RemoveUpdateAction(this, OnUpdate);
        for (var i = 0; i < _recordCmdList.Count; i++)
        {
            MessagePool.Instance.Recycle(_recordCmdList[i]);
        }
        _recordCmdList.Clear();
    }

    public void SkipBattle()
    {
        if (!_isSkip)
        {
            _isSkip = true;
            while (!_battleLogic.IsFinish)
            {
                RunOneFrame();
            }
            Stop();
        }
    }


    private void OnUpdate()
    {
        if (_isPauseLogic)
            return;
        if (!_isSkip)
        {
            float deltaTime = TimerManager.Instance.deltaTime;
            if (_battleLogic.IsReady)
            {
                deltaTime *= TimeSpace.TimeScale;
            }
            UpdateHeartBeat(deltaTime);
            UpdateRunFrame(deltaTime);
        }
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

    private void UpdateHeartBeat(float deltaTime)
    {
        if (_frameIndex % HEART_BEAT_INTERVAL == 0 && _frameIndex > _heartBeatFrame && IsNeedSyncHeartBeat())
        {
            SyncHeartBeat();
        }
    }

    private bool IsNeedSyncHeartBeat()
    {
        return !_battleLogic.IsClientBattle;
    }

    private void RunOneFrame()
    {
        _cmdCount = _cmdList.Count;
        if (_cmdCount > 0)
        {
            IFightCMD cmd = _cmdList[0];
            var temp = _cmdList.GetRange(0, 1);
            _cmdList.Clear();
            SyncFrame(_frameIndex, cmd);
            _updateAction?.Invoke(temp);
        }
        else
        {
            _updateAction?.Invoke(null);
        }
        _frameIndex++;
    }

    private void OnRecieveCMD(object data)
    {
        if (_cmdList.Count == 0)
        {
            _cmdList.Add(data as IFightCMD);
        }
    }

    //同步操作帧
    private void SyncFrame(int index, IFightCMD cmd)
    {
        CS_FrameData data = (CS_FrameData)MessagePool.Instance.Fetch(typeof(CS_FrameData));
        data.FrameIndex = index;
        data.Operation = cmd.ToOperation();
        _recordCmdList.Add(data);
        EventManager.Dispatch(EventId.PVESyncCMDToServer, data);
    }

    private void SyncHeartBeat()
    {
        _heartBeatFrame = _frameIndex;
        CS_FrameData data = (CS_FrameData)MessagePool.Instance.Fetch(typeof(CS_FrameData));
        data.FrameIndex = _heartBeatFrame;
        data.Operation = null;
        EventManager.Dispatch(EventId.PVESyncCMDToServer, data);
    }

    public override void RevertCMDDuringBattle(int lastFrameIndex, RepeatedField<SC_FrameData> dataList)
    {
        RepeatedField<CS_FrameData> list = new RepeatedField<CS_FrameData>();
        foreach (var data in _recordCmdList)
        {
            if (data.FrameIndex > lastFrameIndex)
            {
                list.Add(data);
            }
        }
        EventManager.Dispatch(EventId.PVEBatchSyncCMDToServer, list);
    }

    public override void RevertCMD(int lastFrameIndex, RepeatedField<SC_FrameData> dataList)
    {
        try
        {
            Dictionary<int, SC_FrameData> dataDic = new Dictionary<int, SC_FrameData>();
            foreach (var data in dataList)
            {
                dataDic[data.FrameIndex] = data;
            }

            for (var j = 0; j <= lastFrameIndex; j++)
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
                if (_battleLogic.IsFinish)
                {
                    break;
                }
            }
            _frameIndex = lastFrameIndex + 1;

        }
        catch (Exception e)
        {
            Log.Error(e);
        }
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