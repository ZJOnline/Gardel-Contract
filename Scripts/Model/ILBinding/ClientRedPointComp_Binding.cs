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
    unsafe class ClientRedPointComp_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(global::ClientRedPointComp);

            field = type.GetField("GetNodeState", flag);
            app.RegisterCLRFieldGetter(field, get_GetNodeState_0);
            app.RegisterCLRFieldSetter(field, set_GetNodeState_0);


        }



        static object get_GetNodeState_0(ref object o)
        {
            return global::ClientRedPointComp.GetNodeState;
        }
        static void set_GetNodeState_0(ref object o, object v)
        {
            global::ClientRedPointComp.GetNodeState = (System.Func<System.String, System.String, System.Boolean>)v;
        }


    }
}
