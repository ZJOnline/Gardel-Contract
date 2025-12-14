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
    unsafe class Excel_MainLineEpisodeNodeConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.MainLineEpisodeNodeConfig);

            field = type.GetField("x", flag);
            app.RegisterCLRFieldGetter(field, get_x_0);
            app.RegisterCLRFieldSetter(field, set_x_0);
            field = type.GetField("y", flag);
            app.RegisterCLRFieldGetter(field, get_y_1);
            app.RegisterCLRFieldSetter(field, set_y_1);
            field = type.GetField("laterplot", flag);
            app.RegisterCLRFieldGetter(field, get_laterplot_2);
            app.RegisterCLRFieldSetter(field, set_laterplot_2);
            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_3);
            app.RegisterCLRFieldSetter(field, set_id_3);
            field = type.GetField("beforeplot", flag);
            app.RegisterCLRFieldGetter(field, get_beforeplot_4);
            app.RegisterCLRFieldSetter(field, set_beforeplot_4);
            field = type.GetField("fightmakeid", flag);
            app.RegisterCLRFieldGetter(field, get_fightmakeid_5);
            app.RegisterCLRFieldSetter(field, set_fightmakeid_5);
            field = type.GetField("type", flag);
            app.RegisterCLRFieldGetter(field, get_type_6);
            app.RegisterCLRFieldSetter(field, set_type_6);
            field = type.GetField("reviewplot", flag);
            app.RegisterCLRFieldGetter(field, get_reviewplot_7);
            app.RegisterCLRFieldSetter(field, set_reviewplot_7);
            field = type.GetField("showname", flag);
            app.RegisterCLRFieldGetter(field, get_showname_8);
            app.RegisterCLRFieldSetter(field, set_showname_8);
            field = type.GetField("showimage", flag);
            app.RegisterCLRFieldGetter(field, get_showimage_9);
            app.RegisterCLRFieldSetter(field, set_showimage_9);
            field = type.GetField("showreward", flag);
            app.RegisterCLRFieldGetter(field, get_showreward_10);
            app.RegisterCLRFieldSetter(field, set_showreward_10);
            field = type.GetField("helppetnum", flag);
            app.RegisterCLRFieldGetter(field, get_helppetnum_11);
            app.RegisterCLRFieldSetter(field, set_helppetnum_11);
            field = type.GetField("helppetpool", flag);
            app.RegisterCLRFieldGetter(field, get_helppetpool_12);
            app.RegisterCLRFieldSetter(field, set_helppetpool_12);
            field = type.GetField("playerskill", flag);
            app.RegisterCLRFieldGetter(field, get_playerskill_13);
            app.RegisterCLRFieldSetter(field, set_playerskill_13);


        }



        static object get_x_0(ref object o)
        {
            return ((Excel.MainLineEpisodeNodeConfig)o).x;
        }
        static void set_x_0(ref object o, object v)
        {
            ((Excel.MainLineEpisodeNodeConfig)o).x = (System.Single)v;
        }
        static object get_y_1(ref object o)
        {
            return ((Excel.MainLineEpisodeNodeConfig)o).y;
        }
        static void set_y_1(ref object o, object v)
        {
            ((Excel.MainLineEpisodeNodeConfig)o).y = (System.Single)v;
        }
        static object get_laterplot_2(ref object o)
        {
            return ((Excel.MainLineEpisodeNodeConfig)o).laterplot;
        }
        static void set_laterplot_2(ref object o, object v)
        {
            ((Excel.MainLineEpisodeNodeConfig)o).laterplot = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_id_3(ref object o)
        {
            return ((Excel.MainLineEpisodeNodeConfig)o).id;
        }
        static void set_id_3(ref object o, object v)
        {
            ((Excel.MainLineEpisodeNodeConfig)o).id = (System.Int32)v;
        }
        static object get_beforeplot_4(ref object o)
        {
            return ((Excel.MainLineEpisodeNodeConfig)o).beforeplot;
        }
        static void set_beforeplot_4(ref object o, object v)
        {
            ((Excel.MainLineEpisodeNodeConfig)o).beforeplot = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_fightmakeid_5(ref object o)
        {
            return ((Excel.MainLineEpisodeNodeConfig)o).fightmakeid;
        }
        static void set_fightmakeid_5(ref object o, object v)
        {
            ((Excel.MainLineEpisodeNodeConfig)o).fightmakeid = (System.Int32)v;
        }
        static object get_type_6(ref object o)
        {
            return ((Excel.MainLineEpisodeNodeConfig)o).type;
        }
        static void set_type_6(ref object o, object v)
        {
            ((Excel.MainLineEpisodeNodeConfig)o).type = (System.Int32)v;
        }
        static object get_reviewplot_7(ref object o)
        {
            return ((Excel.MainLineEpisodeNodeConfig)o).reviewplot;
        }
        static void set_reviewplot_7(ref object o, object v)
        {
            ((Excel.MainLineEpisodeNodeConfig)o).reviewplot = (System.Int32)v;
        }
        static object get_showname_8(ref object o)
        {
            return ((Excel.MainLineEpisodeNodeConfig)o).showname;
        }
        static void set_showname_8(ref object o, object v)
        {
            ((Excel.MainLineEpisodeNodeConfig)o).showname = (System.Int32)v;
        }
        static object get_showimage_9(ref object o)
        {
            return ((Excel.MainLineEpisodeNodeConfig)o).showimage;
        }
        static void set_showimage_9(ref object o, object v)
        {
            ((Excel.MainLineEpisodeNodeConfig)o).showimage = (System.String)v;
        }
        static object get_showreward_10(ref object o)
        {
            return ((Excel.MainLineEpisodeNodeConfig)o).showreward;
        }
        static void set_showreward_10(ref object o, object v)
        {
            ((Excel.MainLineEpisodeNodeConfig)o).showreward = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_helppetnum_11(ref object o)
        {
            return ((Excel.MainLineEpisodeNodeConfig)o).helppetnum;
        }
        static void set_helppetnum_11(ref object o, object v)
        {
            ((Excel.MainLineEpisodeNodeConfig)o).helppetnum = (System.Int32)v;
        }
        static object get_helppetpool_12(ref object o)
        {
            return ((Excel.MainLineEpisodeNodeConfig)o).helppetpool;
        }
        static void set_helppetpool_12(ref object o, object v)
        {
            ((Excel.MainLineEpisodeNodeConfig)o).helppetpool = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_playerskill_13(ref object o)
        {
            return ((Excel.MainLineEpisodeNodeConfig)o).playerskill;
        }
        static void set_playerskill_13(ref object o, object v)
        {
            ((Excel.MainLineEpisodeNodeConfig)o).playerskill = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }


    }
}
