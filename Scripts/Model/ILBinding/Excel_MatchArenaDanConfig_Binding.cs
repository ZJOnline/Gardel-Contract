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
    unsafe class Excel_MatchArenaDanConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.MatchArenaDanConfig);

            field = type.GetField("danname", flag);
            app.RegisterCLRFieldGetter(field, get_danname_0);
            app.RegisterCLRFieldSetter(field, set_danname_0);
            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_1);
            app.RegisterCLRFieldSetter(field, set_id_1);
            field = type.GetField("danrewards", flag);
            app.RegisterCLRFieldGetter(field, get_danrewards_2);
            app.RegisterCLRFieldSetter(field, set_danrewards_2);


        }



        static object get_danname_0(ref object o)
        {
            return ((Excel.MatchArenaDanConfig)o).danname;
        }
        static void set_danname_0(ref object o, object v)
        {
            ((Excel.MatchArenaDanConfig)o).danname = (System.Int32)v;
        }
        static object get_id_1(ref object o)
        {
            return ((Excel.MatchArenaDanConfig)o).id;
        }
        static void set_id_1(ref object o, object v)
        {
            ((Excel.MatchArenaDanConfig)o).id = (System.Int32)v;
        }
        static object get_danrewards_2(ref object o)
        {
            return ((Excel.MatchArenaDanConfig)o).danrewards;
        }
        static void set_danrewards_2(ref object o, object v)
        {
            ((Excel.MatchArenaDanConfig)o).danrewards = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }


    }
}
