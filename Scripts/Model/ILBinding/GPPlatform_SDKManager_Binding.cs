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
    unsafe class GPPlatform_SDKManager_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(GPPlatform.SDKManager);
            args = new Type[]{};
            method = type.GetMethod("get_AccountInfo", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_AccountInfo_0);
            args = new Type[]{typeof(System.String[])};
            method = type.GetMethod("Pay", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Pay_1);
            args = new Type[]{typeof(System.Int32), typeof(System.String), typeof(System.String)};
            method = type.GetMethod("Pay", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Pay_2);
            args = new Type[]{};
            method = type.GetMethod("Init", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Init_3);
            args = new Type[]{typeof(System.String)};
            method = type.GetMethod("SetServerID", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, SetServerID_4);
            args = new Type[]{};
            method = type.GetMethod("OnFinishCallBack", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, OnFinishCallBack_5);
            args = new Type[]{};
            method = type.GetMethod("Logout", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Logout_6);
            args = new Type[]{typeof(System.String), typeof(System.Int32)};
            method = type.GetMethod("BindDevice", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, BindDevice_7);
            args = new Type[]{typeof(System.Boolean)};
            method = type.GetMethod("Login", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Login_8);
            args = new Type[]{typeof(GPPlatform.CommonSDKSubmitData)};
            method = type.GetMethod("SubmitSDKData", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, SubmitSDKData_9);
            args = new Type[]{typeof(GPPlatform.NotifyZoneInfo)};
            method = type.GetMethod("NotifyZoneInfo", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, NotifyZoneInfo_10);
            args = new Type[]{typeof(GPPlatform.CommonSDKSubmitData)};
            method = type.GetMethod("CreateRole", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, CreateRole_11);

            field = type.GetField("SourceId", flag);
            app.RegisterCLRFieldGetter(field, get_SourceId_0);
            app.RegisterCLRFieldSetter(field, set_SourceId_0);
            field = type.GetField("SDKChannel", flag);
            app.RegisterCLRFieldGetter(field, get_SDKChannel_1);
            app.RegisterCLRFieldSetter(field, set_SDKChannel_1);
            field = type.GetField("isSupportSignInWithApple", flag);
            app.RegisterCLRFieldGetter(field, get_isSupportSignInWithApple_2);
            app.RegisterCLRFieldSetter(field, set_isSupportSignInWithApple_2);
            field = type.GetField("isWaitLogin", flag);
            app.RegisterCLRFieldGetter(field, get_isWaitLogin_3);
            app.RegisterCLRFieldSetter(field, set_isWaitLogin_3);
            field = type.GetField("WaitAction", flag);
            app.RegisterCLRFieldGetter(field, get_WaitAction_4);
            app.RegisterCLRFieldSetter(field, set_WaitAction_4);
            field = type.GetField("MessageAction", flag);
            app.RegisterCLRFieldGetter(field, get_MessageAction_5);
            app.RegisterCLRFieldSetter(field, set_MessageAction_5);
            field = type.GetField("isWait", flag);
            app.RegisterCLRFieldGetter(field, get_isWait_6);
            app.RegisterCLRFieldSetter(field, set_isWait_6);


        }


        static StackObject* get_AccountInfo_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* __ret = ILIntepreter.Minus(__esp, 0);


            var result_of_this_method = GPPlatform.SDKManager.AccountInfo;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* Pay_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.String[] @paramList = (System.String[])typeof(System.String[]).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            var result_of_this_method = GPPlatform.SDKManager.Pay(@paramList);

            object obj_result_of_this_method = result_of_this_method;
            if(obj_result_of_this_method is CrossBindingAdaptorType)
            {    
                return ILIntepreter.PushObject(__ret, __mStack, ((CrossBindingAdaptorType)obj_result_of_this_method).ILInstance);
            }
            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* Pay_2(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 3);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.String @productName = (System.String)typeof(System.String).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.String @order = (System.String)typeof(System.String).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            System.Int32 @rmb = ptr_of_this_method->Value;


            var result_of_this_method = GPPlatform.SDKManager.Pay(@rmb, @order, @productName);

            object obj_result_of_this_method = result_of_this_method;
            if(obj_result_of_this_method is CrossBindingAdaptorType)
            {    
                return ILIntepreter.PushObject(__ret, __mStack, ((CrossBindingAdaptorType)obj_result_of_this_method).ILInstance);
            }
            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* Init_3(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* __ret = ILIntepreter.Minus(__esp, 0);


            var result_of_this_method = GPPlatform.SDKManager.Init();

            object obj_result_of_this_method = result_of_this_method;
            if(obj_result_of_this_method is CrossBindingAdaptorType)
            {    
                return ILIntepreter.PushObject(__ret, __mStack, ((CrossBindingAdaptorType)obj_result_of_this_method).ILInstance);
            }
            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* SetServerID_4(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.String @serverId = (System.String)typeof(System.String).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            GPPlatform.SDKManager.SetServerID(@serverId);

            return __ret;
        }

        static StackObject* OnFinishCallBack_5(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* __ret = ILIntepreter.Minus(__esp, 0);


            GPPlatform.SDKManager.OnFinishCallBack();

            return __ret;
        }

        static StackObject* Logout_6(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* __ret = ILIntepreter.Minus(__esp, 0);


            var result_of_this_method = GPPlatform.SDKManager.Logout();

            object obj_result_of_this_method = result_of_this_method;
            if(obj_result_of_this_method is CrossBindingAdaptorType)
            {    
                return ILIntepreter.PushObject(__ret, __mStack, ((CrossBindingAdaptorType)obj_result_of_this_method).ILInstance);
            }
            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* BindDevice_7(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int32 @serverIndex = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.String @userId = (System.String)typeof(System.String).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            GPPlatform.SDKManager.BindDevice(@userId, @serverIndex);

            return __ret;
        }

        static StackObject* Login_8(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Boolean @isSwitch = ptr_of_this_method->Value == 1;


            var result_of_this_method = GPPlatform.SDKManager.Login(@isSwitch);

            object obj_result_of_this_method = result_of_this_method;
            if(obj_result_of_this_method is CrossBindingAdaptorType)
            {    
                return ILIntepreter.PushObject(__ret, __mStack, ((CrossBindingAdaptorType)obj_result_of_this_method).ILInstance);
            }
            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* SubmitSDKData_9(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GPPlatform.CommonSDKSubmitData @data = (GPPlatform.CommonSDKSubmitData)typeof(GPPlatform.CommonSDKSubmitData).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            GPPlatform.SDKManager.SubmitSDKData(@data);

            return __ret;
        }

        static StackObject* NotifyZoneInfo_10(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GPPlatform.NotifyZoneInfo @notifyZoneInfo = (GPPlatform.NotifyZoneInfo)typeof(GPPlatform.NotifyZoneInfo).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            GPPlatform.SDKManager.NotifyZoneInfo(@notifyZoneInfo);

            return __ret;
        }

        static StackObject* CreateRole_11(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GPPlatform.CommonSDKSubmitData @data = (GPPlatform.CommonSDKSubmitData)typeof(GPPlatform.CommonSDKSubmitData).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            GPPlatform.SDKManager.CreateRole(@data);

            return __ret;
        }


        static object get_SourceId_0(ref object o)
        {
            return GPPlatform.SDKManager.SourceId;
        }
        static void set_SourceId_0(ref object o, object v)
        {
            GPPlatform.SDKManager.SourceId = (System.Int32)v;
        }
        static object get_SDKChannel_1(ref object o)
        {
            return GPPlatform.SDKManager.SDKChannel;
        }
        static void set_SDKChannel_1(ref object o, object v)
        {
            GPPlatform.SDKManager.SDKChannel = (GPPlatform.ISDKChannel)v;
        }
        static object get_isSupportSignInWithApple_2(ref object o)
        {
            return GPPlatform.SDKManager.isSupportSignInWithApple;
        }
        static void set_isSupportSignInWithApple_2(ref object o, object v)
        {
            GPPlatform.SDKManager.isSupportSignInWithApple = (System.Boolean)v;
        }
        static object get_isWaitLogin_3(ref object o)
        {
            return GPPlatform.SDKManager.isWaitLogin;
        }
        static void set_isWaitLogin_3(ref object o, object v)
        {
            GPPlatform.SDKManager.isWaitLogin = (System.Boolean)v;
        }
        static object get_WaitAction_4(ref object o)
        {
            return GPPlatform.SDKManager.WaitAction;
        }
        static void set_WaitAction_4(ref object o, object v)
        {
            GPPlatform.SDKManager.WaitAction = (System.Action<System.Boolean>)v;
        }
        static object get_MessageAction_5(ref object o)
        {
            return GPPlatform.SDKManager.MessageAction;
        }
        static void set_MessageAction_5(ref object o, object v)
        {
            GPPlatform.SDKManager.MessageAction = (System.Action)v;
        }
        static object get_isWait_6(ref object o)
        {
            return GPPlatform.SDKManager.isWait;
        }
        static void set_isWait_6(ref object o, object v)
        {
            GPPlatform.SDKManager.isWait = (System.Boolean)v;
        }


    }
}
