using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameClass
{
    public enum ChannelType
    {
        Ali,
        Xiaomi,
        Firebase,
        Hyz,
        M4399,
        Bilibili,
        Ys,
        Downjoy,
        Huawei,
        Heisha,
        Oppo,
        Vivo,
    }
    public static class Defines
    {
#if FightLogic
        public static bool FightLogic = true;
#else
        public static bool FightLogic = false;
#endif

#if Ali
        public static ChannelType channelType = ChannelType.Ali;
#elif Mi
        public static ChannelType channelType = ChannelType.Mi;
#elif Firebase
        public static ChannelType channelType = ChannelType.Firebase;
#elif M4399
        public static ChannelType channelType = ChannelType.M4399;
#elif Bilibili
        public static ChannelType channelType = ChannelType.Bilibili;
#elif YsSDK
        public static ChannelType channelType = ChannelType.Ys;
#elif Downjoy
        public static ChannelType channelType = ChannelType.Downjoy;
#elif Huawei
        public static ChannelType channelType = ChannelType.Huawei;
#elif Xiaomi
        public static ChannelType channelType = ChannelType.Xiaomi;
#elif Heisha
        public static ChannelType channelType = ChannelType.Heisha;         
#elif Oppo
        public static ChannelType channelType = ChannelType.Oppo;   
#elif Vivo
        public static ChannelType channelType = ChannelType.Vivo;   
#else
        public static ChannelType channelType = ChannelType.Hyz;
#endif


#if DEBUG_MISTBATTLE
        public static bool DEBUG_MISTBATTLE = true;
#else
        public static bool DEBUG_MISTBATTLE = false;
#endif

        //#if DEBUG_CONSOLE
        //        public static bool DEBUG_CONSOLE = true;
        //#else
        //        public static bool DEBUG_CONSOLE = false;
        //#endif

#if NEWBEE_DISABLE
        public static bool NEWBEE_DISABLE = true;
#else
        public static bool NEWBEE_DISABLE = false;
#endif

#if UNITY_EDITOR
        public static bool UNITY_EDITOR = true;
#else
        public static bool UNITY_EDITOR = false;
#endif

#if ILRuntime
        public static bool ILRuntime = true;
#else
        public static bool ILRuntime = false;
#endif

#if UNITY_EDITOR && DEBUG_UI
        public static bool DEBUG_UI = true;
#else
        public static bool DEBUG_UI = false;
#endif


#if UNITY_IOS
        public static bool iOSPlatform = true;    
#else
        public static bool iOSPlatform = false;
#endif

#if UNITY_ANDROID
        public static bool AndroidPlatform = true;
#else
        public static bool AndroidPlatform = false;
#endif

#if RemoveSplash
        public static bool Splash = true;
#else
        public static bool Splash = false;
#endif

#if HyzPhoneAccount
     public static bool HyzPhoneAccount = true;
#else
     public static bool HyzPhoneAccount = false;
#endif


    }
}
