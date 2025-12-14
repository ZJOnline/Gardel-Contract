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
    unsafe class Excel_PetRuneBlessCfg_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.PetRuneBlessCfg);

            field = type.GetField("icon", flag);
            app.RegisterCLRFieldGetter(field, get_icon_0);
            app.RegisterCLRFieldSetter(field, set_icon_0);
            field = type.GetField("tag", flag);
            app.RegisterCLRFieldGetter(field, get_tag_1);
            app.RegisterCLRFieldSetter(field, set_tag_1);


        }



        static object get_icon_0(ref object o)
        {
            return ((Excel.PetRuneBlessCfg)o).icon;
        }
        static void set_icon_0(ref object o, object v)
        {
            ((Excel.PetRuneBlessCfg)o).icon = (System.String)v;
        }
        static object get_tag_1(ref object o)
        {
            return ((Excel.PetRuneBlessCfg)o).tag;
        }
        static void set_tag_1(ref object o, object v)
        {
            ((Excel.PetRuneBlessCfg)o).tag = (System.Int32)v;
        }


    }
}
