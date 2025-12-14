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
    unsafe class Excel_PetPowerWikiCfg_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.PetPowerWikiCfg);

            field = type.GetField("icon", flag);
            app.RegisterCLRFieldGetter(field, get_icon_0);
            app.RegisterCLRFieldSetter(field, set_icon_0);
            field = type.GetField("name", flag);
            app.RegisterCLRFieldGetter(field, get_name_1);
            app.RegisterCLRFieldSetter(field, set_name_1);
            field = type.GetField("effectname", flag);
            app.RegisterCLRFieldGetter(field, get_effectname_2);
            app.RegisterCLRFieldSetter(field, set_effectname_2);
            field = type.GetField("drops", flag);
            app.RegisterCLRFieldGetter(field, get_drops_3);
            app.RegisterCLRFieldSetter(field, set_drops_3);


        }



        static object get_icon_0(ref object o)
        {
            return ((Excel.PetPowerWikiCfg)o).icon;
        }
        static void set_icon_0(ref object o, object v)
        {
            ((Excel.PetPowerWikiCfg)o).icon = (System.String)v;
        }
        static object get_name_1(ref object o)
        {
            return ((Excel.PetPowerWikiCfg)o).name;
        }
        static void set_name_1(ref object o, object v)
        {
            ((Excel.PetPowerWikiCfg)o).name = (System.Int32)v;
        }
        static object get_effectname_2(ref object o)
        {
            return ((Excel.PetPowerWikiCfg)o).effectname;
        }
        static void set_effectname_2(ref object o, object v)
        {
            ((Excel.PetPowerWikiCfg)o).effectname = (System.Int32)v;
        }
        static object get_drops_3(ref object o)
        {
            return ((Excel.PetPowerWikiCfg)o).drops;
        }
        static void set_drops_3(ref object o, object v)
        {
            ((Excel.PetPowerWikiCfg)o).drops = (System.Collections.Generic.List<System.Int32>)v;
        }


    }
}
