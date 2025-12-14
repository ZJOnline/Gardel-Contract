using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;

using ILRuntime.CLR.TypeSystem;
using ILRuntime.CLR.Method;
using ILRuntime.Runtime.Enviorment;
using ILRuntime.Runtime.Intepreter;
using ILRuntime.Runtime.Stack;
using ILRuntime.Reflection;
using ILRuntime.CLR.Utils;

namespace ILRuntime.Runtime.Generated
{
    unsafe class GPPlatform_PlatformAPISetting_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(GPPlatform.PlatformAPISetting);
            args = new Type[]{};
            method = type.GetMethod("get_Platform", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_Platform_0);

            field = type.GetField("Channel", flag);
            app.RegisterCLRFieldGetter(field, get_Channel_0);
            app.RegisterCLRFieldSetter(field, set_Channel_0);
            field = type.GetField("ClientSecret", flag);
            app.RegisterCLRFieldGetter(field, get_ClientSecret_1);
            app.RegisterCLRFieldSetter(field, set_ClientSecret_1);
            field = type.GetField("ClientId", flag);
            app.RegisterCLRFieldGetter(field, get_ClientId_2);
            app.RegisterCLRFieldSetter(field, set_ClientId_2);
            field = type.GetField("ServiceCenterServerH5Ip", flag);
            app.RegisterCLRFieldGetter(field, get_ServiceCenterServerH5Ip_3);
            app.RegisterCLRFieldSetter(field, set_ServiceCenterServerH5Ip_3);
            field = type.GetField("ServiceCenterServerH5HighServiceIp", flag);
            app.RegisterCLRFieldGetter(field, get_ServiceCenterServerH5HighServiceIp_4);
            app.RegisterCLRFieldSetter(field, set_ServiceCenterServerH5HighServiceIp_4);
            field = type.GetField("ServiceCenterServerIp", flag);
            app.RegisterCLRFieldGetter(field, get_ServiceCenterServerIp_5);
            app.RegisterCLRFieldSetter(field, set_ServiceCenterServerIp_5);
            field = type.GetField("SpinRequestMode", flag);
            app.RegisterCLRFieldGetter(field, get_SpinRequestMode_6);
            app.RegisterCLRFieldSetter(field, set_SpinRequestMode_6);
            field = type.GetField("SpinRetryInterval", flag);
            app.RegisterCLRFieldGetter(field, get_SpinRetryInterval_7);
            app.RegisterCLRFieldSetter(field, set_SpinRetryInterval_7);
            field = type.GetField("AccountServerInfo", flag);
            app.RegisterCLRFieldGetter(field, get_AccountServerInfo_8);
            app.RegisterCLRFieldSetter(field, set_AccountServerInfo_8);
            field = type.GetField("LoginServerInfo", flag);
            app.RegisterCLRFieldGetter(field, get_LoginServerInfo_9);
            app.RegisterCLRFieldSetter(field, set_LoginServerInfo_9);
            field = type.GetField("ZoneName", flag);
            app.RegisterCLRFieldGetter(field, get_ZoneName_10);
            app.RegisterCLRFieldSetter(field, set_ZoneName_10);
            field = type.GetField("RequestTimeOutInSec", flag);
            app.RegisterCLRFieldGetter(field, get_RequestTimeOutInSec_11);
            app.RegisterCLRFieldSetter(field, set_RequestTimeOutInSec_11);


        }


        static StackObject* get_Platform_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* __ret = ILIntepreter.Minus(__esp, 0);


            var result_of_this_method = GPPlatform.PlatformAPISetting.Platform;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }


        static object get_Channel_0(ref object o)
        {
            return GPPlatform.PlatformAPISetting.Channel;
        }
        static void set_Channel_0(ref object o, object v)
        {
            GPPlatform.PlatformAPISetting.Channel = (GPPlatform.ChannelType)v;
        }
        static object get_ClientSecret_1(ref object o)
        {
            return GPPlatform.PlatformAPISetting.ClientSecret;
        }
        static void set_ClientSecret_1(ref object o, object v)
        {
            GPPlatform.PlatformAPISetting.ClientSecret = (System.String)v;
        }
        static object get_ClientId_2(ref object o)
        {
            return GPPlatform.PlatformAPISetting.ClientId;
        }
        static void set_ClientId_2(ref object o, object v)
        {
            GPPlatform.PlatformAPISetting.ClientId = (System.String)v;
        }
        static object get_ServiceCenterServerH5Ip_3(ref object o)
        {
            return GPPlatform.PlatformAPISetting.ServiceCenterServerH5Ip;
        }
        static void set_ServiceCenterServerH5Ip_3(ref object o, object v)
        {
            GPPlatform.PlatformAPISetting.ServiceCenterServerH5Ip = (System.String)v;
        }
        static object get_ServiceCenterServerH5HighServiceIp_4(ref object o)
        {
            return GPPlatform.PlatformAPISetting.ServiceCenterServerH5HighServiceIp;
        }
        static void set_ServiceCenterServerH5HighServiceIp_4(ref object o, object v)
        {
            GPPlatform.PlatformAPISetting.ServiceCenterServerH5HighServiceIp = (System.String)v;
        }
        static object get_ServiceCenterServerIp_5(ref object o)
        {
            return GPPlatform.PlatformAPISetting.ServiceCenterServerIp;
        }
        static void set_ServiceCenterServerIp_5(ref object o, object v)
        {
            GPPlatform.PlatformAPISetting.ServiceCenterServerIp = (GPPlatform.PlatformServerInfo)v;
        }
        static object get_SpinRequestMode_6(ref object o)
        {
            return GPPlatform.PlatformAPISetting.SpinRequestMode;
        }
        static void set_SpinRequestMode_6(ref object o, object v)
        {
            GPPlatform.PlatformAPISetting.SpinRequestMode = (System.Boolean)v;
        }
        static object get_SpinRetryInterval_7(ref object o)
        {
            return GPPlatform.PlatformAPISetting.SpinRetryInterval;
        }
        static void set_SpinRetryInterval_7(ref object o, object v)
        {
            GPPlatform.PlatformAPISetting.SpinRetryInterval = (System.Single)v;
        }
        static object get_AccountServerInfo_8(ref object o)
        {
            return GPPlatform.PlatformAPISetting.AccountServerInfo;
        }
        static void set_AccountServerInfo_8(ref object o, object v)
        {
            GPPlatform.PlatformAPISetting.AccountServerInfo = (GPPlatform.PlatformServerInfo)v;
        }
        static object get_LoginServerInfo_9(ref object o)
        {
            return GPPlatform.PlatformAPISetting.LoginServerInfo;
        }
        static void set_LoginServerInfo_9(ref object o, object v)
        {
            GPPlatform.PlatformAPISetting.LoginServerInfo = (GPPlatform.PlatformServerInfo)v;
        }
        static object get_ZoneName_10(ref object o)
        {
            return GPPlatform.PlatformAPISetting.ZoneName;
        }
        static void set_ZoneName_10(ref object o, object v)
        {
            GPPlatform.PlatformAPISetting.ZoneName = (System.String)v;
        }
        static object get_RequestTimeOutInSec_11(ref object o)
        {
            return GPPlatform.PlatformAPISetting.RequestTimeOutInSec;
        }
        static void set_RequestTimeOutInSec_11(ref object o, object v)
        {
            GPPlatform.PlatformAPISetting.RequestTimeOutInSec = (System.Single)v;
        }


    }
}
