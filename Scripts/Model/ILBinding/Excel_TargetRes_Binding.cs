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
    unsafe class Excel_TargetRes_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.TargetRes);

            field = type.GetField("res", flag);
            app.RegisterCLRFieldGetter(field, get_res_0);
            app.RegisterCLRFieldSetter(field, set_res_0);
            field = type.GetField("functionname", flag);
            app.RegisterCLRFieldGetter(field, get_functionname_1);
            app.RegisterCLRFieldSetter(field, set_functionname_1);


        }



        static object get_res_0(ref object o)
        {
            return ((Excel.TargetRes)o).res;
        }
        static void set_res_0(ref object o, object v)
        {
            ((Excel.TargetRes)o).res = (System.String)v;
        }
        static object get_functionname_1(ref object o)
        {
            return ((Excel.TargetRes)o).functionname;
        }
        static void set_functionname_1(ref object o, object v)
        {
            ((Excel.TargetRes)o).functionname = (System.Int32)v;
        }


    }
}
