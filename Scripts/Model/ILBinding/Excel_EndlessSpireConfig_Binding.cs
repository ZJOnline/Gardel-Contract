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
    unsafe class Excel_EndlessSpireConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.EndlessSpireConfig);

            field = type.GetField("skinprefab", flag);
            app.RegisterCLRFieldGetter(field, get_skinprefab_0);
            app.RegisterCLRFieldSetter(field, set_skinprefab_0);
            field = type.GetField("lvlimit", flag);
            app.RegisterCLRFieldGetter(field, get_lvlimit_1);
            app.RegisterCLRFieldSetter(field, set_lvlimit_1);
            field = type.GetField("monsterteamid", flag);
            app.RegisterCLRFieldGetter(field, get_monsterteamid_2);
            app.RegisterCLRFieldSetter(field, set_monsterteamid_2);
            field = type.GetField("spirelv", flag);
            app.RegisterCLRFieldGetter(field, get_spirelv_3);
            app.RegisterCLRFieldSetter(field, set_spirelv_3);
            field = type.GetField("jumpbattlelvl", flag);
            app.RegisterCLRFieldGetter(field, get_jumpbattlelvl_4);
            app.RegisterCLRFieldSetter(field, set_jumpbattlelvl_4);


        }



        static object get_skinprefab_0(ref object o)
        {
            return ((Excel.EndlessSpireConfig)o).skinprefab;
        }
        static void set_skinprefab_0(ref object o, object v)
        {
            ((Excel.EndlessSpireConfig)o).skinprefab = (System.Int32)v;
        }
        static object get_lvlimit_1(ref object o)
        {
            return ((Excel.EndlessSpireConfig)o).lvlimit;
        }
        static void set_lvlimit_1(ref object o, object v)
        {
            ((Excel.EndlessSpireConfig)o).lvlimit = (System.Int32)v;
        }
        static object get_monsterteamid_2(ref object o)
        {
            return ((Excel.EndlessSpireConfig)o).monsterteamid;
        }
        static void set_monsterteamid_2(ref object o, object v)
        {
            ((Excel.EndlessSpireConfig)o).monsterteamid = (System.Int32)v;
        }
        static object get_spirelv_3(ref object o)
        {
            return ((Excel.EndlessSpireConfig)o).spirelv;
        }
        static void set_spirelv_3(ref object o, object v)
        {
            ((Excel.EndlessSpireConfig)o).spirelv = (System.Int32)v;
        }
        static object get_jumpbattlelvl_4(ref object o)
        {
            return ((Excel.EndlessSpireConfig)o).jumpbattlelvl;
        }
        static void set_jumpbattlelvl_4(ref object o, object v)
        {
            ((Excel.EndlessSpireConfig)o).jumpbattlelvl = (System.Int32)v;
        }


    }
}
