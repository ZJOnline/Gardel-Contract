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
    unsafe class GPPlatform_BilibiliSignOrder_Binding_BilibiliPayParameter_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(GPPlatform.BilibiliSignOrder.BilibiliPayParameter);

            field = type.GetField("uid", flag);
            app.RegisterCLRFieldGetter(field, get_uid_0);
            app.RegisterCLRFieldSetter(field, set_uid_0);
            field = type.GetField("username", flag);
            app.RegisterCLRFieldGetter(field, get_username_1);
            app.RegisterCLRFieldSetter(field, set_username_1);
            field = type.GetField("role", flag);
            app.RegisterCLRFieldGetter(field, get_role_2);
            app.RegisterCLRFieldSetter(field, set_role_2);
            field = type.GetField("serverId", flag);
            app.RegisterCLRFieldGetter(field, get_serverId_3);
            app.RegisterCLRFieldSetter(field, set_serverId_3);
            field = type.GetField("total_fee", flag);
            app.RegisterCLRFieldGetter(field, get_total_fee_4);
            app.RegisterCLRFieldSetter(field, set_total_fee_4);
            field = type.GetField("game_money", flag);
            app.RegisterCLRFieldGetter(field, get_game_money_5);
            app.RegisterCLRFieldSetter(field, set_game_money_5);
            field = type.GetField("out_trade_no", flag);
            app.RegisterCLRFieldGetter(field, get_out_trade_no_6);
            app.RegisterCLRFieldSetter(field, set_out_trade_no_6);
            field = type.GetField("subject", flag);
            app.RegisterCLRFieldGetter(field, get_subject_7);
            app.RegisterCLRFieldSetter(field, set_subject_7);
            field = type.GetField("body", flag);
            app.RegisterCLRFieldGetter(field, get_body_8);
            app.RegisterCLRFieldSetter(field, set_body_8);
            field = type.GetField("extension_info", flag);
            app.RegisterCLRFieldGetter(field, get_extension_info_9);
            app.RegisterCLRFieldSetter(field, set_extension_info_9);
            field = type.GetField("notify_url", flag);
            app.RegisterCLRFieldGetter(field, get_notify_url_10);
            app.RegisterCLRFieldSetter(field, set_notify_url_10);
            field = type.GetField("order_sign", flag);
            app.RegisterCLRFieldGetter(field, get_order_sign_11);
            app.RegisterCLRFieldSetter(field, set_order_sign_11);


        }



        static object get_uid_0(ref object o)
        {
            return ((GPPlatform.BilibiliSignOrder.BilibiliPayParameter)o).uid;
        }
        static void set_uid_0(ref object o, object v)
        {
            ((GPPlatform.BilibiliSignOrder.BilibiliPayParameter)o).uid = (System.String)v;
        }
        static object get_username_1(ref object o)
        {
            return ((GPPlatform.BilibiliSignOrder.BilibiliPayParameter)o).username;
        }
        static void set_username_1(ref object o, object v)
        {
            ((GPPlatform.BilibiliSignOrder.BilibiliPayParameter)o).username = (System.String)v;
        }
        static object get_role_2(ref object o)
        {
            return ((GPPlatform.BilibiliSignOrder.BilibiliPayParameter)o).role;
        }
        static void set_role_2(ref object o, object v)
        {
            ((GPPlatform.BilibiliSignOrder.BilibiliPayParameter)o).role = (System.String)v;
        }
        static object get_serverId_3(ref object o)
        {
            return ((GPPlatform.BilibiliSignOrder.BilibiliPayParameter)o).serverId;
        }
        static void set_serverId_3(ref object o, object v)
        {
            ((GPPlatform.BilibiliSignOrder.BilibiliPayParameter)o).serverId = (System.String)v;
        }
        static object get_total_fee_4(ref object o)
        {
            return ((GPPlatform.BilibiliSignOrder.BilibiliPayParameter)o).total_fee;
        }
        static void set_total_fee_4(ref object o, object v)
        {
            ((GPPlatform.BilibiliSignOrder.BilibiliPayParameter)o).total_fee = (System.Int32)v;
        }
        static object get_game_money_5(ref object o)
        {
            return ((GPPlatform.BilibiliSignOrder.BilibiliPayParameter)o).game_money;
        }
        static void set_game_money_5(ref object o, object v)
        {
            ((GPPlatform.BilibiliSignOrder.BilibiliPayParameter)o).game_money = (System.Int32)v;
        }
        static object get_out_trade_no_6(ref object o)
        {
            return ((GPPlatform.BilibiliSignOrder.BilibiliPayParameter)o).out_trade_no;
        }
        static void set_out_trade_no_6(ref object o, object v)
        {
            ((GPPlatform.BilibiliSignOrder.BilibiliPayParameter)o).out_trade_no = (System.String)v;
        }
        static object get_subject_7(ref object o)
        {
            return ((GPPlatform.BilibiliSignOrder.BilibiliPayParameter)o).subject;
        }
        static void set_subject_7(ref object o, object v)
        {
            ((GPPlatform.BilibiliSignOrder.BilibiliPayParameter)o).subject = (System.String)v;
        }
        static object get_body_8(ref object o)
        {
            return ((GPPlatform.BilibiliSignOrder.BilibiliPayParameter)o).body;
        }
        static void set_body_8(ref object o, object v)
        {
            ((GPPlatform.BilibiliSignOrder.BilibiliPayParameter)o).body = (System.String)v;
        }
        static object get_extension_info_9(ref object o)
        {
            return ((GPPlatform.BilibiliSignOrder.BilibiliPayParameter)o).extension_info;
        }
        static void set_extension_info_9(ref object o, object v)
        {
            ((GPPlatform.BilibiliSignOrder.BilibiliPayParameter)o).extension_info = (System.String)v;
        }
        static object get_notify_url_10(ref object o)
        {
            return ((GPPlatform.BilibiliSignOrder.BilibiliPayParameter)o).notify_url;
        }
        static void set_notify_url_10(ref object o, object v)
        {
            ((GPPlatform.BilibiliSignOrder.BilibiliPayParameter)o).notify_url = (System.String)v;
        }
        static object get_order_sign_11(ref object o)
        {
            return ((GPPlatform.BilibiliSignOrder.BilibiliPayParameter)o).order_sign;
        }
        static void set_order_sign_11(ref object o, object v)
        {
            ((GPPlatform.BilibiliSignOrder.BilibiliPayParameter)o).order_sign = (System.String)v;
        }


    }
}
