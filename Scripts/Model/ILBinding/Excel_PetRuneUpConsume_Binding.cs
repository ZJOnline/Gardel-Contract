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
    unsafe class Excel_PetRuneUpConsume_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.PetRuneUpConsume);

            field = type.GetField("runeid", flag);
            app.RegisterCLRFieldGetter(field, get_runeid_0);
            app.RegisterCLRFieldSetter(field, set_runeid_0);
            field = type.GetField("consume", flag);
            app.RegisterCLRFieldGetter(field, get_consume_1);
            app.RegisterCLRFieldSetter(field, set_consume_1);
            field = type.GetField("runelvl", flag);
            app.RegisterCLRFieldGetter(field, get_runelvl_2);
            app.RegisterCLRFieldSetter(field, set_runelvl_2);


        }



        static object get_runeid_0(ref object o)
        {
            return ((Excel.PetRuneUpConsume)o).runeid;
        }
        static void set_runeid_0(ref object o, object v)
        {
            ((Excel.PetRuneUpConsume)o).runeid = (System.Int32)v;
        }
        static object get_consume_1(ref object o)
        {
            return ((Excel.PetRuneUpConsume)o).consume;
        }
        static void set_consume_1(ref object o, object v)
        {
            ((Excel.PetRuneUpConsume)o).consume = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_runelvl_2(ref object o)
        {
            return ((Excel.PetRuneUpConsume)o).runelvl;
        }
        static void set_runelvl_2(ref object o, object v)
        {
            ((Excel.PetRuneUpConsume)o).runelvl = (System.Int32)v;
        }


    }
}
