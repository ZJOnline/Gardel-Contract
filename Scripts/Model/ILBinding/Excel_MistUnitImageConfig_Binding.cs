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
    unsafe class Excel_MistUnitImageConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.MistUnitImageConfig);

            field = type.GetField("spinename", flag);
            app.RegisterCLRFieldGetter(field, get_spinename_0);
            app.RegisterCLRFieldSetter(field, set_spinename_0);
            field = type.GetField("name", flag);
            app.RegisterCLRFieldGetter(field, get_name_1);
            app.RegisterCLRFieldSetter(field, set_name_1);


        }



        static object get_spinename_0(ref object o)
        {
            return ((Excel.MistUnitImageConfig)o).spinename;
        }
        static void set_spinename_0(ref object o, object v)
        {
            ((Excel.MistUnitImageConfig)o).spinename = (System.String)v;
        }
        static object get_name_1(ref object o)
        {
            return ((Excel.MistUnitImageConfig)o).name;
        }
        static void set_name_1(ref object o, object v)
        {
            ((Excel.MistUnitImageConfig)o).name = (System.Int32)v;
        }


    }
}
