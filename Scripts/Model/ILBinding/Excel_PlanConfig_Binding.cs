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
    unsafe class Excel_PlanConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.PlanConfig);

            field = type.GetField("name", flag);
            app.RegisterCLRFieldGetter(field, get_name_0);
            app.RegisterCLRFieldSetter(field, set_name_0);
            field = type.GetField("desc", flag);
            app.RegisterCLRFieldGetter(field, get_desc_1);
            app.RegisterCLRFieldSetter(field, set_desc_1);
            field = type.GetField("type", flag);
            app.RegisterCLRFieldGetter(field, get_type_2);
            app.RegisterCLRFieldSetter(field, set_type_2);
            field = type.GetField("showtime", flag);
            app.RegisterCLRFieldGetter(field, get_showtime_3);
            app.RegisterCLRFieldSetter(field, set_showtime_3);
            field = type.GetField("features", flag);
            app.RegisterCLRFieldGetter(field, get_features_4);
            app.RegisterCLRFieldSetter(field, set_features_4);
            field = type.GetField("subtype", flag);
            app.RegisterCLRFieldGetter(field, get_subtype_5);
            app.RegisterCLRFieldSetter(field, set_subtype_5);


        }



        static object get_name_0(ref object o)
        {
            return ((Excel.PlanConfig)o).name;
        }
        static void set_name_0(ref object o, object v)
        {
            ((Excel.PlanConfig)o).name = (System.Int32)v;
        }
        static object get_desc_1(ref object o)
        {
            return ((Excel.PlanConfig)o).desc;
        }
        static void set_desc_1(ref object o, object v)
        {
            ((Excel.PlanConfig)o).desc = (System.Int32)v;
        }
        static object get_type_2(ref object o)
        {
            return ((Excel.PlanConfig)o).type;
        }
        static void set_type_2(ref object o, object v)
        {
            ((Excel.PlanConfig)o).type = (System.Int32)v;
        }
        static object get_showtime_3(ref object o)
        {
            return ((Excel.PlanConfig)o).showtime;
        }
        static void set_showtime_3(ref object o, object v)
        {
            ((Excel.PlanConfig)o).showtime = (System.String)v;
        }
        static object get_features_4(ref object o)
        {
            return ((Excel.PlanConfig)o).features;
        }
        static void set_features_4(ref object o, object v)
        {
            ((Excel.PlanConfig)o).features = (System.Int32)v;
        }
        static object get_subtype_5(ref object o)
        {
            return ((Excel.PlanConfig)o).subtype;
        }
        static void set_subtype_5(ref object o, object v)
        {
            ((Excel.PlanConfig)o).subtype = (System.Int32)v;
        }


    }
}
