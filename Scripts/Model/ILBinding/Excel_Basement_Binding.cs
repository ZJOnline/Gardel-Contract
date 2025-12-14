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
    unsafe class Excel_Basement_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.Basement);

            field = type.GetField("spineid", flag);
            app.RegisterCLRFieldGetter(field, get_spineid_0);
            app.RegisterCLRFieldSetter(field, set_spineid_0);


        }



        static object get_spineid_0(ref object o)
        {
            return ((Excel.Basement)o).spineid;
        }
        static void set_spineid_0(ref object o, object v)
        {
            ((Excel.Basement)o).spineid = (System.Int32)v;
        }


    }
}
