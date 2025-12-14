using System;
using System.Collections.Generic;

namespace ETModel
{
    public class EventManager
    {
        static Dictionary<int, List<Delegate>> _eventMap = new Dictionary<int, List<Delegate>>();

        #region 注册事件监听
        public static void Regist(int eventIdx, Action callback)
        {
            RegistLocal(eventIdx, callback);
        }
        public static void Regist(int eventIdx, Action<object> callback)
        {
            RegistLocal(eventIdx, callback);
        }

        public static void Regist(int eventIdx, Action<object, object> callback)
        {
            RegistLocal(eventIdx, callback);
        }

        public static void Regist(int eventIdx, Action<object, object, object> callback)
        {
            RegistLocal(eventIdx, callback);
        }
        public static void Regist(int eventIdx, Action<object[]> callback)
        {
            RegistLocal(eventIdx, callback);
        }

        private static void RegistLocal(int eventIdx, Delegate callback)
        {
            int idx = eventIdx;

            List<Delegate> callbackList = null;
            if (_eventMap.ContainsKey(idx))
            {
                callbackList = _eventMap[idx];
            }
            else
            {
                callbackList = new List<Delegate>();
                _eventMap.Add(idx, callbackList);
            }

            if (callbackList.Contains(callback))
            {
                Log.Warning($"已存在该回调!eventIdx: {eventIdx},callback: {callback}");
                return;
            }

            callbackList.Add(callback);
        }
        #endregion


        #region 取消事件监听
        public static void UnRegist(int eventIdx, Action callback)
        {
            UnRegistLocal(eventIdx, callback);
        }
        public static void UnRegist(int eventIdx, Action<object> callback)
        {
            UnRegistLocal(eventIdx, callback);
        }
        public static void UnRegist(int eventIdx, Action<object, object> callback)
        {
            UnRegistLocal(eventIdx, callback);
        }
        public static void UnRegist(int eventIdx, Action<object, object, object> callback)
        {
            UnRegistLocal(eventIdx, callback);
        }

        public static void UnRegist(int eventIdx, Action<object[]> callback)
        {
            UnRegistLocal(eventIdx, callback);
        }

        private static bool UnRegistLocal(int eventIdx, Delegate callback)
        {
            int idx = eventIdx;
            if (!_eventMap.ContainsKey(idx))
                return false;

            var callbackList = _eventMap[idx];
            bool removeSucceed = callbackList.Remove(callback);

            return removeSucceed;
        }
        #endregion

        #region 派发事件

        public static void Dispatch(int eventIdx, params object[] param)
        {
            int idx = eventIdx;
            if (_eventMap.ContainsKey(idx))
            {
                var callbackList = _eventMap[idx];
                for (int i = 0; i < callbackList.Count; ++i)
                {
                    try
                    {
                        switch (callbackList[i])
                        {
                            case Action action:
                                action.Invoke();
                                break;
                            case Action<object> action:
                                if (param.Length > 0)
                                    action.Invoke(param[0]);
                                break;
                            case Action<object, object> action:
                                if (param.Length > 1)
                                    action.Invoke(param[0], param[1]);
                                break;
                            case Action<object, object, object> action:
                                if (param.Length > 2)
                                    action.Invoke(param[0], param[1], param[2]);
                                break;
                            case Action<object[]> action:
                                action.Invoke(param);
                                break;
                        }
                        //if(callbackList[i] is Action<object[]> action)
                        //{
                        //    action.Invoke(param);
                        //}
                        //if (callbackList[i] is Action action1)
                        //{
                        //    action1.Invoke();
                        //}
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex);
                    }
                }
            }
        }
        #endregion
    }
}

