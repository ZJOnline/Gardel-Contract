using System;
using UnityEngine;
using Debug = UnityEngine.Debug;
using Object = UnityEngine.Object;

namespace GPCommon
{
    internal class CustomLogHandler : ILogHandler
    {
        private static ILogHandler _unityNativeLogHandler;
        private static bool _isLogOpen;
        private static string PlayerPrefs_IsLogOpen = "CustomLogHandler_IsLogOpen";

        public static void Init()
        {
            _unityNativeLogHandler = Debug.unityLogger.logHandler;
            Debug.unityLogger.logHandler = new CustomLogHandler();
            InitLogOpen();
        }

        private static void InitLogOpen()
        {
            int isOpen = PlayerPrefs.GetInt(PlayerPrefs_IsLogOpen, 1);
            OpenLog(isOpen == 1);
        }

        public static void OpenLog(bool isOpen)
        {
            Debug.unityLogger.logEnabled = isOpen;
            if (_isLogOpen != isOpen)
            {
                _isLogOpen = isOpen;
                PlayerPrefs.SetInt(PlayerPrefs_IsLogOpen, _isLogOpen ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static bool IsLogOpen => _isLogOpen;

        public void LogFormat(LogType logType, Object context, string format, params object[] args)
        {
            //#if !UNITY_EDITOR
            //            if(logType == LogType.Exception || logType == LogType.Error)
            //                BuglyAgent.ReportException(new Exception(logType.ToString()), msg);
            //#endif

            try
            {
                if (DebugConsole.NeedToLog)
                {
                    lock (this)
                    {
                        _unityNativeLogHandler.LogFormat(logType, context, DateTime.Now.ToString($"[MM-dd HH:mm:ss:{DateTime.Now.Millisecond}] ") + format, args);
                    }
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning(e);
            }
        }

        public void LogException(Exception exception, Object context)
        {
            //#if !UNITY_EDITOR
            //            BuglyAgent.ReportException(exception, "LogException");
            //#endif
            try
            {
                if (DebugConsole.NeedToLog)
                {
                    lock (this)
                    {
                        _unityNativeLogHandler.LogException(exception, context);
                    }
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning(e);
            }
        }
    }
}