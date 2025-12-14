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
    unsafe class GPPlatform_VivoSignOrder_Binding_Output_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(GPPlatform.VivoSignOrder.Output);

            field = type.GetField("appId", flag);
            app.RegisterCLRFieldGetter(field, get_appId_0);
            app.RegisterCLRFieldSetter(field, set_appId_0);
            field = type.GetField("cpOrderNumber", flag);
            app.RegisterCLRFieldGetter(field, get_cpOrderNumber_1);
            app.RegisterCLRFieldSetter(field, set_cpOrderNumber_1);
            field = type.GetField("productName", flag);
            app.RegisterCLRFieldGetter(field, get_productName_2);
            app.RegisterCLRFieldSetter(field, set_productName_2);
            field = type.GetField("productDesc", flag);
            app.RegisterCLRFieldGetter(field, get_productDesc_3);
            app.RegisterCLRFieldSetter(field, set_productDesc_3);
            field = type.GetField("orderAmount", flag);
            app.RegisterCLRFieldGetter(field, get_orderAmount_4);
            app.RegisterCLRFieldSetter(field, set_orderAmount_4);
            field = type.GetField("notifyUrl", flag);
            app.RegisterCLRFieldGetter(field, get_notifyUrl_5);
            app.RegisterCLRFieldSetter(field, set_notifyUrl_5);
            field = type.GetField("signature", flag);
            app.RegisterCLRFieldGetter(field, get_signature_6);
            app.RegisterCLRFieldSetter(field, set_signature_6);


        }



        static object get_appId_0(ref object o)
        {
            return ((GPPlatform.VivoSignOrder.Output)o).appId;
        }
        static void set_appId_0(ref object o, object v)
        {
            ((GPPlatform.VivoSignOrder.Output)o).appId = (System.String)v;
        }
        static object get_cpOrderNumber_1(ref object o)
        {
            return ((GPPlatform.VivoSignOrder.Output)o).cpOrderNumber;
        }
        static void set_cpOrderNumber_1(ref object o, object v)
        {
            ((GPPlatform.VivoSignOrder.Output)o).cpOrderNumber = (System.String)v;
        }
        static object get_productName_2(ref object o)
        {
            return ((GPPlatform.VivoSignOrder.Output)o).productName;
        }
        static void set_productName_2(ref object o, object v)
        {
            ((GPPlatform.VivoSignOrder.Output)o).productName = (System.String)v;
        }
        static object get_productDesc_3(ref object o)
        {
            return ((GPPlatform.VivoSignOrder.Output)o).productDesc;
        }
        static void set_productDesc_3(ref object o, object v)
        {
            ((GPPlatform.VivoSignOrder.Output)o).productDesc = (System.String)v;
        }
        static object get_orderAmount_4(ref object o)
        {
            return ((GPPlatform.VivoSignOrder.Output)o).orderAmount;
        }
        static void set_orderAmount_4(ref object o, object v)
        {
            ((GPPlatform.VivoSignOrder.Output)o).orderAmount = (System.String)v;
        }
        static object get_notifyUrl_5(ref object o)
        {
            return ((GPPlatform.VivoSignOrder.Output)o).notifyUrl;
        }
        static void set_notifyUrl_5(ref object o, object v)
        {
            ((GPPlatform.VivoSignOrder.Output)o).notifyUrl = (System.String)v;
        }
        static object get_signature_6(ref object o)
        {
            return ((GPPlatform.VivoSignOrder.Output)o).signature;
        }
        static void set_signature_6(ref object o, object v)
        {
            ((GPPlatform.VivoSignOrder.Output)o).signature = (System.String)v;
        }


    }
}
