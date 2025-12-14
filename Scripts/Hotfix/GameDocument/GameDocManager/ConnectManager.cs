using ETHotfix;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using System;
using System.Collections.Generic;
using UnityEngine;

public class ConnectManager : GameDocManagerBase, IUpdatableManager
{
    private Dictionary<int, SessionProxy> _connectingDic = new Dictionary<int, SessionProxy>();
    private List<SessionProxy> _connectingList = new List<SessionProxy>();
    private int _connectintCount;
    private List<int> _waitList = new List<int>();
    protected override void OnInit()
    {
        ConsoleSetup.OnTestReconnect = OnTestReconnect;
        ConsoleSetup.OnAbortSession = OnAbortSession;
        ConsoleSetup.OnResumeSession = OnResumeSession;
        EventManager.Regist(ETModel.EventId.PairProtoSending, OnWaitingBegin);
        EventManager.Regist(ETModel.EventId.PairProtoRecievedAll, OnWaitingOver);
    }

    public override void Reset()
    {
    }

    public void OnUpdate()
    {
        for (var i = 0; i < _connectintCount; i++)
        {
            _connectingList[i].OnUpdate();
        }
    }

    private void OnWaitingBegin(object data)
    {
        int type = (int)data;
        if (!_waitList.Contains(type))
            _waitList.Add(type);
        RefreshWaiting();
    }

    private void OnWaitingOver(object data)
    {
        int type = (int)data;
        _waitList.Remove(type);
        RefreshWaiting();
    }

    private void RefreshWaiting()
    {
        bool isWaiting = _waitList.Count > 0;
        if (isWaiting)
        {
            GameDocument.Instance.UIManager.ShowNetWaitingMask();
        }
        else
        {
            GameDocument.Instance.UIManager.HideNetWaitingMask();
        }
    }

    private void OnTestReconnect(int sessionType)
    {
        OnSessionAction(sessionType, (sessionProxy) => sessionProxy.TestReconnect());
    }

    public void OnAbortSession(int sessionType)
    {
        Debug.Log("OnAbortSession:" + sessionType);
        OnSessionAction(sessionType, (sessionProxy) => sessionProxy.Abort());
    }

    public void OnResumeSession(int sessionType)
    {
        Debug.Log("OnResumeSession:" + sessionType);
        OnSessionAction(sessionType, (sessionProxy) => sessionProxy.Resume());
    }

    public void OnReconnectSession(int sessionType)
    {
        OnSessionAction(sessionType, (sessionProxy) => sessionProxy.TryOutterReconnect());
    }

    private void OnSessionAction(int sessionType, Action<SessionProxy> action)
    {
        if (sessionType <= 0)
        {
            foreach (var sessionProxy in _connectingDic.Values)
            {
                action(sessionProxy);
            }
        }
        else
        {
            if (_connectingDic.TryGetValue(sessionType, out SessionProxy sessionProxy))
            {
                action(sessionProxy);
            }
        }
    }

    public void Connect(string ipAdress, int sessionType = SessionType.GameServer)
    {
        if (_connectingDic.ContainsKey(sessionType))
            return;
        SessionProxy proxy = new SessionProxy(ipAdress, sessionType, ConnectSucc, ConnectFail);
        _connectingDic.Add(sessionType, proxy);
        _connectingList.Add(proxy);
        _connectintCount++;
    }

    public void Disconnect(int sessionType = SessionType.GameServer)
    {
        if (_connectingDic.TryGetValue(sessionType, out SessionProxy proxy))
        {
            _connectingDic.Remove(sessionType);
            _connectingList.Remove(proxy);
            _connectintCount--;
            proxy.Dispose();
        }
    }

    private void ConnectSucc(int sessionType)
    {
        ETHotfix.Log.Debug("ConnectManager ConnectSucc: " + sessionType);
        EventManager.Dispatch(ETModel.EventId.SessionConnectSucc, sessionType);
    }

    private void ConnectFail(int sessionType)
    {
        ETHotfix.Log.Debug("ConnectManager ConnectFail: " + sessionType);
        Disconnect(sessionType);
        EventManager.Dispatch(ETModel.EventId.SessionConnectError, sessionType);
    }


}

public class SessionProxy
{
    private string _ipAddress;
    private int _sessionType;
    private Action<int> _onSuccAction;
    private Action<int> _onFailAction;

    private const int MaxInnerConnectTimes = 3;
    private const int InnerReconnectInterval = 5;
    private int _curInnerConnectTimes = 0;
    private bool _isWaitingInnerReconnect;
    private float _innerConnectTime = 0;


    public SessionProxy(string ipAddress, int sessionType, Action<int> onSuccAction, Action<int> onFailAction)
    {
        _ipAddress = ipAddress;
        _sessionType = sessionType;
        _onSuccAction = onSuccAction;
        _onFailAction = onFailAction;
        EventManager.Regist(ETModel.EventId.ConnectSucc, ConnectSucc);
        EventManager.Regist(ETModel.EventId.ConnectError, ConnectError);

        DoConnect();
    }

    public void Dispose()
    {
        Disconnect();

        EventManager.UnRegist(ETModel.EventId.ConnectSucc, ConnectSucc);
        EventManager.UnRegist(ETModel.EventId.ConnectError, ConnectError);

        _isWaitingInnerReconnect = false;
        _curInnerConnectTimes = 0;
    }

    public void OnUpdate()
    {
        if (_isWaitingInnerReconnect)
        {
            if (Time.realtimeSinceStartup - _innerConnectTime > InnerReconnectInterval)
            {
                _isWaitingInnerReconnect = false;
                TryInnerReconnect();
            }
        }
    }

    public void TestReconnect()
    {
        TryOutterReconnect();
    }

    public void Abort()
    {
        Disconnect();
    }

    public void Resume()
    {
        DoConnect();
    }

    public void TryOutterReconnect()
    {
        _curInnerConnectTimes = 0;
        _isWaitingInnerReconnect = false;
        Disconnect();
        DoConnect();
    }

    private void TryInnerReconnect()
    {
        DoConnect();
    }

    private void ConnectSucc(object data)
    {
        int sessionType = (int)data;
        if (sessionType == _sessionType)
        {
            Log($"连接成功：{_ipAddress}", "00ff00");
            _curInnerConnectTimes = 0;
            if (sessionType == SessionType.GameServer)
            {
                EventManager.Dispatch(ETModel.EventId.PairProtoRecievedAll, -_sessionType);
            }
            _onSuccAction?.Invoke(_sessionType);
        }
    }

    private void ConnectError(object data)
    {
        int sessionType = (int)data;
        if (sessionType == _sessionType)
        {
            Log($"连接异常：{_ipAddress}");
            if (_curInnerConnectTimes >= MaxInnerConnectTimes)
            {
                Log($"连接失败：{_ipAddress}", "ff0000");
                _onFailAction?.Invoke(sessionType);
                if (sessionType == SessionType.GameServer)
                {
                    EventManager.Dispatch(ETModel.EventId.PairProtoRecievedAll, -_sessionType);
                }
            }
            else
            {
                Disconnect();
                _isWaitingInnerReconnect = true;
                if (_sessionType == SessionType.GameServer)
                {
                    EventManager.Dispatch(ETModel.EventId.PairProtoSending, -_sessionType);
                }
            }
        }
    }


    private void DoConnect()
    {
        _curInnerConnectTimes++;
        _innerConnectTime = Time.realtimeSinceStartup;
        Log($"第{_curInnerConnectTimes}次连接：{_ipAddress}", "87CEFA");

        ETModel.Session modelSession = ETModel.Game.Scene.GetComponent<NetOuterComponent>().Create(_ipAddress);
        modelSession.sessionType = _sessionType;
        ETModel.Game.Scene.GetComponent<ETModel.SessionComponent>().AddSession(_sessionType, modelSession);

        // 创建一个ETHotfix层的Session, 并且保存到ETHotfix.SessionComponent中
        ETHotfix.Session hotfixSession = ETHotfix.ComponentFactory.Create<ETHotfix.Session, ETModel.Session>(modelSession, false);
        ETHotfix.Game.Scene.GetComponent<ETHotfix.SessionComponent>().AddSession(_sessionType, hotfixSession);
    }

    private void Disconnect()
    {
        ETModel.Game.Scene.GetComponent<ETModel.SessionComponent>().RemoveSession(_sessionType);
        ETHotfix.Game.Scene.GetComponent<ETHotfix.SessionComponent>().RemoveSession(_sessionType);
    }


    private void Log(string str, string color = "ff00ff")
    {
        ETHotfix.Log.Debug("<color=#{0}>{1}</color>", color, str);
    }
}
