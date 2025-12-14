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
    unsafe class Excel_RuneTreasure_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.RuneTreasure);

            field = type.GetField("drawprice", flag);
            app.RegisterCLRFieldGetter(field, get_drawprice_0);
            app.RegisterCLRFieldSetter(field, set_drawprice_0);
            field = type.GetField("keyprice", flag);
            app.RegisterCLRFieldGetter(field, get_keyprice_1);
            app.RegisterCLRFieldSetter(field, set_keyprice_1);
            field = type.GetField("dailymission", flag);
            app.RegisterCLRFieldGetter(field, get_dailymission_2);
            app.RegisterCLRFieldSetter(field, set_dailymission_2);


        }



        static object get_drawprice_0(ref object o)
        {
            return ((Excel.RuneTreasure)o).drawprice;
        }
        static void set_drawprice_0(ref object o, object v)
        {
            ((Excel.RuneTreasure)o).drawprice = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_keyprice_1(ref object o)
        {
            return ((Excel.RuneTreasure)o).keyprice;
        }
        static void set_keyprice_1(ref object o, object v)
        {
            ((Excel.RuneTreasure)o).keyprice = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_dailymission_2(ref object o)
        {
            return ((Excel.RuneTreasure)o).dailymission;
        }
        static void set_dailymission_2(ref object o, object v)
        {
            ((Excel.RuneTreasure)o).dailymission = (System.Collections.Generic.List<System.Int32>)v;
        }


    }
}
