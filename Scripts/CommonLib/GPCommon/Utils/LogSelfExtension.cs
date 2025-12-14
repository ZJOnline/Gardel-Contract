using UnityEngine;

namespace GPCommon
{
    public static class LogSelfExtension
    {
        public static void LogSelf(this object obj)
        {
            Debug.Log(obj);
        }
    }
}