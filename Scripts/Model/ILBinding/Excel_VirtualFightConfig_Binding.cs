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
    unsafe class Excel_VirtualFightConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.VirtualFightConfig);

            field = type.GetField("fightmakeid", flag);
            app.RegisterCLRFieldGetter(field, get_fightmakeid_0);
            app.RegisterCLRFieldSetter(field, set_fightmakeid_0);
            field = type.GetField("selflevel", flag);
            app.RegisterCLRFieldGetter(field, get_selflevel_1);
            app.RegisterCLRFieldSetter(field, set_selflevel_1);
            field = type.GetField("selfavatar", flag);
            app.RegisterCLRFieldGetter(field, get_selfavatar_2);
            app.RegisterCLRFieldSetter(field, set_selfavatar_2);
            field = type.GetField("selfavatarborder", flag);
            app.RegisterCLRFieldGetter(field, get_selfavatarborder_3);
            app.RegisterCLRFieldSetter(field, set_selfavatarborder_3);
            field = type.GetField("enemyname", flag);
            app.RegisterCLRFieldGetter(field, get_enemyname_4);
            app.RegisterCLRFieldSetter(field, set_enemyname_4);
            field = type.GetField("enemylevel", flag);
            app.RegisterCLRFieldGetter(field, get_enemylevel_5);
            app.RegisterCLRFieldSetter(field, set_enemylevel_5);
            field = type.GetField("enemyavatar", flag);
            app.RegisterCLRFieldGetter(field, get_enemyavatar_6);
            app.RegisterCLRFieldSetter(field, set_enemyavatar_6);
            field = type.GetField("enemyavatarborder", flag);
            app.RegisterCLRFieldGetter(field, get_enemyavatarborder_7);
            app.RegisterCLRFieldSetter(field, set_enemyavatarborder_7);
            field = type.GetField("enemypets", flag);
            app.RegisterCLRFieldGetter(field, get_enemypets_8);
            app.RegisterCLRFieldSetter(field, set_enemypets_8);
            field = type.GetField("selfpets", flag);
            app.RegisterCLRFieldGetter(field, get_selfpets_9);
            app.RegisterCLRFieldSetter(field, set_selfpets_9);


        }



        static object get_fightmakeid_0(ref object o)
        {
            return ((Excel.VirtualFightConfig)o).fightmakeid;
        }
        static void set_fightmakeid_0(ref object o, object v)
        {
            ((Excel.VirtualFightConfig)o).fightmakeid = (System.Int32)v;
        }
        static object get_selflevel_1(ref object o)
        {
            return ((Excel.VirtualFightConfig)o).selflevel;
        }
        static void set_selflevel_1(ref object o, object v)
        {
            ((Excel.VirtualFightConfig)o).selflevel = (System.Int32)v;
        }
        static object get_selfavatar_2(ref object o)
        {
            return ((Excel.VirtualFightConfig)o).selfavatar;
        }
        static void set_selfavatar_2(ref object o, object v)
        {
            ((Excel.VirtualFightConfig)o).selfavatar = (System.Int32)v;
        }
        static object get_selfavatarborder_3(ref object o)
        {
            return ((Excel.VirtualFightConfig)o).selfavatarborder;
        }
        static void set_selfavatarborder_3(ref object o, object v)
        {
            ((Excel.VirtualFightConfig)o).selfavatarborder = (System.Int32)v;
        }
        static object get_enemyname_4(ref object o)
        {
            return ((Excel.VirtualFightConfig)o).enemyname;
        }
        static void set_enemyname_4(ref object o, object v)
        {
            ((Excel.VirtualFightConfig)o).enemyname = (System.Int32)v;
        }
        static object get_enemylevel_5(ref object o)
        {
            return ((Excel.VirtualFightConfig)o).enemylevel;
        }
        static void set_enemylevel_5(ref object o, object v)
        {
            ((Excel.VirtualFightConfig)o).enemylevel = (System.Int32)v;
        }
        static object get_enemyavatar_6(ref object o)
        {
            return ((Excel.VirtualFightConfig)o).enemyavatar;
        }
        static void set_enemyavatar_6(ref object o, object v)
        {
            ((Excel.VirtualFightConfig)o).enemyavatar = (System.Int32)v;
        }
        static object get_enemyavatarborder_7(ref object o)
        {
            return ((Excel.VirtualFightConfig)o).enemyavatarborder;
        }
        static void set_enemyavatarborder_7(ref object o, object v)
        {
            ((Excel.VirtualFightConfig)o).enemyavatarborder = (System.Int32)v;
        }
        static object get_enemypets_8(ref object o)
        {
            return ((Excel.VirtualFightConfig)o).enemypets;
        }
        static void set_enemypets_8(ref object o, object v)
        {
            ((Excel.VirtualFightConfig)o).enemypets = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_selfpets_9(ref object o)
        {
            return ((Excel.VirtualFightConfig)o).selfpets;
        }
        static void set_selfpets_9(ref object o, object v)
        {
            ((Excel.VirtualFightConfig)o).selfpets = (System.Collections.Generic.List<System.Int32>)v;
        }


    }
}
