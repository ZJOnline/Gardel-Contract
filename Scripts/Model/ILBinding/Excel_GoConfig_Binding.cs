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
    unsafe class Excel_GoConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.GoConfig);

            field = type.GetField("drops", flag);
            app.RegisterCLRFieldGetter(field, get_drops_0);
            app.RegisterCLRFieldSetter(field, set_drops_0);
            field = type.GetField("type", flag);
            app.RegisterCLRFieldGetter(field, get_type_1);
            app.RegisterCLRFieldSetter(field, set_type_1);
            field = type.GetField("configid", flag);
            app.RegisterCLRFieldGetter(field, get_configid_2);
            app.RegisterCLRFieldSetter(field, set_configid_2);


        }



        static object get_drops_0(ref object o)
        {
            return ((Excel.GoConfig)o).drops;
        }
        static void set_drops_0(ref object o, object v)
        {
            ((Excel.GoConfig)o).drops = (System.String)v;
        }
        static object get_type_1(ref object o)
        {
            return ((Excel.GoConfig)o).type;
        }
        static void set_type_1(ref object o, object v)
        {
            ((Excel.GoConfig)o).type = (System.Int32)v;
        }
        static object get_configid_2(ref object o)
        {
            return ((Excel.GoConfig)o).configid;
        }
        static void set_configid_2(ref object o, object v)
        {
            ((Excel.GoConfig)o).configid = (System.Int32)v;
        }


    }
}
