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
    unsafe class GPPlatform_HeishaSignOrder_Binding_Output_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(GPPlatform.HeishaSignOrder.Output);

            field = type.GetField("app_id", flag);
            app.RegisterCLRFieldGetter(field, get_app_id_0);
            app.RegisterCLRFieldSetter(field, set_app_id_0);
            field = type.GetField("product_code", flag);
            app.RegisterCLRFieldGetter(field, get_product_code_1);
            app.RegisterCLRFieldSetter(field, set_product_code_1);
            field = type.GetField("product_body", flag);
            app.RegisterCLRFieldGetter(field, get_product_body_2);
            app.RegisterCLRFieldSetter(field, set_product_body_2);
            field = type.GetField("product_detail", flag);
            app.RegisterCLRFieldGetter(field, get_product_detail_3);
            app.RegisterCLRFieldSetter(field, set_product_detail_3);
            field = type.GetField("total_amount", flag);
            app.RegisterCLRFieldGetter(field, get_total_amount_4);
            app.RegisterCLRFieldSetter(field, set_total_amount_4);
            field = type.GetField("out_trade_no", flag);
            app.RegisterCLRFieldGetter(field, get_out_trade_no_5);
            app.RegisterCLRFieldSetter(field, set_out_trade_no_5);
            field = type.GetField("notify_url", flag);
            app.RegisterCLRFieldGetter(field, get_notify_url_6);
            app.RegisterCLRFieldSetter(field, set_notify_url_6);
            field = type.GetField("uid", flag);
            app.RegisterCLRFieldGetter(field, get_uid_7);
            app.RegisterCLRFieldSetter(field, set_uid_7);
            field = type.GetField("time_start", flag);
            app.RegisterCLRFieldGetter(field, get_time_start_8);
            app.RegisterCLRFieldSetter(field, set_time_start_8);
            field = type.GetField("time_expire", flag);
            app.RegisterCLRFieldGetter(field, get_time_expire_9);
            app.RegisterCLRFieldSetter(field, set_time_expire_9);
            field = type.GetField("sign", flag);
            app.RegisterCLRFieldGetter(field, get_sign_10);
            app.RegisterCLRFieldSetter(field, set_sign_10);
            field = type.GetField("buyNum", flag);
            app.RegisterCLRFieldGetter(field, get_buyNum_11);
            app.RegisterCLRFieldSetter(field, set_buyNum_11);


        }



        static object get_app_id_0(ref object o)
        {
            return ((GPPlatform.HeishaSignOrder.Output)o).app_id;
        }
        static void set_app_id_0(ref object o, object v)
        {
            ((GPPlatform.HeishaSignOrder.Output)o).app_id = (System.String)v;
        }
        static object get_product_code_1(ref object o)
        {
            return ((GPPlatform.HeishaSignOrder.Output)o).product_code;
        }
        static void set_product_code_1(ref object o, object v)
        {
            ((GPPlatform.HeishaSignOrder.Output)o).product_code = (System.String)v;
        }
        static object get_product_body_2(ref object o)
        {
            return ((GPPlatform.HeishaSignOrder.Output)o).product_body;
        }
        static void set_product_body_2(ref object o, object v)
        {
            ((GPPlatform.HeishaSignOrder.Output)o).product_body = (System.String)v;
        }
        static object get_product_detail_3(ref object o)
        {
            return ((GPPlatform.HeishaSignOrder.Output)o).product_detail;
        }
        static void set_product_detail_3(ref object o, object v)
        {
            ((GPPlatform.HeishaSignOrder.Output)o).product_detail = (System.String)v;
        }
        static object get_total_amount_4(ref object o)
        {
            return ((GPPlatform.HeishaSignOrder.Output)o).total_amount;
        }
        static void set_total_amount_4(ref object o, object v)
        {
            ((GPPlatform.HeishaSignOrder.Output)o).total_amount = (System.String)v;
        }
        static object get_out_trade_no_5(ref object o)
        {
            return ((GPPlatform.HeishaSignOrder.Output)o).out_trade_no;
        }
        static void set_out_trade_no_5(ref object o, object v)
        {
            ((GPPlatform.HeishaSignOrder.Output)o).out_trade_no = (System.String)v;
        }
        static object get_notify_url_6(ref object o)
        {
            return ((GPPlatform.HeishaSignOrder.Output)o).notify_url;
        }
        static void set_notify_url_6(ref object o, object v)
        {
            ((GPPlatform.HeishaSignOrder.Output)o).notify_url = (System.String)v;
        }
        static object get_uid_7(ref object o)
        {
            return ((GPPlatform.HeishaSignOrder.Output)o).uid;
        }
        static void set_uid_7(ref object o, object v)
        {
            ((GPPlatform.HeishaSignOrder.Output)o).uid = (System.String)v;
        }
        static object get_time_start_8(ref object o)
        {
            return ((GPPlatform.HeishaSignOrder.Output)o).time_start;
        }
        static void set_time_start_8(ref object o, object v)
        {
            ((GPPlatform.HeishaSignOrder.Output)o).time_start = (System.String)v;
        }
        static object get_time_expire_9(ref object o)
        {
            return ((GPPlatform.HeishaSignOrder.Output)o).time_expire;
        }
        static void set_time_expire_9(ref object o, object v)
        {
            ((GPPlatform.HeishaSignOrder.Output)o).time_expire = (System.String)v;
        }
        static object get_sign_10(ref object o)
        {
            return ((GPPlatform.HeishaSignOrder.Output)o).sign;
        }
        static void set_sign_10(ref object o, object v)
        {
            ((GPPlatform.HeishaSignOrder.Output)o).sign = (System.String)v;
        }
        static object get_buyNum_11(ref object o)
        {
            return ((GPPlatform.HeishaSignOrder.Output)o).buyNum;
        }
        static void set_buyNum_11(ref object o, object v)
        {
            ((GPPlatform.HeishaSignOrder.Output)o).buyNum = (System.Int32)v;
        }


    }
}
