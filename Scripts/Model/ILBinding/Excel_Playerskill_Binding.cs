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
    unsafe class Excel_Playerskill_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.Playerskill);

            field = type.GetField("name", flag);
            app.RegisterCLRFieldGetter(field, get_name_0);
            app.RegisterCLRFieldSetter(field, set_name_0);
            field = type.GetField("skillres", flag);
            app.RegisterCLRFieldGetter(field, get_skillres_1);
            app.RegisterCLRFieldSetter(field, set_skillres_1);
            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_2);
            app.RegisterCLRFieldSetter(field, set_id_2);
            field = type.GetField("unlock", flag);
            app.RegisterCLRFieldGetter(field, get_unlock_3);
            app.RegisterCLRFieldSetter(field, set_unlock_3);


        }



        static object get_name_0(ref object o)
        {
            return ((Excel.Playerskill)o).name;
        }
        static void set_name_0(ref object o, object v)
        {
            ((Excel.Playerskill)o).name = (System.Int32)v;
        }
        static object get_skillres_1(ref object o)
        {
            return ((Excel.Playerskill)o).skillres;
        }
        static void set_skillres_1(ref object o, object v)
        {
            ((Excel.Playerskill)o).skillres = (System.String)v;
        }
        static object get_id_2(ref object o)
        {
            return ((Excel.Playerskill)o).id;
        }
        static void set_id_2(ref object o, object v)
        {
            ((Excel.Playerskill)o).id = (System.Int32)v;
        }
        static object get_unlock_3(ref object o)
        {
            return ((Excel.Playerskill)o).unlock;
        }
        static void set_unlock_3(ref object o, object v)
        {
            ((Excel.Playerskill)o).unlock = (System.Int32)v;
        }


    }
}
