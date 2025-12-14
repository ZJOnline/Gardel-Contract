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
    unsafe class Excel_StoneMineLevel_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.StoneMineLevel);

            field = type.GetField("upconsume", flag);
            app.RegisterCLRFieldGetter(field, get_upconsume_0);
            app.RegisterCLRFieldSetter(field, set_upconsume_0);
            field = type.GetField("improveefficiency", flag);
            app.RegisterCLRFieldGetter(field, get_improveefficiency_1);
            app.RegisterCLRFieldSetter(field, set_improveefficiency_1);
            field = type.GetField("producetime", flag);
            app.RegisterCLRFieldGetter(field, get_producetime_2);
            app.RegisterCLRFieldSetter(field, set_producetime_2);


        }



        static object get_upconsume_0(ref object o)
        {
            return ((Excel.StoneMineLevel)o).upconsume;
        }
        static void set_upconsume_0(ref object o, object v)
        {
            ((Excel.StoneMineLevel)o).upconsume = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_improveefficiency_1(ref object o)
        {
            return ((Excel.StoneMineLevel)o).improveefficiency;
        }
        static void set_improveefficiency_1(ref object o, object v)
        {
            ((Excel.StoneMineLevel)o).improveefficiency = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_producetime_2(ref object o)
        {
            return ((Excel.StoneMineLevel)o).producetime;
        }
        static void set_producetime_2(ref object o, object v)
        {
            ((Excel.StoneMineLevel)o).producetime = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }


    }
}
