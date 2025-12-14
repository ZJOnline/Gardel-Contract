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
    unsafe class Excel_Property_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.Property);

            field = type.GetField("name", flag);
            app.RegisterCLRFieldGetter(field, get_name_0);
            app.RegisterCLRFieldSetter(field, set_name_0);
            field = type.GetField("icon", flag);
            app.RegisterCLRFieldGetter(field, get_icon_1);
            app.RegisterCLRFieldSetter(field, set_icon_1);
            field = type.GetField("namedetails", flag);
            app.RegisterCLRFieldGetter(field, get_namedetails_2);
            app.RegisterCLRFieldSetter(field, set_namedetails_2);


        }



        static object get_name_0(ref object o)
        {
            return ((Excel.Property)o).name;
        }
        static void set_name_0(ref object o, object v)
        {
            ((Excel.Property)o).name = (System.Int32)v;
        }
        static object get_icon_1(ref object o)
        {
            return ((Excel.Property)o).icon;
        }
        static void set_icon_1(ref object o, object v)
        {
            ((Excel.Property)o).icon = (System.String)v;
        }
        static object get_namedetails_2(ref object o)
        {
            return ((Excel.Property)o).namedetails;
        }
        static void set_namedetails_2(ref object o, object v)
        {
            ((Excel.Property)o).namedetails = (System.Int32)v;
        }


    }
}
