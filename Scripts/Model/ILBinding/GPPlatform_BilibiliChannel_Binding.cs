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
    unsafe class GPPlatform_BilibiliChannel_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(GPPlatform.BilibiliChannel);
            args = new Type[]{};
            method = type.GetMethod("StartHeart", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, StartHeart_0);
            args = new Type[]{};
            method = type.GetMethod("StopHeart", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, StopHeart_1);

            field = type.GetField("app_id", flag);
            app.RegisterCLRFieldGetter(field, get_app_id_0);
            app.RegisterCLRFieldSetter(field, set_app_id_0);
            field = type.GetField("server_id", flag);
            app.RegisterCLRFieldGetter(field, get_server_id_1);
            app.RegisterCLRFieldSetter(field, set_server_id_1);
            field = type.GetField("merchant_id", flag);
            app.RegisterCLRFieldGetter(field, get_merchant_id_2);
            app.RegisterCLRFieldSetter(field, set_merchant_id_2);
            field = type.GetField("app_key", flag);
            app.RegisterCLRFieldGetter(field, get_app_key_3);
            app.RegisterCLRFieldSetter(field, set_app_key_3);
            field = type.GetField("userName", flag);
            app.RegisterCLRFieldGetter(field, get_userName_4);
            app.RegisterCLRFieldSetter(field, set_userName_4);


        }


        static StackObject* StartHeart_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GPPlatform.BilibiliChannel instance_of_this_method = (GPPlatform.BilibiliChannel)typeof(GPPlatform.BilibiliChannel).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.StartHeart();

            return __ret;
        }

        static StackObject* StopHeart_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GPPlatform.BilibiliChannel instance_of_this_method = (GPPlatform.BilibiliChannel)typeof(GPPlatform.BilibiliChannel).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.StopHeart();

            return __ret;
        }


        static object get_app_id_0(ref object o)
        {
            return GPPlatform.BilibiliChannel.app_id;
        }
        static void set_app_id_0(ref object o, object v)
        {
            GPPlatform.BilibiliChannel.app_id = (System.String)v;
        }
        static object get_server_id_1(ref object o)
        {
            return GPPlatform.BilibiliChannel.server_id;
        }
        static void set_server_id_1(ref object o, object v)
        {
            GPPlatform.BilibiliChannel.server_id = (System.String)v;
        }
        static object get_merchant_id_2(ref object o)
        {
            return GPPlatform.BilibiliChannel.merchant_id;
        }
        static void set_merchant_id_2(ref object o, object v)
        {
            GPPlatform.BilibiliChannel.merchant_id = (System.String)v;
        }
        static object get_app_key_3(ref object o)
        {
            return GPPlatform.BilibiliChannel.app_key;
        }
        static void set_app_key_3(ref object o, object v)
        {
            GPPlatform.BilibiliChannel.app_key = (System.String)v;
        }
        static object get_userName_4(ref object o)
        {
            return ((GPPlatform.BilibiliChannel)o).userName;
        }
        static void set_userName_4(ref object o, object v)
        {
            ((GPPlatform.BilibiliChannel)o).userName = (System.String)v;
        }


    }
}
