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
    unsafe class Excel_MineBaseConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.MineBaseConfig);

            field = type.GetField("quality", flag);
            app.RegisterCLRFieldGetter(field, get_quality_0);
            app.RegisterCLRFieldSetter(field, set_quality_0);
            field = type.GetField("level", flag);
            app.RegisterCLRFieldGetter(field, get_level_1);
            app.RegisterCLRFieldSetter(field, set_level_1);
            field = type.GetField("dailyminerewardlist", flag);
            app.RegisterCLRFieldGetter(field, get_dailyminerewardlist_2);
            app.RegisterCLRFieldSetter(field, set_dailyminerewardlist_2);
            field = type.GetField("normalrewardlist", flag);
            app.RegisterCLRFieldGetter(field, get_normalrewardlist_3);
            app.RegisterCLRFieldSetter(field, set_normalrewardlist_3);
            field = type.GetField("needexploittime", flag);
            app.RegisterCLRFieldGetter(field, get_needexploittime_4);
            app.RegisterCLRFieldSetter(field, set_needexploittime_4);
            field = type.GetField("decexploittime", flag);
            app.RegisterCLRFieldGetter(field, get_decexploittime_5);
            app.RegisterCLRFieldSetter(field, set_decexploittime_5);


        }



        static object get_quality_0(ref object o)
        {
            return ((Excel.MineBaseConfig)o).quality;
        }
        static void set_quality_0(ref object o, object v)
        {
            ((Excel.MineBaseConfig)o).quality = (System.Int32)v;
        }
        static object get_level_1(ref object o)
        {
            return ((Excel.MineBaseConfig)o).level;
        }
        static void set_level_1(ref object o, object v)
        {
            ((Excel.MineBaseConfig)o).level = (System.Int32)v;
        }
        static object get_dailyminerewardlist_2(ref object o)
        {
            return ((Excel.MineBaseConfig)o).dailyminerewardlist;
        }
        static void set_dailyminerewardlist_2(ref object o, object v)
        {
            ((Excel.MineBaseConfig)o).dailyminerewardlist = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_normalrewardlist_3(ref object o)
        {
            return ((Excel.MineBaseConfig)o).normalrewardlist;
        }
        static void set_normalrewardlist_3(ref object o, object v)
        {
            ((Excel.MineBaseConfig)o).normalrewardlist = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_needexploittime_4(ref object o)
        {
            return ((Excel.MineBaseConfig)o).needexploittime;
        }
        static void set_needexploittime_4(ref object o, object v)
        {
            ((Excel.MineBaseConfig)o).needexploittime = (System.Int32)v;
        }
        static object get_decexploittime_5(ref object o)
        {
            return ((Excel.MineBaseConfig)o).decexploittime;
        }
        static void set_decexploittime_5(ref object o, object v)
        {
            ((Excel.MineBaseConfig)o).decexploittime = (System.Int32)v;
        }


    }
}
