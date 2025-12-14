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
    unsafe class Excel_PetTypeCfg_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.PetTypeCfg);

            field = type.GetField("propertybgprefab", flag);
            app.RegisterCLRFieldGetter(field, get_propertybgprefab_0);
            app.RegisterCLRFieldSetter(field, set_propertybgprefab_0);
            field = type.GetField("viewbgprefab", flag);
            app.RegisterCLRFieldGetter(field, get_viewbgprefab_1);
            app.RegisterCLRFieldSetter(field, set_viewbgprefab_1);


        }



        static object get_propertybgprefab_0(ref object o)
        {
            return ((Excel.PetTypeCfg)o).propertybgprefab;
        }
        static void set_propertybgprefab_0(ref object o, object v)
        {
            ((Excel.PetTypeCfg)o).propertybgprefab = (System.String)v;
        }
        static object get_viewbgprefab_1(ref object o)
        {
            return ((Excel.PetTypeCfg)o).viewbgprefab;
        }
        static void set_viewbgprefab_1(ref object o, object v)
        {
            ((Excel.PetTypeCfg)o).viewbgprefab = (System.String)v;
        }


    }
}
