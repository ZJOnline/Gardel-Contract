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
    unsafe class Excel_MistWorldMapConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.MistWorldMapConfig);

            field = type.GetField("level", flag);
            app.RegisterCLRFieldGetter(field, get_level_0);
            app.RegisterCLRFieldSetter(field, set_level_0);
            field = type.GetField("mapname", flag);
            app.RegisterCLRFieldGetter(field, get_mapname_1);
            app.RegisterCLRFieldSetter(field, set_mapname_1);
            field = type.GetField("battlepower", flag);
            app.RegisterCLRFieldGetter(field, get_battlepower_2);
            app.RegisterCLRFieldSetter(field, set_battlepower_2);
            field = type.GetField("teleporterlist", flag);
            app.RegisterCLRFieldGetter(field, get_teleporterlist_3);
            app.RegisterCLRFieldSetter(field, set_teleporterlist_3);
            field = type.GetField("loadingbg", flag);
            app.RegisterCLRFieldGetter(field, get_loadingbg_4);
            app.RegisterCLRFieldSetter(field, set_loadingbg_4);
            field = type.GetField("loadingdescimg", flag);
            app.RegisterCLRFieldGetter(field, get_loadingdescimg_5);
            app.RegisterCLRFieldSetter(field, set_loadingdescimg_5);
            field = type.GetField("loadingrandomtipid", flag);
            app.RegisterCLRFieldGetter(field, get_loadingrandomtipid_6);
            app.RegisterCLRFieldSetter(field, set_loadingrandomtipid_6);
            field = type.GetField("boxlootlist", flag);
            app.RegisterCLRFieldGetter(field, get_boxlootlist_7);
            app.RegisterCLRFieldSetter(field, set_boxlootlist_7);
            field = type.GetField("maprule", flag);
            app.RegisterCLRFieldGetter(field, get_maprule_8);
            app.RegisterCLRFieldSetter(field, set_maprule_8);
            field = type.GetField("mistruleid", flag);
            app.RegisterCLRFieldGetter(field, get_mistruleid_9);
            app.RegisterCLRFieldSetter(field, set_mistruleid_9);


        }



        static object get_level_0(ref object o)
        {
            return ((Excel.MistWorldMapConfig)o).level;
        }
        static void set_level_0(ref object o, object v)
        {
            ((Excel.MistWorldMapConfig)o).level = (System.Int32)v;
        }
        static object get_mapname_1(ref object o)
        {
            return ((Excel.MistWorldMapConfig)o).mapname;
        }
        static void set_mapname_1(ref object o, object v)
        {
            ((Excel.MistWorldMapConfig)o).mapname = (System.Int32)v;
        }
        static object get_battlepower_2(ref object o)
        {
            return ((Excel.MistWorldMapConfig)o).battlepower;
        }
        static void set_battlepower_2(ref object o, object v)
        {
            ((Excel.MistWorldMapConfig)o).battlepower = (System.Int32)v;
        }
        static object get_teleporterlist_3(ref object o)
        {
            return ((Excel.MistWorldMapConfig)o).teleporterlist;
        }
        static void set_teleporterlist_3(ref object o, object v)
        {
            ((Excel.MistWorldMapConfig)o).teleporterlist = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_loadingbg_4(ref object o)
        {
            return ((Excel.MistWorldMapConfig)o).loadingbg;
        }
        static void set_loadingbg_4(ref object o, object v)
        {
            ((Excel.MistWorldMapConfig)o).loadingbg = (System.String)v;
        }
        static object get_loadingdescimg_5(ref object o)
        {
            return ((Excel.MistWorldMapConfig)o).loadingdescimg;
        }
        static void set_loadingdescimg_5(ref object o, object v)
        {
            ((Excel.MistWorldMapConfig)o).loadingdescimg = (System.String)v;
        }
        static object get_loadingrandomtipid_6(ref object o)
        {
            return ((Excel.MistWorldMapConfig)o).loadingrandomtipid;
        }
        static void set_loadingrandomtipid_6(ref object o, object v)
        {
            ((Excel.MistWorldMapConfig)o).loadingrandomtipid = (System.Int32)v;
        }
        static object get_boxlootlist_7(ref object o)
        {
            return ((Excel.MistWorldMapConfig)o).boxlootlist;
        }
        static void set_boxlootlist_7(ref object o, object v)
        {
            ((Excel.MistWorldMapConfig)o).boxlootlist = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_maprule_8(ref object o)
        {
            return ((Excel.MistWorldMapConfig)o).maprule;
        }
        static void set_maprule_8(ref object o, object v)
        {
            ((Excel.MistWorldMapConfig)o).maprule = (System.Int32)v;
        }
        static object get_mistruleid_9(ref object o)
        {
            return ((Excel.MistWorldMapConfig)o).mistruleid;
        }
        static void set_mistruleid_9(ref object o, object v)
        {
            ((Excel.MistWorldMapConfig)o).mistruleid = (System.Int32)v;
        }


    }
}
