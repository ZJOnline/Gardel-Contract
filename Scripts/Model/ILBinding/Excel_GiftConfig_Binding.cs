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
    unsafe class Excel_GiftConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.GiftConfig);

            field = type.GetField("desc", flag);
            app.RegisterCLRFieldGetter(field, get_desc_0);
            app.RegisterCLRFieldSetter(field, set_desc_0);
            field = type.GetField("icon", flag);
            app.RegisterCLRFieldGetter(field, get_icon_1);
            app.RegisterCLRFieldSetter(field, set_icon_1);
            field = type.GetField("endtime", flag);
            app.RegisterCLRFieldGetter(field, get_endtime_2);
            app.RegisterCLRFieldSetter(field, set_endtime_2);
            field = type.GetField("name", flag);
            app.RegisterCLRFieldGetter(field, get_name_3);
            app.RegisterCLRFieldSetter(field, set_name_3);
            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_4);
            app.RegisterCLRFieldSetter(field, set_id_4);


        }



        static object get_desc_0(ref object o)
        {
            return ((Excel.GiftConfig)o).desc;
        }
        static void set_desc_0(ref object o, object v)
        {
            ((Excel.GiftConfig)o).desc = (System.Int32)v;
        }
        static object get_icon_1(ref object o)
        {
            return ((Excel.GiftConfig)o).icon;
        }
        static void set_icon_1(ref object o, object v)
        {
            ((Excel.GiftConfig)o).icon = (System.String)v;
        }
        static object get_endtime_2(ref object o)
        {
            return ((Excel.GiftConfig)o).endtime;
        }
        static void set_endtime_2(ref object o, object v)
        {
            ((Excel.GiftConfig)o).endtime = (System.Int32)v;
        }
        static object get_name_3(ref object o)
        {
            return ((Excel.GiftConfig)o).name;
        }
        static void set_name_3(ref object o, object v)
        {
            ((Excel.GiftConfig)o).name = (System.Int32)v;
        }
        static object get_id_4(ref object o)
        {
            return ((Excel.GiftConfig)o).id;
        }
        static void set_id_4(ref object o, object v)
        {
            ((Excel.GiftConfig)o).id = (System.Int32)v;
        }


    }
}
