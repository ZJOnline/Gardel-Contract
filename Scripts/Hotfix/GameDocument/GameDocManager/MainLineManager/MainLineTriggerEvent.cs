using ETModel;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

namespace ETHotfix
{
    public static class MainlineEventDispatcher
    {
        static Dictionary<int, List<Action<string>>> _registEventCallbackActionDict = new Dictionary<int, List<Action<string>>>();

       public static void EventListenerControl()
        {
            RegistOrUnegistEvent(true, HotfixEventId.SpecifyMainlineStageClear);
            RegistOrUnegistEvent(true, HotfixEventId.SpecifyMainlineStageEffect);
        }

        static Dictionary<int, Action<object>> listenActionDict = new Dictionary<int, Action<object>>();
        static void RegistOrUnegistEvent(bool isRegist, int EventId)
        {
            if (isRegist)
            {
                listenActionDict[EventId] = (obj) => Invoke(EventId, obj);
                EventManager.Regist(EventId, (obj) => Invoke(EventId,obj));
            }
            else
            {
                EventManager.UnRegist(EventId, listenActionDict[EventId]);
            }
        }

        static void Invoke(int eventType,object obj)
        {
            if (_registEventCallbackActionDict.TryGetValue(eventType, out List<Action<string>> callbacks))
            {
                foreach (var callback in callbacks.ToList())
                {
                    callback.Invoke(obj as string);
                }
            }
        }
        public static Action<string> Regist(int eventType, Action<string> action)
        {
            if (!_registEventCallbackActionDict.ContainsKey(eventType))
            {
                _registEventCallbackActionDict.Add(eventType, new List<Action<string>>());
            }

            _registEventCallbackActionDict[eventType].Add(action);

            return action;
        }

        public static void Unregist(int eventType, Action<string> newbeeAction)
        {
            if (_registEventCallbackActionDict.TryGetValue(eventType, out List<Action<string>> callbacks))
            {
                callbacks.Remove(newbeeAction);
            }
        }


    }
}
