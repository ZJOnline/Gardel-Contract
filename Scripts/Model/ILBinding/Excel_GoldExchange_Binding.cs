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
    unsafe class Excel_GoldExchange_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.GoldExchange);

            field = type.GetField("multiplenumber", flag);
            app.RegisterCLRFieldGetter(field, get_multiplenumber_0);
            app.RegisterCLRFieldSetter(field, set_multiplenumber_0);
            field = type.GetField("vipaddtion", flag);
            app.RegisterCLRFieldGetter(field, get_vipaddtion_1);
            app.RegisterCLRFieldSetter(field, set_vipaddtion_1);
            field = type.GetField("exchangetimes", flag);
            app.RegisterCLRFieldGetter(field, get_exchangetimes_2);
            app.RegisterCLRFieldSetter(field, set_exchangetimes_2);
            field = type.GetField("time", flag);
            app.RegisterCLRFieldGetter(field, get_time_3);
            app.RegisterCLRFieldSetter(field, set_time_3);
            field = type.GetField("exneeddiamond", flag);
            app.RegisterCLRFieldGetter(field, get_exneeddiamond_4);
            app.RegisterCLRFieldSetter(field, set_exneeddiamond_4);
            field = type.GetField("multipleexneeddiamond", flag);
            app.RegisterCLRFieldGetter(field, get_multipleexneeddiamond_5);
            app.RegisterCLRFieldSetter(field, set_multipleexneeddiamond_5);


        }



        static object get_multiplenumber_0(ref object o)
        {
            return ((Excel.GoldExchange)o).multiplenumber;
        }
        static void set_multiplenumber_0(ref object o, object v)
        {
            ((Excel.GoldExchange)o).multiplenumber = (System.Int32)v;
        }
        static object get_vipaddtion_1(ref object o)
        {
            return ((Excel.GoldExchange)o).vipaddtion;
        }
        static void set_vipaddtion_1(ref object o, object v)
        {
            ((Excel.GoldExchange)o).vipaddtion = (System.Boolean)v;
        }
        static object get_exchangetimes_2(ref object o)
        {
            return ((Excel.GoldExchange)o).exchangetimes;
        }
        static void set_exchangetimes_2(ref object o, object v)
        {
            ((Excel.GoldExchange)o).exchangetimes = (System.Int32)v;
        }
        static object get_time_3(ref object o)
        {
            return ((Excel.GoldExchange)o).time;
        }
        static void set_time_3(ref object o, object v)
        {
            ((Excel.GoldExchange)o).time = (System.Int32)v;
        }
        static object get_exneeddiamond_4(ref object o)
        {
            return ((Excel.GoldExchange)o).exneeddiamond;
        }
        static void set_exneeddiamond_4(ref object o, object v)
        {
            ((Excel.GoldExchange)o).exneeddiamond = (System.Int32)v;
        }
        static object get_multipleexneeddiamond_5(ref object o)
        {
            return ((Excel.GoldExchange)o).multipleexneeddiamond;
        }
        static void set_multipleexneeddiamond_5(ref object o, object v)
        {
            ((Excel.GoldExchange)o).multipleexneeddiamond = (System.Int32)v;
        }


    }
}
