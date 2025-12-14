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
    unsafe class Excel_MainLineQuickOnHook_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.MainLineQuickOnHook);

            field = type.GetField("time", flag);
            app.RegisterCLRFieldGetter(field, get_time_0);
            app.RegisterCLRFieldSetter(field, set_time_0);
            field = type.GetField("consumes", flag);
            app.RegisterCLRFieldGetter(field, get_consumes_1);
            app.RegisterCLRFieldSetter(field, set_consumes_1);


        }



        static object get_time_0(ref object o)
        {
            return ((Excel.MainLineQuickOnHook)o).time;
        }
        static void set_time_0(ref object o, object v)
        {
            ((Excel.MainLineQuickOnHook)o).time = (System.Int32)v;
        }
        static object get_consumes_1(ref object o)
        {
            return ((Excel.MainLineQuickOnHook)o).consumes;
        }
        static void set_consumes_1(ref object o, object v)
        {
            ((Excel.MainLineQuickOnHook)o).consumes = (System.Collections.Generic.List<System.Int32>)v;
        }


    }
}
