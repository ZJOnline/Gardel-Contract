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
    unsafe class Excel_MistOptionalBoxConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.MistOptionalBoxConfig);

            field = type.GetField("optionallist", flag);
            app.RegisterCLRFieldGetter(field, get_optionallist_0);
            app.RegisterCLRFieldSetter(field, set_optionallist_0);


        }



        static object get_optionallist_0(ref object o)
        {
            return ((Excel.MistOptionalBoxConfig)o).optionallist;
        }
        static void set_optionallist_0(ref object o, object v)
        {
            ((Excel.MistOptionalBoxConfig)o).optionallist = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }


    }
}
