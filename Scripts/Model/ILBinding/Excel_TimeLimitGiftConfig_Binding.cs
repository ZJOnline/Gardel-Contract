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
    unsafe class Excel_TimeLimitGiftConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.TimeLimitGiftConfig);

            field = type.GetField("name", flag);
            app.RegisterCLRFieldGetter(field, get_name_0);
            app.RegisterCLRFieldSetter(field, set_name_0);
            field = type.GetField("desc", flag);
            app.RegisterCLRFieldGetter(field, get_desc_1);
            app.RegisterCLRFieldSetter(field, set_desc_1);
            field = type.GetField("price", flag);
            app.RegisterCLRFieldGetter(field, get_price_2);
            app.RegisterCLRFieldSetter(field, set_price_2);
            field = type.GetField("discount", flag);
            app.RegisterCLRFieldGetter(field, get_discount_3);
            app.RegisterCLRFieldSetter(field, set_discount_3);
            field = type.GetField("rate", flag);
            app.RegisterCLRFieldGetter(field, get_rate_4);
            app.RegisterCLRFieldSetter(field, set_rate_4);
            field = type.GetField("reward", flag);
            app.RegisterCLRFieldGetter(field, get_reward_5);
            app.RegisterCLRFieldSetter(field, set_reward_5);
            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_6);
            app.RegisterCLRFieldSetter(field, set_id_6);
            field = type.GetField("type", flag);
            app.RegisterCLRFieldGetter(field, get_type_7);
            app.RegisterCLRFieldSetter(field, set_type_7);


        }



        static object get_name_0(ref object o)
        {
            return ((Excel.TimeLimitGiftConfig)o).name;
        }
        static void set_name_0(ref object o, object v)
        {
            ((Excel.TimeLimitGiftConfig)o).name = (System.Int32)v;
        }
        static object get_desc_1(ref object o)
        {
            return ((Excel.TimeLimitGiftConfig)o).desc;
        }
        static void set_desc_1(ref object o, object v)
        {
            ((Excel.TimeLimitGiftConfig)o).desc = (System.Int32)v;
        }
        static object get_price_2(ref object o)
        {
            return ((Excel.TimeLimitGiftConfig)o).price;
        }
        static void set_price_2(ref object o, object v)
        {
            ((Excel.TimeLimitGiftConfig)o).price = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_discount_3(ref object o)
        {
            return ((Excel.TimeLimitGiftConfig)o).discount;
        }
        static void set_discount_3(ref object o, object v)
        {
            ((Excel.TimeLimitGiftConfig)o).discount = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_rate_4(ref object o)
        {
            return ((Excel.TimeLimitGiftConfig)o).rate;
        }
        static void set_rate_4(ref object o, object v)
        {
            ((Excel.TimeLimitGiftConfig)o).rate = (System.Int32)v;
        }
        static object get_reward_5(ref object o)
        {
            return ((Excel.TimeLimitGiftConfig)o).reward;
        }
        static void set_reward_5(ref object o, object v)
        {
            ((Excel.TimeLimitGiftConfig)o).reward = (System.Int32)v;
        }
        static object get_id_6(ref object o)
        {
            return ((Excel.TimeLimitGiftConfig)o).id;
        }
        static void set_id_6(ref object o, object v)
        {
            ((Excel.TimeLimitGiftConfig)o).id = (System.Int32)v;
        }
        static object get_type_7(ref object o)
        {
            return ((Excel.TimeLimitGiftConfig)o).type;
        }
        static void set_type_7(ref object o, object v)
        {
            ((Excel.TimeLimitGiftConfig)o).type = (System.Int32)v;
        }


    }
}
