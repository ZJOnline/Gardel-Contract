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
    unsafe class GPPlatform_OppoSignOrder_Binding_OutPut_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(GPPlatform.OppoSignOrder.OutPut);

            field = type.GetField("amount", flag);
            app.RegisterCLRFieldGetter(field, get_amount_0);
            app.RegisterCLRFieldSetter(field, set_amount_0);
            field = type.GetField("productName", flag);
            app.RegisterCLRFieldGetter(field, get_productName_1);
            app.RegisterCLRFieldSetter(field, set_productName_1);
            field = type.GetField("productDesc", flag);
            app.RegisterCLRFieldGetter(field, get_productDesc_2);
            app.RegisterCLRFieldSetter(field, set_productDesc_2);
            field = type.GetField("notifyUrl", flag);
            app.RegisterCLRFieldGetter(field, get_notifyUrl_3);
            app.RegisterCLRFieldSetter(field, set_notifyUrl_3);


        }



        static object get_amount_0(ref object o)
        {
            return ((GPPlatform.OppoSignOrder.OutPut)o).amount;
        }
        static void set_amount_0(ref object o, object v)
        {
            ((GPPlatform.OppoSignOrder.OutPut)o).amount = (System.Int32)v;
        }
        static object get_productName_1(ref object o)
        {
            return ((GPPlatform.OppoSignOrder.OutPut)o).productName;
        }
        static void set_productName_1(ref object o, object v)
        {
            ((GPPlatform.OppoSignOrder.OutPut)o).productName = (System.String)v;
        }
        static object get_productDesc_2(ref object o)
        {
            return ((GPPlatform.OppoSignOrder.OutPut)o).productDesc;
        }
        static void set_productDesc_2(ref object o, object v)
        {
            ((GPPlatform.OppoSignOrder.OutPut)o).productDesc = (System.String)v;
        }
        static object get_notifyUrl_3(ref object o)
        {
            return ((GPPlatform.OppoSignOrder.OutPut)o).notifyUrl;
        }
        static void set_notifyUrl_3(ref object o, object v)
        {
            ((GPPlatform.OppoSignOrder.OutPut)o).notifyUrl = (System.String)v;
        }


    }
}
