using ETModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


public class ServerRedPointComp
{
    public event System.Action StateUpdate;
    public static Func<int, bool> GetRedNodeValue { get; set; }

    private int RedPointId;
    private bool currentState = false;
    public bool CurrentState
    {
        get
        {
            return currentState;
        }
        set
        {
            currentState = value;
            StateUpdate?.Invoke();
        }
    }
    public ServerRedPointComp(int id)
    {
        RedPointId = id;
    }
    public void SetPoint(int id)
    {
        RedPointId = id;
        UpdateState();
    }

    /// <summary>
    /// 重置红点，并隐藏红点
    /// </summary>
    public void Rest()
    {
        RedPointId = 0;
        CurrentState = false;
    }

    private void OnServerRedPointUpdate(object obj)
    {
        if (obj is HashSet<int> list)
        {
            if (list.Contains(RedPointId))
                UpdateState();
        }
    }

    public void AddLisener()
    {
        UpdateState();
        EventManager.Regist(EventId.OnServerRedPointUpdate, OnServerRedPointUpdate);

    }
    public void RemoveLisener()
    {
        EventManager.UnRegist(EventId.OnServerRedPointUpdate, OnServerRedPointUpdate);
    }

    void UpdateState()
    {
        if (RedPointId <= 0)
        {
            CurrentState = false;
            return;
        }

        if (GetRedNodeValue != null)
        {
            CurrentState = GetRedNodeValue(RedPointId);
        }
    }
}
