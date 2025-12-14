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
    unsafe class Excel_DemonDescendsConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.DemonDescendsConfig);

            field = type.GetField("rankingneedminscore", flag);
            app.RegisterCLRFieldGetter(field, get_rankingneedminscore_0);
            app.RegisterCLRFieldSetter(field, set_rankingneedminscore_0);
            field = type.GetField("drawuseitem", flag);
            app.RegisterCLRFieldGetter(field, get_drawuseitem_1);
            app.RegisterCLRFieldSetter(field, set_drawuseitem_1);
            field = type.GetField("rechargerewardneedcoupon", flag);
            app.RegisterCLRFieldGetter(field, get_rechargerewardneedcoupon_2);
            app.RegisterCLRFieldSetter(field, set_rechargerewardneedcoupon_2);
            field = type.GetField("eachrechargerewards", flag);
            app.RegisterCLRFieldGetter(field, get_eachrechargerewards_3);
            app.RegisterCLRFieldSetter(field, set_eachrechargerewards_3);
            field = type.GetField("price", flag);
            app.RegisterCLRFieldGetter(field, get_price_4);
            app.RegisterCLRFieldSetter(field, set_price_4);
            field = type.GetField("buyupperlimit", flag);
            app.RegisterCLRFieldGetter(field, get_buyupperlimit_5);
            app.RegisterCLRFieldSetter(field, set_buyupperlimit_5);
            field = type.GetField("dailymission", flag);
            app.RegisterCLRFieldGetter(field, get_dailymission_6);
            app.RegisterCLRFieldSetter(field, set_dailymission_6);


        }



        static object get_rankingneedminscore_0(ref object o)
        {
            return ((Excel.DemonDescendsConfig)o).rankingneedminscore;
        }
        static void set_rankingneedminscore_0(ref object o, object v)
        {
            ((Excel.DemonDescendsConfig)o).rankingneedminscore = (System.Int32)v;
        }
        static object get_drawuseitem_1(ref object o)
        {
            return ((Excel.DemonDescendsConfig)o).drawuseitem;
        }
        static void set_drawuseitem_1(ref object o, object v)
        {
            ((Excel.DemonDescendsConfig)o).drawuseitem = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_rechargerewardneedcoupon_2(ref object o)
        {
            return ((Excel.DemonDescendsConfig)o).rechargerewardneedcoupon;
        }
        static void set_rechargerewardneedcoupon_2(ref object o, object v)
        {
            ((Excel.DemonDescendsConfig)o).rechargerewardneedcoupon = (System.Int32)v;
        }
        static object get_eachrechargerewards_3(ref object o)
        {
            return ((Excel.DemonDescendsConfig)o).eachrechargerewards;
        }
        static void set_eachrechargerewards_3(ref object o, object v)
        {
            ((Excel.DemonDescendsConfig)o).eachrechargerewards = (System.Int32)v;
        }
        static object get_price_4(ref object o)
        {
            return ((Excel.DemonDescendsConfig)o).price;
        }
        static void set_price_4(ref object o, object v)
        {
            ((Excel.DemonDescendsConfig)o).price = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_buyupperlimit_5(ref object o)
        {
            return ((Excel.DemonDescendsConfig)o).buyupperlimit;
        }
        static void set_buyupperlimit_5(ref object o, object v)
        {
            ((Excel.DemonDescendsConfig)o).buyupperlimit = (System.Int32)v;
        }
        static object get_dailymission_6(ref object o)
        {
            return ((Excel.DemonDescendsConfig)o).dailymission;
        }
        static void set_dailymission_6(ref object o, object v)
        {
            ((Excel.DemonDescendsConfig)o).dailymission = (System.Collections.Generic.List<System.Int32>)v;
        }


    }
}
