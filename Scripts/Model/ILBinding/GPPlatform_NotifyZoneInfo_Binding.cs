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
    unsafe class GPPlatform_NotifyZoneInfo_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(GPPlatform.NotifyZoneInfo);

            field = type.GetField("role_id", flag);
            app.RegisterCLRFieldGetter(field, get_role_id_0);
            app.RegisterCLRFieldSetter(field, set_role_id_0);
            field = type.GetField("server_id", flag);
            app.RegisterCLRFieldGetter(field, get_server_id_1);
            app.RegisterCLRFieldSetter(field, set_server_id_1);
            field = type.GetField("role_name", flag);
            app.RegisterCLRFieldGetter(field, get_role_name_2);
            app.RegisterCLRFieldSetter(field, set_role_name_2);
            field = type.GetField("server_name", flag);
            app.RegisterCLRFieldGetter(field, get_server_name_3);
            app.RegisterCLRFieldSetter(field, set_server_name_3);

            args = new Type[]{};
            method = type.GetConstructor(flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Ctor_0);

        }



        static object get_role_id_0(ref object o)
        {
            return ((GPPlatform.NotifyZoneInfo)o).role_id;
        }
        static void set_role_id_0(ref object o, object v)
        {
            ((GPPlatform.NotifyZoneInfo)o).role_id = (System.String)v;
        }
        static object get_server_id_1(ref object o)
        {
            return ((GPPlatform.NotifyZoneInfo)o).server_id;
        }
        static void set_server_id_1(ref object o, object v)
        {
            ((GPPlatform.NotifyZoneInfo)o).server_id = (System.String)v;
        }
        static object get_role_name_2(ref object o)
        {
            return ((GPPlatform.NotifyZoneInfo)o).role_name;
        }
        static void set_role_name_2(ref object o, object v)
        {
            ((GPPlatform.NotifyZoneInfo)o).role_name = (System.String)v;
        }
        static object get_server_name_3(ref object o)
        {
            return ((GPPlatform.NotifyZoneInfo)o).server_name;
        }
        static void set_server_name_3(ref object o, object v)
        {
            ((GPPlatform.NotifyZoneInfo)o).server_name = (System.String)v;
        }

        static StackObject* Ctor_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* __ret = ILIntepreter.Minus(__esp, 0);

            var result_of_this_method = new GPPlatform.NotifyZoneInfo();

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }


    }
}
