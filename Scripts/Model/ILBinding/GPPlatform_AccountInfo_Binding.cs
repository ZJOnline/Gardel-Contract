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
    unsafe class GPPlatform_AccountInfo_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(GPPlatform.AccountInfo);

            field = type.GetField("UserId", flag);
            app.RegisterCLRFieldGetter(field, get_UserId_0);
            app.RegisterCLRFieldSetter(field, set_UserId_0);
            field = type.GetField("Token", flag);
            app.RegisterCLRFieldGetter(field, get_Token_1);
            app.RegisterCLRFieldSetter(field, set_Token_1);
            field = type.GetField("Certification", flag);
            app.RegisterCLRFieldGetter(field, get_Certification_2);
            app.RegisterCLRFieldSetter(field, set_Certification_2);
            field = type.GetField("Account", flag);
            app.RegisterCLRFieldGetter(field, get_Account_3);
            app.RegisterCLRFieldSetter(field, set_Account_3);
            field = type.GetField("BindIDNumber", flag);
            app.RegisterCLRFieldGetter(field, get_BindIDNumber_4);
            app.RegisterCLRFieldSetter(field, set_BindIDNumber_4);
            field = type.GetField("RealName", flag);
            app.RegisterCLRFieldGetter(field, get_RealName_5);
            app.RegisterCLRFieldSetter(field, set_RealName_5);
            field = type.GetField("PassWord", flag);
            app.RegisterCLRFieldGetter(field, get_PassWord_6);
            app.RegisterCLRFieldSetter(field, set_PassWord_6);


        }



        static object get_UserId_0(ref object o)
        {
            return ((GPPlatform.AccountInfo)o).UserId;
        }
        static void set_UserId_0(ref object o, object v)
        {
            ((GPPlatform.AccountInfo)o).UserId = (System.String)v;
        }
        static object get_Token_1(ref object o)
        {
            return ((GPPlatform.AccountInfo)o).Token;
        }
        static void set_Token_1(ref object o, object v)
        {
            ((GPPlatform.AccountInfo)o).Token = (System.String)v;
        }
        static object get_Certification_2(ref object o)
        {
            return ((GPPlatform.AccountInfo)o).Certification;
        }
        static void set_Certification_2(ref object o, object v)
        {
            ((GPPlatform.AccountInfo)o).Certification = (System.Boolean)v;
        }
        static object get_Account_3(ref object o)
        {
            return ((GPPlatform.AccountInfo)o).Account;
        }
        static void set_Account_3(ref object o, object v)
        {
            ((GPPlatform.AccountInfo)o).Account = (System.String)v;
        }
        static object get_BindIDNumber_4(ref object o)
        {
            return ((GPPlatform.AccountInfo)o).BindIDNumber;
        }
        static void set_BindIDNumber_4(ref object o, object v)
        {
            ((GPPlatform.AccountInfo)o).BindIDNumber = (System.String)v;
        }
        static object get_RealName_5(ref object o)
        {
            return ((GPPlatform.AccountInfo)o).RealName;
        }
        static void set_RealName_5(ref object o, object v)
        {
            ((GPPlatform.AccountInfo)o).RealName = (System.String)v;
        }
        static object get_PassWord_6(ref object o)
        {
            return ((GPPlatform.AccountInfo)o).PassWord;
        }
        static void set_PassWord_6(ref object o, object v)
        {
            ((GPPlatform.AccountInfo)o).PassWord = (System.String)v;
        }


    }
}
