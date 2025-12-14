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
    unsafe class Excel_GodOfWarViewConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.GodOfWarViewConfig);

            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_0);
            app.RegisterCLRFieldSetter(field, set_id_0);
            field = type.GetField("listname", flag);
            app.RegisterCLRFieldGetter(field, get_listname_1);
            app.RegisterCLRFieldSetter(field, set_listname_1);


        }



        static object get_id_0(ref object o)
        {
            return ((Excel.GodOfWarViewConfig)o).id;
        }
        static void set_id_0(ref object o, object v)
        {
            ((Excel.GodOfWarViewConfig)o).id = (System.Int32)v;
        }
        static object get_listname_1(ref object o)
        {
            return ((Excel.GodOfWarViewConfig)o).listname;
        }
        static void set_listname_1(ref object o, object v)
        {
            ((Excel.GodOfWarViewConfig)o).listname = (System.Int32)v;
        }


    }
}
