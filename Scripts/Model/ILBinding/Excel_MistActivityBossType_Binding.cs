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
    unsafe class Excel_MistActivityBossType_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.MistActivityBossType);

            field = type.GetField("desc", flag);
            app.RegisterCLRFieldGetter(field, get_desc_0);
            app.RegisterCLRFieldSetter(field, set_desc_0);
            field = type.GetField("stagetip", flag);
            app.RegisterCLRFieldGetter(field, get_stagetip_1);
            app.RegisterCLRFieldSetter(field, set_stagetip_1);
            field = type.GetField("iconres", flag);
            app.RegisterCLRFieldGetter(field, get_iconres_2);
            app.RegisterCLRFieldSetter(field, set_iconres_2);
            field = type.GetField("stagedesc", flag);
            app.RegisterCLRFieldGetter(field, get_stagedesc_3);
            app.RegisterCLRFieldSetter(field, set_stagedesc_3);


        }



        static object get_desc_0(ref object o)
        {
            return ((Excel.MistActivityBossType)o).desc;
        }
        static void set_desc_0(ref object o, object v)
        {
            ((Excel.MistActivityBossType)o).desc = (System.Int32)v;
        }
        static object get_stagetip_1(ref object o)
        {
            return ((Excel.MistActivityBossType)o).stagetip;
        }
        static void set_stagetip_1(ref object o, object v)
        {
            ((Excel.MistActivityBossType)o).stagetip = (System.Int32)v;
        }
        static object get_iconres_2(ref object o)
        {
            return ((Excel.MistActivityBossType)o).iconres;
        }
        static void set_iconres_2(ref object o, object v)
        {
            ((Excel.MistActivityBossType)o).iconres = (System.String)v;
        }
        static object get_stagedesc_3(ref object o)
        {
            return ((Excel.MistActivityBossType)o).stagedesc;
        }
        static void set_stagedesc_3(ref object o, object v)
        {
            ((Excel.MistActivityBossType)o).stagedesc = (System.Collections.Generic.List<System.String>)v;
        }


    }
}
