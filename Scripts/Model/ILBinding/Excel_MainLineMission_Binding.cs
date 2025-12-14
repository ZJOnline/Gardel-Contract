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
    unsafe class Excel_MainLineMission_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.MainLineMission);

            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_0);
            app.RegisterCLRFieldSetter(field, set_id_0);
            field = type.GetField("mapres", flag);
            app.RegisterCLRFieldGetter(field, get_mapres_1);
            app.RegisterCLRFieldSetter(field, set_mapres_1);
            field = type.GetField("maptype", flag);
            app.RegisterCLRFieldGetter(field, get_maptype_2);
            app.RegisterCLRFieldSetter(field, set_maptype_2);
            field = type.GetField("title", flag);
            app.RegisterCLRFieldGetter(field, get_title_3);
            app.RegisterCLRFieldSetter(field, set_title_3);
            field = type.GetField("worldmapres", flag);
            app.RegisterCLRFieldGetter(field, get_worldmapres_4);
            app.RegisterCLRFieldSetter(field, set_worldmapres_4);
            field = type.GetField("mapname", flag);
            app.RegisterCLRFieldGetter(field, get_mapname_5);
            app.RegisterCLRFieldSetter(field, set_mapname_5);


        }



        static object get_id_0(ref object o)
        {
            return ((Excel.MainLineMission)o).id;
        }
        static void set_id_0(ref object o, object v)
        {
            ((Excel.MainLineMission)o).id = (System.Int32)v;
        }
        static object get_mapres_1(ref object o)
        {
            return ((Excel.MainLineMission)o).mapres;
        }
        static void set_mapres_1(ref object o, object v)
        {
            ((Excel.MainLineMission)o).mapres = (System.String)v;
        }
        static object get_maptype_2(ref object o)
        {
            return ((Excel.MainLineMission)o).maptype;
        }
        static void set_maptype_2(ref object o, object v)
        {
            ((Excel.MainLineMission)o).maptype = (System.Int32)v;
        }
        static object get_title_3(ref object o)
        {
            return ((Excel.MainLineMission)o).title;
        }
        static void set_title_3(ref object o, object v)
        {
            ((Excel.MainLineMission)o).title = (System.Int32)v;
        }
        static object get_worldmapres_4(ref object o)
        {
            return ((Excel.MainLineMission)o).worldmapres;
        }
        static void set_worldmapres_4(ref object o, object v)
        {
            ((Excel.MainLineMission)o).worldmapres = (System.String)v;
        }
        static object get_mapname_5(ref object o)
        {
            return ((Excel.MainLineMission)o).mapname;
        }
        static void set_mapname_5(ref object o, object v)
        {
            ((Excel.MainLineMission)o).mapname = (System.String)v;
        }


    }
}
