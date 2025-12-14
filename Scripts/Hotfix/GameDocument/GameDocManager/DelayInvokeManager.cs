using ETHotfix;
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

public enum DelayInvokeEnum
{
}

public class DelayInvokeManager : GameDocManagerBase
{
    private Dictionary<DelayInvokeEnum, Action> _handlerDic = new Dictionary<DelayInvokeEnum, Action>();
    private HashSet<DelayInvokeEnum> _stateHash = new HashSet<DelayInvokeEnum>();
    private HashSet<Action> _actionHash = new HashSet<Action>();
    protected override void OnInit()
    {
        var delayAttribute = typeof(DelayInvokeAttribute);
        foreach (var method in m_type.GetMethods(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public))
        {
            foreach (var att in method.GetCustomAttributes(delayAttribute, true))
            {
                if (att is DelayInvokeAttribute delayAttr)
                {
                    if (!_handlerDic.ContainsKey(delayAttr.InvokeEnum))
                    {
                        _handlerDic.Add(delayAttr.InvokeEnum,
                            () =>
                            {
                                try
                                {
                                    method.Invoke(this, null);
                                }
                                catch (Exception ex)
                                {
                                    Debug.LogError(ex);
                                }
                            });
                    }
                    else
                    {
                        Debug.LogErrorFormat("{0}的处理逻辑发现有重复的定义:{1}", delayAttr.InvokeEnum, method.Name);
                    }
                }
            }
        }
    }

    public override void Reset()
    {
        _stateHash.Clear();
        _actionHash.Clear();
    }

    public async void DelaySeconds(DelayInvokeEnum invokeEnum, float seconds)
    {
        if (_stateHash.Contains(invokeEnum))
            return;
        _stateHash.Add(invokeEnum);
        await Awaiters.Seconds(seconds);
        _stateHash.Remove(invokeEnum);
        if (_handlerDic.TryGetValue(invokeEnum, out Action action))
        {
            action.Invoke();
        }
        else
        {
            Debug.LogErrorFormat("{0}没有对应处理逻辑", invokeEnum);
        }
    }

    public async void DelaySeconds(Action action, float seconds)
    {
        if (AddAction(action))
        {
            await Awaiters.Seconds(seconds);
            RemoveAction(action);
        }
    }

    public async void DelayFrame(Action action, float frameCount = 1)
    {
        if (AddAction(action))
        {
            for (var i = 0; i < frameCount; i++)
            {
                await Awaiters.NextFrame;
            }
            RemoveAction(action);
        }
    }

    private bool AddAction(Action action)
    {
        if (_actionHash.Contains(action))
            return false;
        _actionHash.Add(action);
        return true;
    }

    private void RemoveAction(Action action)
    {
        if (_actionHash.Remove(action))
        {
            action.Invoke();
        }
    }
}


[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
public class DelayInvokeAttribute : Attribute
{
    public DelayInvokeEnum InvokeEnum { get; private set; }

    public DelayInvokeAttribute(DelayInvokeEnum invokeEnum)
    {
        InvokeEnum = invokeEnum;
    }
}