using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClientRedPointComp
{
    public static Func<string, string, bool> GetNodeState;

    public static Dictionary<string, List<ClientRedPointComp>> Instances = new Dictionary<string, List<ClientRedPointComp>>();
    public static void ClearData()
    {
        Instances.Clear();
    }
    public static void RaiseRedNodeStateChange(List<string> redNodeNames, string instanceId)
    {
        for (int i = 0; i < redNodeNames.Count; i++)
        {
            var name = redNodeNames[i];
            bool isLeafNode = i == 0;
            if (Instances.TryGetValue(name, out List<ClientRedPointComp> value))
            {
                foreach (var ins in value)
                {
                    if (ins.IsActive)
                    {
                        if (isLeafNode)
                        {
                            if (
                                ins.InstanceId == instanceId ||
                                (string.IsNullOrEmpty(ins.InstanceId) && string.IsNullOrEmpty(instanceId))
                                )
                                ins.UpdateState();
                        }
                        else if (!isLeafNode)
                            ins.UpdateState();
                    }
                }
            }
        }
    }
    public event System.Action StateUpdate;
    private RedPoint redPoint;
    private string NodeName;

    private string NodeNameRuntime
    {
        get { return NodeName; }
        set
        {
            if (NodeName == value) return;

            if (!string.IsNullOrWhiteSpace(NodeName))
            {
                if (Instances.ContainsKey(NodeName))
                {
                    Instances[NodeName].Remove(this);
                }
            }

            NodeName = value;

            AddInstance();
        }
    }


    public bool IsActive
    {
        get
        {
            if (!redPoint.IsAwaken)
            {
                Debug.LogError($"redPoint {NodeNameRuntime} 还未唤醒。。");
                return false;
            }
            if (redPoint.gameObject == null)
            {
                Debug.LogError($"发现残留。。{NodeNameRuntime}");
                return false;
            }
            return redPoint.gameObject.activeInHierarchy;
        }
    }

    private bool currentState = false;
    public bool CurrentState
    {
        get => currentState;
        set
        {
            currentState = value;
            StateUpdate?.Invoke();
        }
    }

    public string InstanceId;
    public void SetPoint(string nodeName, string insObj = null)
    {
        NodeNameRuntime = nodeName;
        InstanceId = insObj == null ? null : insObj.ToString();
        UpdateState();
    }


    public void AddInstance()
    {
        if (!redPoint.IsAwaken)
            return;
        if (string.IsNullOrWhiteSpace(NodeNameRuntime)) return;

        if (!Instances.ContainsKey(NodeNameRuntime))
            Instances.Add(NodeNameRuntime, new List<ClientRedPointComp>());

        if (Instances[NodeNameRuntime].Contains(this)) return;
        Instances[NodeNameRuntime].Add(this);
    }


    public void UpdateState()
    {
        if (string.IsNullOrWhiteSpace(NodeNameRuntime))
        {
            CurrentState = false;
            return;
        }

        if (GetNodeState != null)
        {
            CurrentState = GetNodeState(NodeNameRuntime, InstanceId);
        }
    }
    public ClientRedPointComp(string NodeName, string InstanceId, RedPoint redPoint)
    {
        this.redPoint = redPoint;
        this.NodeName = NodeName;
        this.InstanceId = InstanceId;
        AddInstance();
    }
    public void Destroy()
    {
        if (NodeNameRuntime == null) return;

        if (Instances.ContainsKey(NodeNameRuntime))
            Instances[NodeNameRuntime].Remove(this);
    }
    public void Rest()
    {
        NodeNameRuntime = null;
        InstanceId = null;
        CurrentState = false;
    }
}
