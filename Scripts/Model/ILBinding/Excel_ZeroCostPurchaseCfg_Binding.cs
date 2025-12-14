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
    unsafe class Excel_ZeroCostPurchaseCfg_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.ZeroCostPurchaseCfg);

            field = type.GetField("instantreward", flag);
            app.RegisterCLRFieldGetter(field, get_instantreward_0);
            app.RegisterCLRFieldSetter(field, set_instantreward_0);
            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_1);
            app.RegisterCLRFieldSetter(field, set_id_1);
            field = type.GetField("delayreward", flag);
            app.RegisterCLRFieldGetter(field, get_delayreward_2);
            app.RegisterCLRFieldSetter(field, set_delayreward_2);
            field = type.GetField("consume", flag);
            app.RegisterCLRFieldGetter(field, get_consume_3);
            app.RegisterCLRFieldSetter(field, set_consume_3);


        }



        static object get_instantreward_0(ref object o)
        {
            return ((Excel.ZeroCostPurchaseCfg)o).instantreward;
        }
        static void set_instantreward_0(ref object o, object v)
        {
            ((Excel.ZeroCostPurchaseCfg)o).instantreward = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_id_1(ref object o)
        {
            return ((Excel.ZeroCostPurchaseCfg)o).id;
        }
        static void set_id_1(ref object o, object v)
        {
            ((Excel.ZeroCostPurchaseCfg)o).id = (System.Int32)v;
        }
        static object get_delayreward_2(ref object o)
        {
            return ((Excel.ZeroCostPurchaseCfg)o).delayreward;
        }
        static void set_delayreward_2(ref object o, object v)
        {
            ((Excel.ZeroCostPurchaseCfg)o).delayreward = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_consume_3(ref object o)
        {
            return ((Excel.ZeroCostPurchaseCfg)o).consume;
        }
        static void set_consume_3(ref object o, object v)
        {
            ((Excel.ZeroCostPurchaseCfg)o).consume = (System.Collections.Generic.List<System.Int32>)v;
        }


    }
}
