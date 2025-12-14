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
    unsafe class QueryObjectEx_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(global::QueryObjectEx);

            field = type.GetField("contents", flag);
            app.RegisterCLRFieldGetter(field, get_contents_0);
            app.RegisterCLRFieldSetter(field, set_contents_0);
            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_1);
            app.RegisterCLRFieldSetter(field, set_id_1);


        }



        static object get_contents_0(ref object o)
        {
            return ((global::QueryObjectEx)o).contents;
        }
        static void set_contents_0(ref object o, object v)
        {
            ((global::QueryObjectEx)o).contents = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_id_1(ref object o)
        {
            return ((global::QueryObjectEx)o).id;
        }
        static void set_id_1(ref object o, object v)
        {
            ((global::QueryObjectEx)o).id = (System.Int32)v;
        }


    }
}
