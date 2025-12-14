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
    unsafe class Excel_MistScheduleConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.MistScheduleConfig);

            field = type.GetField("name", flag);
            app.RegisterCLRFieldGetter(field, get_name_0);
            app.RegisterCLRFieldSetter(field, set_name_0);
            field = type.GetField("desc", flag);
            app.RegisterCLRFieldGetter(field, get_desc_1);
            app.RegisterCLRFieldSetter(field, set_desc_1);
            field = type.GetField("rewards", flag);
            app.RegisterCLRFieldGetter(field, get_rewards_2);
            app.RegisterCLRFieldSetter(field, set_rewards_2);
            field = type.GetField("showinminimapwhenclosing", flag);
            app.RegisterCLRFieldGetter(field, get_showinminimapwhenclosing_3);
            app.RegisterCLRFieldSetter(field, set_showinminimapwhenclosing_3);
            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_4);
            app.RegisterCLRFieldSetter(field, set_id_4);


        }



        static object get_name_0(ref object o)
        {
            return ((Excel.MistScheduleConfig)o).name;
        }
        static void set_name_0(ref object o, object v)
        {
            ((Excel.MistScheduleConfig)o).name = (System.Int32)v;
        }
        static object get_desc_1(ref object o)
        {
            return ((Excel.MistScheduleConfig)o).desc;
        }
        static void set_desc_1(ref object o, object v)
        {
            ((Excel.MistScheduleConfig)o).desc = (System.Int32)v;
        }
        static object get_rewards_2(ref object o)
        {
            return ((Excel.MistScheduleConfig)o).rewards;
        }
        static void set_rewards_2(ref object o, object v)
        {
            ((Excel.MistScheduleConfig)o).rewards = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_showinminimapwhenclosing_3(ref object o)
        {
            return ((Excel.MistScheduleConfig)o).showinminimapwhenclosing;
        }
        static void set_showinminimapwhenclosing_3(ref object o, object v)
        {
            ((Excel.MistScheduleConfig)o).showinminimapwhenclosing = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_id_4(ref object o)
        {
            return ((Excel.MistScheduleConfig)o).id;
        }
        static void set_id_4(ref object o, object v)
        {
            ((Excel.MistScheduleConfig)o).id = (System.Int32)v;
        }


    }
}
