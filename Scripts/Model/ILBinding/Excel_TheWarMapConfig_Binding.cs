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
    unsafe class Excel_TheWarMapConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.TheWarMapConfig);

            field = type.GetField("effectlist", flag);
            app.RegisterCLRFieldGetter(field, get_effectlist_0);
            app.RegisterCLRFieldSetter(field, set_effectlist_0);
            field = type.GetField("selectz", flag);
            app.RegisterCLRFieldGetter(field, get_selectz_1);
            app.RegisterCLRFieldSetter(field, set_selectz_1);
            field = type.GetField("maxenergy", flag);
            app.RegisterCLRFieldGetter(field, get_maxenergy_2);
            app.RegisterCLRFieldSetter(field, set_maxenergy_2);
            field = type.GetField("name", flag);
            app.RegisterCLRFieldGetter(field, get_name_3);
            app.RegisterCLRFieldSetter(field, set_name_3);
            field = type.GetField("ruleimage", flag);
            app.RegisterCLRFieldGetter(field, get_ruleimage_4);
            app.RegisterCLRFieldSetter(field, set_ruleimage_4);
            field = type.GetField("showreward", flag);
            app.RegisterCLRFieldGetter(field, get_showreward_5);
            app.RegisterCLRFieldSetter(field, set_showreward_5);
            field = type.GetField("titleimage", flag);
            app.RegisterCLRFieldGetter(field, get_titleimage_6);
            app.RegisterCLRFieldSetter(field, set_titleimage_6);
            field = type.GetField("backimage", flag);
            app.RegisterCLRFieldGetter(field, get_backimage_7);
            app.RegisterCLRFieldSetter(field, set_backimage_7);
            field = type.GetField("petverifylevel", flag);
            app.RegisterCLRFieldGetter(field, get_petverifylevel_8);
            app.RegisterCLRFieldSetter(field, set_petverifylevel_8);
            field = type.GetField("showdoorpointbar", flag);
            app.RegisterCLRFieldGetter(field, get_showdoorpointbar_9);
            app.RegisterCLRFieldSetter(field, set_showdoorpointbar_9);
            field = type.GetField("showholywaterbossplusui", flag);
            app.RegisterCLRFieldGetter(field, get_showholywaterbossplusui_10);
            app.RegisterCLRFieldSetter(field, set_showholywaterbossplusui_10);
            field = type.GetField("shodoorpointbossplusui", flag);
            app.RegisterCLRFieldGetter(field, get_shodoorpointbossplusui_11);
            app.RegisterCLRFieldSetter(field, set_shodoorpointbossplusui_11);
            field = type.GetField("showwargoldbossplusui", flag);
            app.RegisterCLRFieldGetter(field, get_showwargoldbossplusui_12);
            app.RegisterCLRFieldSetter(field, set_showwargoldbossplusui_12);


        }



        static object get_effectlist_0(ref object o)
        {
            return ((Excel.TheWarMapConfig)o).effectlist;
        }
        static void set_effectlist_0(ref object o, object v)
        {
            ((Excel.TheWarMapConfig)o).effectlist = (System.Collections.Generic.List<System.String>)v;
        }
        static object get_selectz_1(ref object o)
        {
            return ((Excel.TheWarMapConfig)o).selectz;
        }
        static void set_selectz_1(ref object o, object v)
        {
            ((Excel.TheWarMapConfig)o).selectz = (System.Single)v;
        }
        static object get_maxenergy_2(ref object o)
        {
            return ((Excel.TheWarMapConfig)o).maxenergy;
        }
        static void set_maxenergy_2(ref object o, object v)
        {
            ((Excel.TheWarMapConfig)o).maxenergy = (System.Int32)v;
        }
        static object get_name_3(ref object o)
        {
            return ((Excel.TheWarMapConfig)o).name;
        }
        static void set_name_3(ref object o, object v)
        {
            ((Excel.TheWarMapConfig)o).name = (System.Int32)v;
        }
        static object get_ruleimage_4(ref object o)
        {
            return ((Excel.TheWarMapConfig)o).ruleimage;
        }
        static void set_ruleimage_4(ref object o, object v)
        {
            ((Excel.TheWarMapConfig)o).ruleimage = (System.Collections.Generic.List<System.String>)v;
        }
        static object get_showreward_5(ref object o)
        {
            return ((Excel.TheWarMapConfig)o).showreward;
        }
        static void set_showreward_5(ref object o, object v)
        {
            ((Excel.TheWarMapConfig)o).showreward = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_titleimage_6(ref object o)
        {
            return ((Excel.TheWarMapConfig)o).titleimage;
        }
        static void set_titleimage_6(ref object o, object v)
        {
            ((Excel.TheWarMapConfig)o).titleimage = (System.String)v;
        }
        static object get_backimage_7(ref object o)
        {
            return ((Excel.TheWarMapConfig)o).backimage;
        }
        static void set_backimage_7(ref object o, object v)
        {
            ((Excel.TheWarMapConfig)o).backimage = (System.String)v;
        }
        static object get_petverifylevel_8(ref object o)
        {
            return ((Excel.TheWarMapConfig)o).petverifylevel;
        }
        static void set_petverifylevel_8(ref object o, object v)
        {
            ((Excel.TheWarMapConfig)o).petverifylevel = (System.Int32)v;
        }
        static object get_showdoorpointbar_9(ref object o)
        {
            return ((Excel.TheWarMapConfig)o).showdoorpointbar;
        }
        static void set_showdoorpointbar_9(ref object o, object v)
        {
            ((Excel.TheWarMapConfig)o).showdoorpointbar = (System.Boolean)v;
        }
        static object get_showholywaterbossplusui_10(ref object o)
        {
            return ((Excel.TheWarMapConfig)o).showholywaterbossplusui;
        }
        static void set_showholywaterbossplusui_10(ref object o, object v)
        {
            ((Excel.TheWarMapConfig)o).showholywaterbossplusui = (System.Boolean)v;
        }
        static object get_shodoorpointbossplusui_11(ref object o)
        {
            return ((Excel.TheWarMapConfig)o).shodoorpointbossplusui;
        }
        static void set_shodoorpointbossplusui_11(ref object o, object v)
        {
            ((Excel.TheWarMapConfig)o).shodoorpointbossplusui = (System.Boolean)v;
        }
        static object get_showwargoldbossplusui_12(ref object o)
        {
            return ((Excel.TheWarMapConfig)o).showwargoldbossplusui;
        }
        static void set_showwargoldbossplusui_12(ref object o, object v)
        {
            ((Excel.TheWarMapConfig)o).showwargoldbossplusui = (System.Boolean)v;
        }


    }
}
