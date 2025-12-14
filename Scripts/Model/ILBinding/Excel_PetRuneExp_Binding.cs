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
    unsafe class Excel_PetRuneExp_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.PetRuneExp);

            field = type.GetField("exbaseproperties", flag);
            app.RegisterCLRFieldGetter(field, get_exbaseproperties_0);
            app.RegisterCLRFieldSetter(field, set_exbaseproperties_0);
            field = type.GetField("baseproperties", flag);
            app.RegisterCLRFieldGetter(field, get_baseproperties_1);
            app.RegisterCLRFieldSetter(field, set_baseproperties_1);
            field = type.GetField("accumexp", flag);
            app.RegisterCLRFieldGetter(field, get_accumexp_2);
            app.RegisterCLRFieldSetter(field, set_accumexp_2);
            field = type.GetField("runelvl", flag);
            app.RegisterCLRFieldGetter(field, get_runelvl_3);
            app.RegisterCLRFieldSetter(field, set_runelvl_3);
            field = type.GetField("nextlvlexp", flag);
            app.RegisterCLRFieldGetter(field, get_nextlvlexp_4);
            app.RegisterCLRFieldSetter(field, set_nextlvlexp_4);
            field = type.GetField("rarity", flag);
            app.RegisterCLRFieldGetter(field, get_rarity_5);
            app.RegisterCLRFieldSetter(field, set_rarity_5);
            field = type.GetField("runetype", flag);
            app.RegisterCLRFieldGetter(field, get_runetype_6);
            app.RegisterCLRFieldSetter(field, set_runetype_6);
            field = type.GetField("newproperties", flag);
            app.RegisterCLRFieldGetter(field, get_newproperties_7);
            app.RegisterCLRFieldSetter(field, set_newproperties_7);


        }



        static object get_exbaseproperties_0(ref object o)
        {
            return ((Excel.PetRuneExp)o).exbaseproperties;
        }
        static void set_exbaseproperties_0(ref object o, object v)
        {
            ((Excel.PetRuneExp)o).exbaseproperties = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_baseproperties_1(ref object o)
        {
            return ((Excel.PetRuneExp)o).baseproperties;
        }
        static void set_baseproperties_1(ref object o, object v)
        {
            ((Excel.PetRuneExp)o).baseproperties = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_accumexp_2(ref object o)
        {
            return ((Excel.PetRuneExp)o).accumexp;
        }
        static void set_accumexp_2(ref object o, object v)
        {
            ((Excel.PetRuneExp)o).accumexp = (System.Int32)v;
        }
        static object get_runelvl_3(ref object o)
        {
            return ((Excel.PetRuneExp)o).runelvl;
        }
        static void set_runelvl_3(ref object o, object v)
        {
            ((Excel.PetRuneExp)o).runelvl = (System.Int32)v;
        }
        static object get_nextlvlexp_4(ref object o)
        {
            return ((Excel.PetRuneExp)o).nextlvlexp;
        }
        static void set_nextlvlexp_4(ref object o, object v)
        {
            ((Excel.PetRuneExp)o).nextlvlexp = (System.Int32)v;
        }
        static object get_rarity_5(ref object o)
        {
            return ((Excel.PetRuneExp)o).rarity;
        }
        static void set_rarity_5(ref object o, object v)
        {
            ((Excel.PetRuneExp)o).rarity = (System.Int32)v;
        }
        static object get_runetype_6(ref object o)
        {
            return ((Excel.PetRuneExp)o).runetype;
        }
        static void set_runetype_6(ref object o, object v)
        {
            ((Excel.PetRuneExp)o).runetype = (System.Int32)v;
        }
        static object get_newproperties_7(ref object o)
        {
            return ((Excel.PetRuneExp)o).newproperties;
        }
        static void set_newproperties_7(ref object o, object v)
        {
            ((Excel.PetRuneExp)o).newproperties = (System.Int32)v;
        }


    }
}
