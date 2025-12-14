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
    unsafe class Excel_HelpPetCfg_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.HelpPetCfg);

            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_0);
            app.RegisterCLRFieldSetter(field, set_id_0);
            field = type.GetField("petcfgid", flag);
            app.RegisterCLRFieldGetter(field, get_petcfgid_1);
            app.RegisterCLRFieldSetter(field, set_petcfgid_1);
            field = type.GetField("rarity", flag);
            app.RegisterCLRFieldGetter(field, get_rarity_2);
            app.RegisterCLRFieldSetter(field, set_rarity_2);
            field = type.GetField("level", flag);
            app.RegisterCLRFieldGetter(field, get_level_3);
            app.RegisterCLRFieldSetter(field, set_level_3);


        }



        static object get_id_0(ref object o)
        {
            return ((Excel.HelpPetCfg)o).id;
        }
        static void set_id_0(ref object o, object v)
        {
            ((Excel.HelpPetCfg)o).id = (System.String)v;
        }
        static object get_petcfgid_1(ref object o)
        {
            return ((Excel.HelpPetCfg)o).petcfgid;
        }
        static void set_petcfgid_1(ref object o, object v)
        {
            ((Excel.HelpPetCfg)o).petcfgid = (System.Int32)v;
        }
        static object get_rarity_2(ref object o)
        {
            return ((Excel.HelpPetCfg)o).rarity;
        }
        static void set_rarity_2(ref object o, object v)
        {
            ((Excel.HelpPetCfg)o).rarity = (System.Int32)v;
        }
        static object get_level_3(ref object o)
        {
            return ((Excel.HelpPetCfg)o).level;
        }
        static void set_level_3(ref object o, object v)
        {
            ((Excel.HelpPetCfg)o).level = (System.Int32)v;
        }


    }
}
