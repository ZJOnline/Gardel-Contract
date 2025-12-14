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
    unsafe class GPCommon_DebugConsole_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(GPCommon.DebugConsole);
            args = new Type[]{};
            method = type.GetMethod("get_NeedToLog", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_NeedToLog_0);

            field = type.GetField("HasSetup", flag);
            app.RegisterCLRFieldGetter(field, get_HasSetup_0);
            app.RegisterCLRFieldSetter(field, set_HasSetup_0);


        }


        static StackObject* get_NeedToLog_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* __ret = ILIntepreter.Minus(__esp, 0);


            var result_of_this_method = GPCommon.DebugConsole.NeedToLog;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method ? 1 : 0;
            return __ret + 1;
        }


        static object get_HasSetup_0(ref object o)
        {
            return GPCommon.DebugConsole.HasSetup;
        }
        static void set_HasSetup_0(ref object o, object v)
        {
            GPCommon.DebugConsole.HasSetup = (System.Boolean)v;
        }


    }
}
