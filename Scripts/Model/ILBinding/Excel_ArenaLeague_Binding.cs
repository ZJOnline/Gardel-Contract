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
    unsafe class Excel_ArenaLeague_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.ArenaLeague);

            field = type.GetField("name", flag);
            app.RegisterCLRFieldGetter(field, get_name_0);
            app.RegisterCLRFieldSetter(field, set_name_0);
            field = type.GetField("tip", flag);
            app.RegisterCLRFieldGetter(field, get_tip_1);
            app.RegisterCLRFieldSetter(field, set_tip_1);
            field = type.GetField("locktip", flag);
            app.RegisterCLRFieldGetter(field, get_locktip_2);
            app.RegisterCLRFieldSetter(field, set_locktip_2);
            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_3);
            app.RegisterCLRFieldSetter(field, set_id_3);
            field = type.GetField("startdan", flag);
            app.RegisterCLRFieldGetter(field, get_startdan_4);
            app.RegisterCLRFieldSetter(field, set_startdan_4);
            field = type.GetField("enddan", flag);
            app.RegisterCLRFieldGetter(field, get_enddan_5);
            app.RegisterCLRFieldSetter(field, set_enddan_5);
            field = type.GetField("canuseteamnumandpetcount", flag);
            app.RegisterCLRFieldGetter(field, get_canuseteamnumandpetcount_6);
            app.RegisterCLRFieldSetter(field, set_canuseteamnumandpetcount_6);


        }



        static object get_name_0(ref object o)
        {
            return ((Excel.ArenaLeague)o).name;
        }
        static void set_name_0(ref object o, object v)
        {
            ((Excel.ArenaLeague)o).name = (System.Int32)v;
        }
        static object get_tip_1(ref object o)
        {
            return ((Excel.ArenaLeague)o).tip;
        }
        static void set_tip_1(ref object o, object v)
        {
            ((Excel.ArenaLeague)o).tip = (System.Int32)v;
        }
        static object get_locktip_2(ref object o)
        {
            return ((Excel.ArenaLeague)o).locktip;
        }
        static void set_locktip_2(ref object o, object v)
        {
            ((Excel.ArenaLeague)o).locktip = (System.Int32)v;
        }
        static object get_id_3(ref object o)
        {
            return ((Excel.ArenaLeague)o).id;
        }
        static void set_id_3(ref object o, object v)
        {
            ((Excel.ArenaLeague)o).id = (System.Int32)v;
        }
        static object get_startdan_4(ref object o)
        {
            return ((Excel.ArenaLeague)o).startdan;
        }
        static void set_startdan_4(ref object o, object v)
        {
            ((Excel.ArenaLeague)o).startdan = (System.Int32)v;
        }
        static object get_enddan_5(ref object o)
        {
            return ((Excel.ArenaLeague)o).enddan;
        }
        static void set_enddan_5(ref object o, object v)
        {
            ((Excel.ArenaLeague)o).enddan = (System.Int32)v;
        }
        static object get_canuseteamnumandpetcount_6(ref object o)
        {
            return ((Excel.ArenaLeague)o).canuseteamnumandpetcount;
        }
        static void set_canuseteamnumandpetcount_6(ref object o, object v)
        {
            ((Excel.ArenaLeague)o).canuseteamnumandpetcount = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }


    }
}
