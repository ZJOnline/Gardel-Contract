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
    unsafe class Excel_MistUnitTypeConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.MistUnitTypeConfig);

            field = type.GetField("minimapicon", flag);
            app.RegisterCLRFieldGetter(field, get_minimapicon_0);
            app.RegisterCLRFieldSetter(field, set_minimapicon_0);
            field = type.GetField("unitquality", flag);
            app.RegisterCLRFieldGetter(field, get_unitquality_1);
            app.RegisterCLRFieldSetter(field, set_unitquality_1);
            field = type.GetField("unitname", flag);
            app.RegisterCLRFieldGetter(field, get_unitname_2);
            app.RegisterCLRFieldSetter(field, set_unitname_2);


        }



        static object get_minimapicon_0(ref object o)
        {
            return ((Excel.MistUnitTypeConfig)o).minimapicon;
        }
        static void set_minimapicon_0(ref object o, object v)
        {
            ((Excel.MistUnitTypeConfig)o).minimapicon = (System.String)v;
        }
        static object get_unitquality_1(ref object o)
        {
            return ((Excel.MistUnitTypeConfig)o).unitquality;
        }
        static void set_unitquality_1(ref object o, object v)
        {
            ((Excel.MistUnitTypeConfig)o).unitquality = (System.Int32)v;
        }
        static object get_unitname_2(ref object o)
        {
            return ((Excel.MistUnitTypeConfig)o).unitname;
        }
        static void set_unitname_2(ref object o, object v)
        {
            ((Excel.MistUnitTypeConfig)o).unitname = (System.Int32)v;
        }


    }
}
