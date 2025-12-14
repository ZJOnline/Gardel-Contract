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
    unsafe class GPPlatform_YsChannel_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(GPPlatform.YsChannel);

            field = type.GetField("AntiAddicBackOnLoginAction", flag);
            app.RegisterCLRFieldGetter(field, get_AntiAddicBackOnLoginAction_0);
            app.RegisterCLRFieldSetter(field, set_AntiAddicBackOnLoginAction_0);
            field = type.GetField("open_id", flag);
            app.RegisterCLRFieldGetter(field, get_open_id_1);
            app.RegisterCLRFieldSetter(field, set_open_id_1);
            field = type.GetField("getAccessToken", flag);
            app.RegisterCLRFieldGetter(field, get_getAccessToken_2);
            app.RegisterCLRFieldSetter(field, set_getAccessToken_2);
            field = type.GetField("getPayToken", flag);
            app.RegisterCLRFieldGetter(field, get_getPayToken_3);
            app.RegisterCLRFieldSetter(field, set_getPayToken_3);
            field = type.GetField("pf", flag);
            app.RegisterCLRFieldGetter(field, get_pf_4);
            app.RegisterCLRFieldSetter(field, set_pf_4);
            field = type.GetField("pf_key", flag);
            app.RegisterCLRFieldGetter(field, get_pf_key_5);
            app.RegisterCLRFieldSetter(field, set_pf_key_5);


        }



        static object get_AntiAddicBackOnLoginAction_0(ref object o)
        {
            return ((GPPlatform.YsChannel)o).AntiAddicBackOnLoginAction;
        }
        static void set_AntiAddicBackOnLoginAction_0(ref object o, object v)
        {
            ((GPPlatform.YsChannel)o).AntiAddicBackOnLoginAction = (System.Action)v;
        }
        static object get_open_id_1(ref object o)
        {
            return ((GPPlatform.YsChannel)o).open_id;
        }
        static void set_open_id_1(ref object o, object v)
        {
            ((GPPlatform.YsChannel)o).open_id = (System.String)v;
        }
        static object get_getAccessToken_2(ref object o)
        {
            return ((GPPlatform.YsChannel)o).getAccessToken;
        }
        static void set_getAccessToken_2(ref object o, object v)
        {
            ((GPPlatform.YsChannel)o).getAccessToken = (System.String)v;
        }
        static object get_getPayToken_3(ref object o)
        {
            return ((GPPlatform.YsChannel)o).getPayToken;
        }
        static void set_getPayToken_3(ref object o, object v)
        {
            ((GPPlatform.YsChannel)o).getPayToken = (System.String)v;
        }
        static object get_pf_4(ref object o)
        {
            return ((GPPlatform.YsChannel)o).pf;
        }
        static void set_pf_4(ref object o, object v)
        {
            ((GPPlatform.YsChannel)o).pf = (System.String)v;
        }
        static object get_pf_key_5(ref object o)
        {
            return ((GPPlatform.YsChannel)o).pf_key;
        }
        static void set_pf_key_5(ref object o, object v)
        {
            ((GPPlatform.YsChannel)o).pf_key = (System.String)v;
        }


    }
}
