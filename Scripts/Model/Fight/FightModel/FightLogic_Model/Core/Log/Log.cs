#if !FightLogic
using GPCommon;
#endif
using System;

namespace ETModel
{
    public static class Log
    {
        public static void Trace(string msg)
        {
#if FightLogic
            //Console.WriteLine(msg);
#else
            UnityEngine.Debug.Log(msg);
#endif
        }

        public static void Debug(string msg)
        {
#if FightLogic
            //Console.WriteLine(msg);
#else
            UnityEngine.Debug.Log(msg);
#endif
        }

        public static void Info(string msg)
        {
#if FightLogic
            //Console.WriteLine(msg);
#else
            UnityEngine.Debug.Log(msg);
#endif
        }

        public static void Warning(string msg)
        {
#if FightLogic
            //Console.WriteLine(msg);
#else
            UnityEngine.Debug.LogWarning(msg);
#endif
        }

        public static void Error(string msg)
        {
#if FightLogic
            //Console.Error.WriteLine(msg);
#else
            UnityEngine.Debug.LogError(msg);
#endif
        }

        public static void Error(Exception e)
        {
#if FightLogic
            //Console.Error.WriteLine(e.ToString());
#else
            UnityEngine.Debug.LogException(e);
#endif
        }

        public static void Fatal(string msg)
        {
#if FightLogic
            //Console.WriteLine(msg);
#else
            UnityEngine.Debug.LogAssertion(msg);
#endif
        }

        public static void Trace(string message, params object[] args)
        {
#if FightLogic
            //Console.WriteLine(message, args);
#else
            UnityEngine.Debug.LogFormat(message, args);
#endif
        }

        public static void Warning(string message, params object[] args)
        {
#if FightLogic
            //Console.WriteLine(message, args);
#else
            UnityEngine.Debug.LogWarningFormat(message, args);
#endif
        }

        public static void Info(string message, params object[] args)
        {
#if FightLogic
            //Console.WriteLine(message, args);
#else
            UnityEngine.Debug.LogFormat(message, args);
#endif
        }

        public static void Debug(string message, params object[] args)
        {
#if FightLogic
            //Console.WriteLine(message, args);
#else
            UnityEngine.Debug.LogFormat(message, args);
#endif
        }

        public static void Error(string message, params object[] args)
        {
#if FightLogic
            //Console.Error.Write(message, args);
#else
            UnityEngine.Debug.LogErrorFormat(message, args);
#endif
        }

        public static void Fatal(string message, params object[] args)
        {
#if FightLogic
            //Console.WriteLine(message, args);
#else
            UnityEngine.Debug.LogAssertionFormat(message, args);
#endif
        }

        public static void Msg(object msg, string hint = "")
        {
#if FightLogic
            //Console.WriteLine(msg.ToString());
#else
            if (DebugConsole.NeedToLog)
                Debug(Dumper.DumpAsString(msg, hint));
#endif

        }
    }
}