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
    unsafe class Excel_LoadingBgRandom_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.LoadingBgRandom);

            field = type.GetField("loadingbg", flag);
            app.RegisterCLRFieldGetter(field, get_loadingbg_0);
            app.RegisterCLRFieldSetter(field, set_loadingbg_0);


        }



        static object get_loadingbg_0(ref object o)
        {
            return ((Excel.LoadingBgRandom)o).loadingbg;
        }
        static void set_loadingbg_0(ref object o, object v)
        {
            ((Excel.LoadingBgRandom)o).loadingbg = (System.Collections.Generic.List<System.String>)v;
        }


    }
}
