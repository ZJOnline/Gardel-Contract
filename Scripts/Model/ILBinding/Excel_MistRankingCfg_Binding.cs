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
    unsafe class Excel_MistRankingCfg_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.MistRankingCfg);

            field = type.GetField("name", flag);
            app.RegisterCLRFieldGetter(field, get_name_0);
            app.RegisterCLRFieldSetter(field, set_name_0);
            field = type.GetField("type", flag);
            app.RegisterCLRFieldGetter(field, get_type_1);
            app.RegisterCLRFieldSetter(field, set_type_1);
            field = type.GetField("numbername", flag);
            app.RegisterCLRFieldGetter(field, get_numbername_2);
            app.RegisterCLRFieldSetter(field, set_numbername_2);


        }



        static object get_name_0(ref object o)
        {
            return ((Excel.MistRankingCfg)o).name;
        }
        static void set_name_0(ref object o, object v)
        {
            ((Excel.MistRankingCfg)o).name = (System.Int32)v;
        }
        static object get_type_1(ref object o)
        {
            return ((Excel.MistRankingCfg)o).type;
        }
        static void set_type_1(ref object o, object v)
        {
            ((Excel.MistRankingCfg)o).type = (System.Int32)v;
        }
        static object get_numbername_2(ref object o)
        {
            return ((Excel.MistRankingCfg)o).numbername;
        }
        static void set_numbername_2(ref object o, object v)
        {
            ((Excel.MistRankingCfg)o).numbername = (System.Int32)v;
        }


    }
}
