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
    unsafe class GPPlatform_CommonSDKSubmitData_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(GPPlatform.CommonSDKSubmitData);

            field = type.GetField("PlayerCreateTimestampInMilli", flag);
            app.RegisterCLRFieldGetter(field, get_PlayerCreateTimestampInMilli_0);
            app.RegisterCLRFieldSetter(field, set_PlayerCreateTimestampInMilli_0);
            field = type.GetField("PlayerLevel", flag);
            app.RegisterCLRFieldGetter(field, get_PlayerLevel_1);
            app.RegisterCLRFieldSetter(field, set_PlayerLevel_1);
            field = type.GetField("PlayerName", flag);
            app.RegisterCLRFieldGetter(field, get_PlayerName_2);
            app.RegisterCLRFieldSetter(field, set_PlayerName_2);
            field = type.GetField("ServerId", flag);
            app.RegisterCLRFieldGetter(field, get_ServerId_3);
            app.RegisterCLRFieldSetter(field, set_ServerId_3);
            field = type.GetField("ServerName", flag);
            app.RegisterCLRFieldGetter(field, get_ServerName_4);
            app.RegisterCLRFieldSetter(field, set_ServerName_4);
            field = type.GetField("UserId", flag);
            app.RegisterCLRFieldGetter(field, get_UserId_5);
            app.RegisterCLRFieldSetter(field, set_UserId_5);

            args = new Type[]{};
            method = type.GetConstructor(flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Ctor_0);

        }



        static object get_PlayerCreateTimestampInMilli_0(ref object o)
        {
            return ((GPPlatform.CommonSDKSubmitData)o).PlayerCreateTimestampInMilli;
        }
        static void set_PlayerCreateTimestampInMilli_0(ref object o, object v)
        {
            ((GPPlatform.CommonSDKSubmitData)o).PlayerCreateTimestampInMilli = (System.Int64)v;
        }
        static object get_PlayerLevel_1(ref object o)
        {
            return ((GPPlatform.CommonSDKSubmitData)o).PlayerLevel;
        }
        static void set_PlayerLevel_1(ref object o, object v)
        {
            ((GPPlatform.CommonSDKSubmitData)o).PlayerLevel = (System.Int32)v;
        }
        static object get_PlayerName_2(ref object o)
        {
            return ((GPPlatform.CommonSDKSubmitData)o).PlayerName;
        }
        static void set_PlayerName_2(ref object o, object v)
        {
            ((GPPlatform.CommonSDKSubmitData)o).PlayerName = (System.String)v;
        }
        static object get_ServerId_3(ref object o)
        {
            return ((GPPlatform.CommonSDKSubmitData)o).ServerId;
        }
        static void set_ServerId_3(ref object o, object v)
        {
            ((GPPlatform.CommonSDKSubmitData)o).ServerId = (System.String)v;
        }
        static object get_ServerName_4(ref object o)
        {
            return ((GPPlatform.CommonSDKSubmitData)o).ServerName;
        }
        static void set_ServerName_4(ref object o, object v)
        {
            ((GPPlatform.CommonSDKSubmitData)o).ServerName = (System.String)v;
        }
        static object get_UserId_5(ref object o)
        {
            return ((GPPlatform.CommonSDKSubmitData)o).UserId;
        }
        static void set_UserId_5(ref object o, object v)
        {
            ((GPPlatform.CommonSDKSubmitData)o).UserId = (System.String)v;
        }

        static StackObject* Ctor_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* __ret = ILIntepreter.Minus(__esp, 0);

            var result_of_this_method = new GPPlatform.CommonSDKSubmitData();

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }


    }
}
