
namespace IMModel
{
    public class IMLog
    {
        public static bool isOpenLog = false;
        public static void Log(object message)
        {
            if (isOpenLog)
            {
                // 用Loom的方法在Unity主线程中调用Log
                IMLoom.QueueOnMainThread((param) =>
                {
                    UnityEngine.Debug.Log(param);
                }, message);
            }
        }
        public static void LogError(object message)
        {
            if (isOpenLog)
            {
                // 用Loom的方法在Unity主线程中调用Log
                IMLoom.QueueOnMainThread((param) =>
                {
                    UnityEngine.Debug.LogError(param);
                }, message);
            }
        }

    }
}
