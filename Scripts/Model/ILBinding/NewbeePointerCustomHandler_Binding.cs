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
    unsafe class NewbeePointerCustomHandler_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(global::NewbeePointerCustomHandler);

            field = type.GetField("listenType", flag);
            app.RegisterCLRFieldGetter(field, get_listenType_0);
            app.RegisterCLRFieldSetter(field, set_listenType_0);


        }



        static object get_listenType_0(ref object o)
        {
            return ((global::NewbeePointerCustomHandler)o).listenType;
        }
        static void set_listenType_0(ref object o, object v)
        {
            ((global::NewbeePointerCustomHandler)o).listenType = (UnityEngine.EventSystems.EventTriggerType)v;
        }


    }
}
