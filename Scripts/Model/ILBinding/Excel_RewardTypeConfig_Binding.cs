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
    unsafe class Excel_RewardTypeConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.RewardTypeConfig);

            field = type.GetField("name", flag);
            app.RegisterCLRFieldGetter(field, get_name_0);
            app.RegisterCLRFieldSetter(field, set_name_0);
            field = type.GetField("icon", flag);
            app.RegisterCLRFieldGetter(field, get_icon_1);
            app.RegisterCLRFieldSetter(field, set_icon_1);
            field = type.GetField("tipid", flag);
            app.RegisterCLRFieldGetter(field, get_tipid_2);
            app.RegisterCLRFieldSetter(field, set_tipid_2);
            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_3);
            app.RegisterCLRFieldSetter(field, set_id_3);


        }



        static object get_name_0(ref object o)
        {
            return ((Excel.RewardTypeConfig)o).name;
        }
        static void set_name_0(ref object o, object v)
        {
            ((Excel.RewardTypeConfig)o).name = (System.Int32)v;
        }
        static object get_icon_1(ref object o)
        {
            return ((Excel.RewardTypeConfig)o).icon;
        }
        static void set_icon_1(ref object o, object v)
        {
            ((Excel.RewardTypeConfig)o).icon = (System.String)v;
        }
        static object get_tipid_2(ref object o)
        {
            return ((Excel.RewardTypeConfig)o).tipid;
        }
        static void set_tipid_2(ref object o, object v)
        {
            ((Excel.RewardTypeConfig)o).tipid = (System.String)v;
        }
        static object get_id_3(ref object o)
        {
            return ((Excel.RewardTypeConfig)o).id;
        }
        static void set_id_3(ref object o, object v)
        {
            ((Excel.RewardTypeConfig)o).id = (System.Int32)v;
        }


    }
}
