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
    unsafe class Excel_FightMake_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.FightMake);

            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_0);
            app.RegisterCLRFieldSetter(field, set_id_0);
            field = type.GetField("mapid", flag);
            app.RegisterCLRFieldGetter(field, get_mapid_1);
            app.RegisterCLRFieldSetter(field, set_mapid_1);
            field = type.GetField("name", flag);
            app.RegisterCLRFieldGetter(field, get_name_2);
            app.RegisterCLRFieldSetter(field, set_name_2);
            field = type.GetField("needfightpower", flag);
            app.RegisterCLRFieldGetter(field, get_needfightpower_3);
            app.RegisterCLRFieldSetter(field, set_needfightpower_3);
            field = type.GetField("loadingbgid", flag);
            app.RegisterCLRFieldGetter(field, get_loadingbgid_4);
            app.RegisterCLRFieldSetter(field, set_loadingbgid_4);
            field = type.GetField("monsterpropertyext", flag);
            app.RegisterCLRFieldGetter(field, get_monsterpropertyext_5);
            app.RegisterCLRFieldSetter(field, set_monsterpropertyext_5);
            field = type.GetField("nameargs", flag);
            app.RegisterCLRFieldGetter(field, get_nameargs_6);
            app.RegisterCLRFieldSetter(field, set_nameargs_6);
            field = type.GetField("winconditiondes", flag);
            app.RegisterCLRFieldGetter(field, get_winconditiondes_7);
            app.RegisterCLRFieldSetter(field, set_winconditiondes_7);
            field = type.GetField("rewardid", flag);
            app.RegisterCLRFieldGetter(field, get_rewardid_8);
            app.RegisterCLRFieldSetter(field, set_rewardid_8);


        }



        static object get_id_0(ref object o)
        {
            return ((Excel.FightMake)o).id;
        }
        static void set_id_0(ref object o, object v)
        {
            ((Excel.FightMake)o).id = (System.Int32)v;
        }
        static object get_mapid_1(ref object o)
        {
            return ((Excel.FightMake)o).mapid;
        }
        static void set_mapid_1(ref object o, object v)
        {
            ((Excel.FightMake)o).mapid = (System.Int32)v;
        }
        static object get_name_2(ref object o)
        {
            return ((Excel.FightMake)o).name;
        }
        static void set_name_2(ref object o, object v)
        {
            ((Excel.FightMake)o).name = (System.Int32)v;
        }
        static object get_needfightpower_3(ref object o)
        {
            return ((Excel.FightMake)o).needfightpower;
        }
        static void set_needfightpower_3(ref object o, object v)
        {
            ((Excel.FightMake)o).needfightpower = (System.Int32)v;
        }
        static object get_loadingbgid_4(ref object o)
        {
            return ((Excel.FightMake)o).loadingbgid;
        }
        static void set_loadingbgid_4(ref object o, object v)
        {
            ((Excel.FightMake)o).loadingbgid = (System.Int32)v;
        }
        static object get_monsterpropertyext_5(ref object o)
        {
            return ((Excel.FightMake)o).monsterpropertyext;
        }
        static void set_monsterpropertyext_5(ref object o, object v)
        {
            ((Excel.FightMake)o).monsterpropertyext = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_nameargs_6(ref object o)
        {
            return ((Excel.FightMake)o).nameargs;
        }
        static void set_nameargs_6(ref object o, object v)
        {
            ((Excel.FightMake)o).nameargs = (System.Collections.Generic.List<System.String>)v;
        }
        static object get_winconditiondes_7(ref object o)
        {
            return ((Excel.FightMake)o).winconditiondes;
        }
        static void set_winconditiondes_7(ref object o, object v)
        {
            ((Excel.FightMake)o).winconditiondes = (System.Int32)v;
        }
        static object get_rewardid_8(ref object o)
        {
            return ((Excel.FightMake)o).rewardid;
        }
        static void set_rewardid_8(ref object o, object v)
        {
            ((Excel.FightMake)o).rewardid = (System.Int32)v;
        }


    }
}
