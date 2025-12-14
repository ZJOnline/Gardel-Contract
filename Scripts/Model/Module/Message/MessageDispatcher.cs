using System;
using System.Collections.Generic;

public static class MessageDispatcher
{
    private static Dictionary<ushort, List<Action<object>>> _handlerDic = new Dictionary<ushort, List<Action<object>>>();

    public static void AddListener(ushort messageId, Action<object> handler)
    {
        if (!_handlerDic.TryGetValue(messageId, out List<Action<object>> list))
        {
            list = new List<Action<object>>();
            _handlerDic.Add(messageId, list);
        }
        if (!list.Contains(handler))
        {
            list.Add(handler);
        }
    }

    public static void RemoveListener(ushort messageId, Action<object> handler)
    {
        if (_handlerDic.TryGetValue(messageId, out List<Action<object>> list))
        {
            if (list.Contains(handler))
            {
                list.Remove(handler);
            }
        }
    }

    public static void Dispatch(ushort messageId, object message)
    {
        if (_handlerDic.TryGetValue(messageId, out List<Action<object>> list))
        {
            Action<object> handler;
            int count = list.Count;
            for (var i = 0; i < count; i++)
            {
                handler = list[i];
                handler(message);
            }
        }
    }
}
