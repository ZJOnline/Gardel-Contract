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
    unsafe class Excel_ServerStringRes_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.ServerStringRes);

            field = type.GetField("content_en", flag);
            app.RegisterCLRFieldGetter(field, get_content_en_0);
            app.RegisterCLRFieldSetter(field, set_content_en_0);
            field = type.GetField("content_cn", flag);
            app.RegisterCLRFieldGetter(field, get_content_cn_1);
            app.RegisterCLRFieldSetter(field, set_content_cn_1);
            field = type.GetField("content_tw", flag);
            app.RegisterCLRFieldGetter(field, get_content_tw_2);
            app.RegisterCLRFieldSetter(field, set_content_tw_2);


        }



        static object get_content_en_0(ref object o)
        {
            return ((Excel.ServerStringRes)o).content_en;
        }
        static void set_content_en_0(ref object o, object v)
        {
            ((Excel.ServerStringRes)o).content_en = (System.String)v;
        }
        static object get_content_cn_1(ref object o)
        {
            return ((Excel.ServerStringRes)o).content_cn;
        }
        static void set_content_cn_1(ref object o, object v)
        {
            ((Excel.ServerStringRes)o).content_cn = (System.String)v;
        }
        static object get_content_tw_2(ref object o)
        {
            return ((Excel.ServerStringRes)o).content_tw;
        }
        static void set_content_tw_2(ref object o, object v)
        {
            ((Excel.ServerStringRes)o).content_tw = (System.String)v;
        }


    }
}
