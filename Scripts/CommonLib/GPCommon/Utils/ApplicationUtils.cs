using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GPCommon
{
    public static class ApplicationUtils
    {
        public static RuntimePlatform Platform
        {
            get
            {
#if UNITY_ANDROID
                return RuntimePlatform.Android;
#elif UNITY_IOS
                 return RuntimePlatform.IPhonePlayer;
#elif UNITY_STANDALONE_OSX
                 return RuntimePlatform.OSXPlayer;
#elif UNITY_STANDALONE_WIN
                 return RuntimePlatform.WindowsPlayer;
#endif
            }
        }

        public static string StreamingAssetsPath
        {
            get
            {
#if UNITY_EDITOR || UNITY_STANDALONE_WIN
                var t = Application.streamingAssetsPath;
#elif UNITY_ANDROID
                var t = $"{Application.dataPath}!assets";
#elif UNITY_IOS
                var t = $"{Application.dataPath}/Raw";
#endif
                return t;
            }
        }
    }
}