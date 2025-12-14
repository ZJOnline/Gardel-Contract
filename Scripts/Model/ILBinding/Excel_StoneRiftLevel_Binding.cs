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
    unsafe class Excel_StoneRiftLevel_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.StoneRiftLevel);

            field = type.GetField("upexp", flag);
            app.RegisterCLRFieldGetter(field, get_upexp_0);
            app.RegisterCLRFieldSetter(field, set_upexp_0);
            field = type.GetField("level", flag);
            app.RegisterCLRFieldGetter(field, get_level_1);
            app.RegisterCLRFieldSetter(field, set_level_1);


        }



        static object get_upexp_0(ref object o)
        {
            return ((Excel.StoneRiftLevel)o).upexp;
        }
        static void set_upexp_0(ref object o, object v)
        {
            ((Excel.StoneRiftLevel)o).upexp = (System.Int32)v;
        }
        static object get_level_1(ref object o)
        {
            return ((Excel.StoneRiftLevel)o).level;
        }
        static void set_level_1(ref object o, object v)
        {
            ((Excel.StoneRiftLevel)o).level = (System.Int32)v;
        }


    }
}
