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
    unsafe class MainViewEffect_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(global::MainViewEffect);

            field = type.GetField("effectList", flag);
            app.RegisterCLRFieldGetter(field, get_effectList_0);
            app.RegisterCLRFieldSetter(field, set_effectList_0);


        }



        static object get_effectList_0(ref object o)
        {
            return ((global::MainViewEffect)o).effectList;
        }
        static void set_effectList_0(ref object o, object v)
        {
            ((global::MainViewEffect)o).effectList = (System.Collections.Generic.List<UnityEngine.GameObject>)v;
        }


    }
}
