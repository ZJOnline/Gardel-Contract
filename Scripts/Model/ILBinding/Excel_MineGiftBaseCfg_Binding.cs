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
    unsafe class Excel_MineGiftBaseCfg_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.MineGiftBaseCfg);

            field = type.GetField("effectname", flag);
            app.RegisterCLRFieldGetter(field, get_effectname_0);
            app.RegisterCLRFieldSetter(field, set_effectname_0);
            field = type.GetField("iconres", flag);
            app.RegisterCLRFieldGetter(field, get_iconres_1);
            app.RegisterCLRFieldSetter(field, set_iconres_1);
            field = type.GetField("effectdes", flag);
            app.RegisterCLRFieldGetter(field, get_effectdes_2);
            app.RegisterCLRFieldSetter(field, set_effectdes_2);
            field = type.GetField("effecttime", flag);
            app.RegisterCLRFieldGetter(field, get_effecttime_3);
            app.RegisterCLRFieldSetter(field, set_effecttime_3);
            field = type.GetField("existtime", flag);
            app.RegisterCLRFieldGetter(field, get_existtime_4);
            app.RegisterCLRFieldSetter(field, set_existtime_4);
            field = type.GetField("mapprefab", flag);
            app.RegisterCLRFieldGetter(field, get_mapprefab_5);
            app.RegisterCLRFieldSetter(field, set_mapprefab_5);
            field = type.GetField("effecttype", flag);
            app.RegisterCLRFieldGetter(field, get_effecttype_6);
            app.RegisterCLRFieldSetter(field, set_effecttype_6);


        }



        static object get_effectname_0(ref object o)
        {
            return ((Excel.MineGiftBaseCfg)o).effectname;
        }
        static void set_effectname_0(ref object o, object v)
        {
            ((Excel.MineGiftBaseCfg)o).effectname = (System.Int32)v;
        }
        static object get_iconres_1(ref object o)
        {
            return ((Excel.MineGiftBaseCfg)o).iconres;
        }
        static void set_iconres_1(ref object o, object v)
        {
            ((Excel.MineGiftBaseCfg)o).iconres = (System.String)v;
        }
        static object get_effectdes_2(ref object o)
        {
            return ((Excel.MineGiftBaseCfg)o).effectdes;
        }
        static void set_effectdes_2(ref object o, object v)
        {
            ((Excel.MineGiftBaseCfg)o).effectdes = (System.Int32)v;
        }
        static object get_effecttime_3(ref object o)
        {
            return ((Excel.MineGiftBaseCfg)o).effecttime;
        }
        static void set_effecttime_3(ref object o, object v)
        {
            ((Excel.MineGiftBaseCfg)o).effecttime = (System.Int32)v;
        }
        static object get_existtime_4(ref object o)
        {
            return ((Excel.MineGiftBaseCfg)o).existtime;
        }
        static void set_existtime_4(ref object o, object v)
        {
            ((Excel.MineGiftBaseCfg)o).existtime = (System.Int32)v;
        }
        static object get_mapprefab_5(ref object o)
        {
            return ((Excel.MineGiftBaseCfg)o).mapprefab;
        }
        static void set_mapprefab_5(ref object o, object v)
        {
            ((Excel.MineGiftBaseCfg)o).mapprefab = (System.String)v;
        }
        static object get_effecttype_6(ref object o)
        {
            return ((Excel.MineGiftBaseCfg)o).effecttype;
        }
        static void set_effecttype_6(ref object o, object v)
        {
            ((Excel.MineGiftBaseCfg)o).effecttype = (System.Int32)v;
        }


    }
}
