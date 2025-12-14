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
    unsafe class Excel_Gift_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.Gift);

            field = type.GetField("type", flag);
            app.RegisterCLRFieldGetter(field, get_type_0);
            app.RegisterCLRFieldSetter(field, set_type_0);
            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_1);
            app.RegisterCLRFieldSetter(field, set_id_1);
            field = type.GetField("vipexp", flag);
            app.RegisterCLRFieldGetter(field, get_vipexp_2);
            app.RegisterCLRFieldSetter(field, set_vipexp_2);
            field = type.GetField("consume", flag);
            app.RegisterCLRFieldGetter(field, get_consume_3);
            app.RegisterCLRFieldSetter(field, set_consume_3);
            field = type.GetField("reward", flag);
            app.RegisterCLRFieldGetter(field, get_reward_4);
            app.RegisterCLRFieldSetter(field, set_reward_4);
            field = type.GetField("limit", flag);
            app.RegisterCLRFieldGetter(field, get_limit_5);
            app.RegisterCLRFieldSetter(field, set_limit_5);


        }



        static object get_type_0(ref object o)
        {
            return ((Excel.Gift)o).type;
        }
        static void set_type_0(ref object o, object v)
        {
            ((Excel.Gift)o).type = (System.Int32)v;
        }
        static object get_id_1(ref object o)
        {
            return ((Excel.Gift)o).id;
        }
        static void set_id_1(ref object o, object v)
        {
            ((Excel.Gift)o).id = (System.Int32)v;
        }
        static object get_vipexp_2(ref object o)
        {
            return ((Excel.Gift)o).vipexp;
        }
        static void set_vipexp_2(ref object o, object v)
        {
            ((Excel.Gift)o).vipexp = (System.Int32)v;
        }
        static object get_consume_3(ref object o)
        {
            return ((Excel.Gift)o).consume;
        }
        static void set_consume_3(ref object o, object v)
        {
            ((Excel.Gift)o).consume = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_reward_4(ref object o)
        {
            return ((Excel.Gift)o).reward;
        }
        static void set_reward_4(ref object o, object v)
        {
            ((Excel.Gift)o).reward = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_limit_5(ref object o)
        {
            return ((Excel.Gift)o).limit;
        }
        static void set_limit_5(ref object o, object v)
        {
            ((Excel.Gift)o).limit = (System.Int32)v;
        }


    }
}
