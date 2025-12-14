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
    unsafe class Excel_PetRuneWorth_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.PetRuneWorth);

            field = type.GetField("tip", flag);
            app.RegisterCLRFieldGetter(field, get_tip_0);
            app.RegisterCLRFieldSetter(field, set_tip_0);
            field = type.GetField("runesale", flag);
            app.RegisterCLRFieldGetter(field, get_runesale_1);
            app.RegisterCLRFieldSetter(field, set_runesale_1);
            field = type.GetField("runerarity", flag);
            app.RegisterCLRFieldGetter(field, get_runerarity_2);
            app.RegisterCLRFieldSetter(field, set_runerarity_2);
            field = type.GetField("runelvl", flag);
            app.RegisterCLRFieldGetter(field, get_runelvl_3);
            app.RegisterCLRFieldSetter(field, set_runelvl_3);


        }



        static object get_tip_0(ref object o)
        {
            return ((Excel.PetRuneWorth)o).tip;
        }
        static void set_tip_0(ref object o, object v)
        {
            ((Excel.PetRuneWorth)o).tip = (System.Int32)v;
        }
        static object get_runesale_1(ref object o)
        {
            return ((Excel.PetRuneWorth)o).runesale;
        }
        static void set_runesale_1(ref object o, object v)
        {
            ((Excel.PetRuneWorth)o).runesale = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_runerarity_2(ref object o)
        {
            return ((Excel.PetRuneWorth)o).runerarity;
        }
        static void set_runerarity_2(ref object o, object v)
        {
            ((Excel.PetRuneWorth)o).runerarity = (System.Int32)v;
        }
        static object get_runelvl_3(ref object o)
        {
            return ((Excel.PetRuneWorth)o).runelvl;
        }
        static void set_runelvl_3(ref object o, object v)
        {
            ((Excel.PetRuneWorth)o).runelvl = (System.Int32)v;
        }


    }
}
