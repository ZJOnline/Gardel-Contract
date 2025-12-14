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
    unsafe class Excel_PetRuneProperties_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.PetRuneProperties);

            field = type.GetField("runerarity", flag);
            app.RegisterCLRFieldGetter(field, get_runerarity_0);
            app.RegisterCLRFieldSetter(field, set_runerarity_0);
            field = type.GetField("runetype", flag);
            app.RegisterCLRFieldGetter(field, get_runetype_1);
            app.RegisterCLRFieldSetter(field, set_runetype_1);
            field = type.GetField("runeid", flag);
            app.RegisterCLRFieldGetter(field, get_runeid_2);
            app.RegisterCLRFieldSetter(field, set_runeid_2);
            field = type.GetField("runesuit", flag);
            app.RegisterCLRFieldGetter(field, get_runesuit_3);
            app.RegisterCLRFieldSetter(field, set_runesuit_3);
            field = type.GetField("runename", flag);
            app.RegisterCLRFieldGetter(field, get_runename_4);
            app.RegisterCLRFieldSetter(field, set_runename_4);
            field = type.GetField("runeicon", flag);
            app.RegisterCLRFieldGetter(field, get_runeicon_5);
            app.RegisterCLRFieldSetter(field, set_runeicon_5);
            field = type.GetField("cornermarker", flag);
            app.RegisterCLRFieldGetter(field, get_cornermarker_6);
            app.RegisterCLRFieldSetter(field, set_cornermarker_6);
            field = type.GetField("desc", flag);
            app.RegisterCLRFieldGetter(field, get_desc_7);
            app.RegisterCLRFieldSetter(field, set_desc_7);


        }



        static object get_runerarity_0(ref object o)
        {
            return ((Excel.PetRuneProperties)o).runerarity;
        }
        static void set_runerarity_0(ref object o, object v)
        {
            ((Excel.PetRuneProperties)o).runerarity = (System.Int32)v;
        }
        static object get_runetype_1(ref object o)
        {
            return ((Excel.PetRuneProperties)o).runetype;
        }
        static void set_runetype_1(ref object o, object v)
        {
            ((Excel.PetRuneProperties)o).runetype = (System.Int32)v;
        }
        static object get_runeid_2(ref object o)
        {
            return ((Excel.PetRuneProperties)o).runeid;
        }
        static void set_runeid_2(ref object o, object v)
        {
            ((Excel.PetRuneProperties)o).runeid = (System.Int32)v;
        }
        static object get_runesuit_3(ref object o)
        {
            return ((Excel.PetRuneProperties)o).runesuit;
        }
        static void set_runesuit_3(ref object o, object v)
        {
            ((Excel.PetRuneProperties)o).runesuit = (System.Int32)v;
        }
        static object get_runename_4(ref object o)
        {
            return ((Excel.PetRuneProperties)o).runename;
        }
        static void set_runename_4(ref object o, object v)
        {
            ((Excel.PetRuneProperties)o).runename = (System.Int32)v;
        }
        static object get_runeicon_5(ref object o)
        {
            return ((Excel.PetRuneProperties)o).runeicon;
        }
        static void set_runeicon_5(ref object o, object v)
        {
            ((Excel.PetRuneProperties)o).runeicon = (System.String)v;
        }
        static object get_cornermarker_6(ref object o)
        {
            return ((Excel.PetRuneProperties)o).cornermarker;
        }
        static void set_cornermarker_6(ref object o, object v)
        {
            ((Excel.PetRuneProperties)o).cornermarker = (System.String)v;
        }
        static object get_desc_7(ref object o)
        {
            return ((Excel.PetRuneProperties)o).desc;
        }
        static void set_desc_7(ref object o, object v)
        {
            ((Excel.PetRuneProperties)o).desc = (System.Int32)v;
        }


    }
}
