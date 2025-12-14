using UnityEngine;

namespace GPCommon
{
    public static class AndroidNativeUtils
    {
        public static AndroidJavaObject GetCurrentActivity()
        {
            var jc = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            var jo = jc.GetStatic<AndroidJavaObject>("currentActivity");
            return jo;
        }

        public static void StaticCall(string javaClassPath, string funcName, params object[] args)
        {
            using (var cls = new AndroidJavaClass(javaClassPath))
            {
                cls.CallStatic(funcName, args);
            }
        }
    }
}