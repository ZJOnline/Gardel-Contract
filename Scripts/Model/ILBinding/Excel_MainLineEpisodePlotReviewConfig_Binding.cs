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
    unsafe class Excel_MainLineEpisodePlotReviewConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.MainLineEpisodePlotReviewConfig);

            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_0);
            app.RegisterCLRFieldSetter(field, set_id_0);
            field = type.GetField("nextid", flag);
            app.RegisterCLRFieldGetter(field, get_nextid_1);
            app.RegisterCLRFieldSetter(field, set_nextid_1);
            field = type.GetField("branchlist", flag);
            app.RegisterCLRFieldGetter(field, get_branchlist_2);
            app.RegisterCLRFieldSetter(field, set_branchlist_2);
            field = type.GetField("plotid", flag);
            app.RegisterCLRFieldGetter(field, get_plotid_3);
            app.RegisterCLRFieldSetter(field, set_plotid_3);
            field = type.GetField("sayname", flag);
            app.RegisterCLRFieldGetter(field, get_sayname_4);
            app.RegisterCLRFieldSetter(field, set_sayname_4);
            field = type.GetField("descid", flag);
            app.RegisterCLRFieldGetter(field, get_descid_5);
            app.RegisterCLRFieldSetter(field, set_descid_5);


        }



        static object get_id_0(ref object o)
        {
            return ((Excel.MainLineEpisodePlotReviewConfig)o).id;
        }
        static void set_id_0(ref object o, object v)
        {
            ((Excel.MainLineEpisodePlotReviewConfig)o).id = (System.Int32)v;
        }
        static object get_nextid_1(ref object o)
        {
            return ((Excel.MainLineEpisodePlotReviewConfig)o).nextid;
        }
        static void set_nextid_1(ref object o, object v)
        {
            ((Excel.MainLineEpisodePlotReviewConfig)o).nextid = (System.Int32)v;
        }
        static object get_branchlist_2(ref object o)
        {
            return ((Excel.MainLineEpisodePlotReviewConfig)o).branchlist;
        }
        static void set_branchlist_2(ref object o, object v)
        {
            ((Excel.MainLineEpisodePlotReviewConfig)o).branchlist = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_plotid_3(ref object o)
        {
            return ((Excel.MainLineEpisodePlotReviewConfig)o).plotid;
        }
        static void set_plotid_3(ref object o, object v)
        {
            ((Excel.MainLineEpisodePlotReviewConfig)o).plotid = (System.Int32)v;
        }
        static object get_sayname_4(ref object o)
        {
            return ((Excel.MainLineEpisodePlotReviewConfig)o).sayname;
        }
        static void set_sayname_4(ref object o, object v)
        {
            ((Excel.MainLineEpisodePlotReviewConfig)o).sayname = (System.Int32)v;
        }
        static object get_descid_5(ref object o)
        {
            return ((Excel.MainLineEpisodePlotReviewConfig)o).descid;
        }
        static void set_descid_5(ref object o, object v)
        {
            ((Excel.MainLineEpisodePlotReviewConfig)o).descid = (System.Int32)v;
        }


    }
}
