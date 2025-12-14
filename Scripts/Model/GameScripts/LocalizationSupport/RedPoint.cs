using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RedPoint : MonoBehaviour
{
    public bool IsAwaken =>m_isAwaken;
    bool m_isAwaken = false;
    private void Awake()
    {
        m_isAwaken = true;
        if (!string.IsNullOrEmpty(NodeName) && clientPoint == null)
        {
            InitClientPoint();
        }
        if (ServerRedPointId != 0 && serverRedPoint == null)
        {
            InitServerPoint();
        }
        clientPoint?.AddInstance();
    }


    private void StateUdpate()
    {
        RedGo.gameObject.SetActive(ClientState || ServerState);
    }

    private void OnEnable()
    {
        clientPoint?.UpdateState();
        serverRedPoint?.AddLisener();
        StateUdpate();
    }
    private void OnDisable()
    {
        serverRedPoint?.RemoveLisener();
    }

    private void OnDestroy()
    {
        clientPoint?.Destroy();
    }
    public void Rest()
    {
        RestClientPoint();
        RestServerPoint();
    }


    #region Client
    [Tooltip("RedTreeNodeName 里面的字符串")]
    [SerializeField]
    private string NodeName;
    [SerializeField]
    private string InstanceId;
    [SerializeField]
    private GameObject RedGo;

    ClientRedPointComp clientPoint;
    bool ClientState
    {
        get
        {
            return clientPoint == null ? false : clientPoint.CurrentState;
        }
    }
    private void InitClientPoint()
    {
        clientPoint = new ClientRedPointComp(NodeName, InstanceId, this);
        clientPoint.StateUpdate += StateUdpate;
    }
    /// <summary>
    /// 客户端方法
    /// </summary>
    /// <param name="nodeName"></param>
    /// <param name="insObj"></param>
    public void SetPoint(string nodeName, string insObj = null)
    {       
        NodeName = nodeName;
        InstanceId = insObj;
        if (string.IsNullOrEmpty(nodeName) && clientPoint == null)
            return;
        if (!string.IsNullOrEmpty(nodeName) && clientPoint == null)
        {
            InitClientPoint();
        }
        clientPoint?.SetPoint(nodeName, insObj);
    }

    /// <summary>
    /// 重置红点，并隐藏红点
    /// </summary>
    public void RestClientPoint()
    {
        clientPoint?.Rest();
    }

    #endregion



    #region Server


    [SerializeField]
    private int ServerRedPointId;

    ServerRedPointComp serverRedPoint;
    bool ServerState
    {
        get
        {
            return serverRedPoint == null ? false : serverRedPoint.CurrentState;
        }
    }

    private void InitServerPoint()
    {
        serverRedPoint = new ServerRedPointComp(ServerRedPointId);
        serverRedPoint.StateUpdate += StateUdpate;
    }
    public void SetServerPoint(int redPoint)
    {
        if (redPoint == 0 && serverRedPoint == null)
            return;
        if (ServerRedPointId != 0 && serverRedPoint == null)
        {
            InitServerPoint();
        }
        serverRedPoint.SetPoint(redPoint);
    }
    /// <summary>
    /// 重置红点，并隐藏红点
    /// </summary>
    public void RestServerPoint()
    {
        serverRedPoint?.Rest();
    }

    #endregion

}
