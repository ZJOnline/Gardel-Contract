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
    unsafe class MainLineAnimConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(global::MainLineAnimConfig);

            field = type.GetField("AnimJsonStr", flag);
            app.RegisterCLRFieldGetter(field, get_AnimJsonStr_0);
            app.RegisterCLRFieldSetter(field, set_AnimJsonStr_0);
            field = type.GetField("ControllComponents", flag);
            app.RegisterCLRFieldGetter(field, get_ControllComponents_1);
            app.RegisterCLRFieldSetter(field, set_ControllComponents_1);


        }



        static object get_AnimJsonStr_0(ref object o)
        {
            return ((global::MainLineAnimConfig)o).AnimJsonStr;
        }
        static void set_AnimJsonStr_0(ref object o, object v)
        {
            ((global::MainLineAnimConfig)o).AnimJsonStr = (System.String)v;
        }
        static object get_ControllComponents_1(ref object o)
        {
            return ((global::MainLineAnimConfig)o).ControllComponents;
        }
        static void set_ControllComponents_1(ref object o, object v)
        {
            ((global::MainLineAnimConfig)o).ControllComponents = (UnityEngine.Component[])v;
        }


    }
}
