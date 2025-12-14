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
    unsafe class Excel_RechargeProduct_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.RechargeProduct);

            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_0);
            app.RegisterCLRFieldSetter(field, set_id_0);
            field = type.GetField("googleproductid", flag);
            app.RegisterCLRFieldGetter(field, get_googleproductid_1);
            app.RegisterCLRFieldSetter(field, set_googleproductid_1);
            field = type.GetField("iosproductid", flag);
            app.RegisterCLRFieldGetter(field, get_iosproductid_2);
            app.RegisterCLRFieldSetter(field, set_iosproductid_2);
            field = type.GetField("hyzproductid", flag);
            app.RegisterCLRFieldGetter(field, get_hyzproductid_3);
            app.RegisterCLRFieldSetter(field, set_hyzproductid_3);
            field = type.GetField("rmb", flag);
            app.RegisterCLRFieldGetter(field, get_rmb_4);
            app.RegisterCLRFieldSetter(field, set_rmb_4);
            field = type.GetField("rechargescore", flag);
            app.RegisterCLRFieldGetter(field, get_rechargescore_5);
            app.RegisterCLRFieldSetter(field, set_rechargescore_5);


        }



        static object get_id_0(ref object o)
        {
            return ((Excel.RechargeProduct)o).id;
        }
        static void set_id_0(ref object o, object v)
        {
            ((Excel.RechargeProduct)o).id = (System.Int32)v;
        }
        static object get_googleproductid_1(ref object o)
        {
            return ((Excel.RechargeProduct)o).googleproductid;
        }
        static void set_googleproductid_1(ref object o, object v)
        {
            ((Excel.RechargeProduct)o).googleproductid = (System.String)v;
        }
        static object get_iosproductid_2(ref object o)
        {
            return ((Excel.RechargeProduct)o).iosproductid;
        }
        static void set_iosproductid_2(ref object o, object v)
        {
            ((Excel.RechargeProduct)o).iosproductid = (System.String)v;
        }
        static object get_hyzproductid_3(ref object o)
        {
            return ((Excel.RechargeProduct)o).hyzproductid;
        }
        static void set_hyzproductid_3(ref object o, object v)
        {
            ((Excel.RechargeProduct)o).hyzproductid = (System.String)v;
        }
        static object get_rmb_4(ref object o)
        {
            return ((Excel.RechargeProduct)o).rmb;
        }
        static void set_rmb_4(ref object o, object v)
        {
            ((Excel.RechargeProduct)o).rmb = (System.Int32)v;
        }
        static object get_rechargescore_5(ref object o)
        {
            return ((Excel.RechargeProduct)o).rechargescore;
        }
        static void set_rechargescore_5(ref object o, object v)
        {
            ((Excel.RechargeProduct)o).rechargescore = (System.Int32)v;
        }


    }
}
