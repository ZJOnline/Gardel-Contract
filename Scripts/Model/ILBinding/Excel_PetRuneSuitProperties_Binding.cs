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
    unsafe class Excel_PetRuneSuitProperties_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.PetRuneSuitProperties);

            field = type.GetField("suitname", flag);
            app.RegisterCLRFieldGetter(field, get_suitname_0);
            app.RegisterCLRFieldSetter(field, set_suitname_0);
            field = type.GetField("suitid", flag);
            app.RegisterCLRFieldGetter(field, get_suitid_1);
            app.RegisterCLRFieldSetter(field, set_suitid_1);
            field = type.GetField("suitproperties", flag);
            app.RegisterCLRFieldGetter(field, get_suitproperties_2);
            app.RegisterCLRFieldSetter(field, set_suitproperties_2);
            field = type.GetField("fightadd", flag);
            app.RegisterCLRFieldGetter(field, get_fightadd_3);
            app.RegisterCLRFieldSetter(field, set_fightadd_3);
            field = type.GetField("buffid", flag);
            app.RegisterCLRFieldGetter(field, get_buffid_4);
            app.RegisterCLRFieldSetter(field, set_buffid_4);


        }



        static object get_suitname_0(ref object o)
        {
            return ((Excel.PetRuneSuitProperties)o).suitname;
        }
        static void set_suitname_0(ref object o, object v)
        {
            ((Excel.PetRuneSuitProperties)o).suitname = (System.Int32)v;
        }
        static object get_suitid_1(ref object o)
        {
            return ((Excel.PetRuneSuitProperties)o).suitid;
        }
        static void set_suitid_1(ref object o, object v)
        {
            ((Excel.PetRuneSuitProperties)o).suitid = (System.Int32)v;
        }
        static object get_suitproperties_2(ref object o)
        {
            return ((Excel.PetRuneSuitProperties)o).suitproperties;
        }
        static void set_suitproperties_2(ref object o, object v)
        {
            ((Excel.PetRuneSuitProperties)o).suitproperties = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_fightadd_3(ref object o)
        {
            return ((Excel.PetRuneSuitProperties)o).fightadd;
        }
        static void set_fightadd_3(ref object o, object v)
        {
            ((Excel.PetRuneSuitProperties)o).fightadd = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_buffid_4(ref object o)
        {
            return ((Excel.PetRuneSuitProperties)o).buffid;
        }
        static void set_buffid_4(ref object o, object v)
        {
            ((Excel.PetRuneSuitProperties)o).buffid = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }


    }
}
