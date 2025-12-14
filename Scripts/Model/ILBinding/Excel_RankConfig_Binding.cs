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
    unsafe class Excel_RankConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.RankConfig);

            field = type.GetField("scoredes_prefix", flag);
            app.RegisterCLRFieldGetter(field, get_scoredes_prefix_0);
            app.RegisterCLRFieldSetter(field, set_scoredes_prefix_0);
            field = type.GetField("tableheadtext", flag);
            app.RegisterCLRFieldGetter(field, get_tableheadtext_1);
            app.RegisterCLRFieldSetter(field, set_tableheadtext_1);
            field = type.GetField("seasongroup", flag);
            app.RegisterCLRFieldGetter(field, get_seasongroup_2);
            app.RegisterCLRFieldSetter(field, set_seasongroup_2);
            field = type.GetField("bgres", flag);
            app.RegisterCLRFieldGetter(field, get_bgres_3);
            app.RegisterCLRFieldSetter(field, set_bgres_3);
            field = type.GetField("ranktype", flag);
            app.RegisterCLRFieldGetter(field, get_ranktype_4);
            app.RegisterCLRFieldSetter(field, set_ranktype_4);
            field = type.GetField("rankname", flag);
            app.RegisterCLRFieldGetter(field, get_rankname_5);
            app.RegisterCLRFieldSetter(field, set_rankname_5);
            field = type.GetField("rankforpet", flag);
            app.RegisterCLRFieldGetter(field, get_rankforpet_6);
            app.RegisterCLRFieldSetter(field, set_rankforpet_6);
            field = type.GetField("rankreward_target", flag);
            app.RegisterCLRFieldGetter(field, get_rankreward_target_7);
            app.RegisterCLRFieldSetter(field, set_rankreward_target_7);
            field = type.GetField("rankreward_range", flag);
            app.RegisterCLRFieldGetter(field, get_rankreward_range_8);
            app.RegisterCLRFieldSetter(field, set_rankreward_range_8);
            field = type.GetField("rankrefreshtime", flag);
            app.RegisterCLRFieldGetter(field, get_rankrefreshtime_9);
            app.RegisterCLRFieldSetter(field, set_rankrefreshtime_9);


        }



        static object get_scoredes_prefix_0(ref object o)
        {
            return ((Excel.RankConfig)o).scoredes_prefix;
        }
        static void set_scoredes_prefix_0(ref object o, object v)
        {
            ((Excel.RankConfig)o).scoredes_prefix = (System.Int32)v;
        }
        static object get_tableheadtext_1(ref object o)
        {
            return ((Excel.RankConfig)o).tableheadtext;
        }
        static void set_tableheadtext_1(ref object o, object v)
        {
            ((Excel.RankConfig)o).tableheadtext = (System.Int32)v;
        }
        static object get_seasongroup_2(ref object o)
        {
            return ((Excel.RankConfig)o).seasongroup;
        }
        static void set_seasongroup_2(ref object o, object v)
        {
            ((Excel.RankConfig)o).seasongroup = (System.Int32)v;
        }
        static object get_bgres_3(ref object o)
        {
            return ((Excel.RankConfig)o).bgres;
        }
        static void set_bgres_3(ref object o, object v)
        {
            ((Excel.RankConfig)o).bgres = (System.String)v;
        }
        static object get_ranktype_4(ref object o)
        {
            return ((Excel.RankConfig)o).ranktype;
        }
        static void set_ranktype_4(ref object o, object v)
        {
            ((Excel.RankConfig)o).ranktype = (System.Int32)v;
        }
        static object get_rankname_5(ref object o)
        {
            return ((Excel.RankConfig)o).rankname;
        }
        static void set_rankname_5(ref object o, object v)
        {
            ((Excel.RankConfig)o).rankname = (System.Int32)v;
        }
        static object get_rankforpet_6(ref object o)
        {
            return ((Excel.RankConfig)o).rankforpet;
        }
        static void set_rankforpet_6(ref object o, object v)
        {
            ((Excel.RankConfig)o).rankforpet = (System.Boolean)v;
        }
        static object get_rankreward_target_7(ref object o)
        {
            return ((Excel.RankConfig)o).rankreward_target;
        }
        static void set_rankreward_target_7(ref object o, object v)
        {
            ((Excel.RankConfig)o).rankreward_target = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_rankreward_range_8(ref object o)
        {
            return ((Excel.RankConfig)o).rankreward_range;
        }
        static void set_rankreward_range_8(ref object o, object v)
        {
            ((Excel.RankConfig)o).rankreward_range = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_rankrefreshtime_9(ref object o)
        {
            return ((Excel.RankConfig)o).rankrefreshtime;
        }
        static void set_rankrefreshtime_9(ref object o, object v)
        {
            ((Excel.RankConfig)o).rankrefreshtime = (System.Int32)v;
        }


    }
}
