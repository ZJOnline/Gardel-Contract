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
    unsafe class FightVersion_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(global::FightVersion);

            field = type.GetField("version", flag);
            app.RegisterCLRFieldGetter(field, get_version_0);
            app.RegisterCLRFieldSetter(field, set_version_0);


        }



        static object get_version_0(ref object o)
        {
            return ((global::FightVersion)o).version;
        }
        static void set_version_0(ref object o, object v)
        {
            ((global::FightVersion)o).version = (System.String)v;
        }


    }
}
