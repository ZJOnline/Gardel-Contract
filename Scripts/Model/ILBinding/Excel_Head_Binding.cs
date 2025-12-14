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
    unsafe class Excel_Head_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.Head);

            field = type.GetField("icon", flag);
            app.RegisterCLRFieldGetter(field, get_icon_0);
            app.RegisterCLRFieldSetter(field, set_icon_0);
            field = type.GetField("iconres", flag);
            app.RegisterCLRFieldGetter(field, get_iconres_1);
            app.RegisterCLRFieldSetter(field, set_iconres_1);
            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_2);
            app.RegisterCLRFieldSetter(field, set_id_2);


        }



        static object get_icon_0(ref object o)
        {
            return ((Excel.Head)o).icon;
        }
        static void set_icon_0(ref object o, object v)
        {
            ((Excel.Head)o).icon = (System.String)v;
        }
        static object get_iconres_1(ref object o)
        {
            return ((Excel.Head)o).iconres;
        }
        static void set_iconres_1(ref object o, object v)
        {
            ((Excel.Head)o).iconres = (System.String)v;
        }
        static object get_id_2(ref object o)
        {
            return ((Excel.Head)o).id;
        }
        static void set_id_2(ref object o, object v)
        {
            ((Excel.Head)o).id = (System.Int32)v;
        }


    }
}
