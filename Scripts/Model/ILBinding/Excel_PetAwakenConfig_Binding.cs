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
    unsafe class Excel_PetAwakenConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.PetAwakenConfig);

            field = type.GetField("addpercentage", flag);
            app.RegisterCLRFieldGetter(field, get_addpercentage_0);
            app.RegisterCLRFieldSetter(field, set_addpercentage_0);
            field = type.GetField("cumuexp", flag);
            app.RegisterCLRFieldGetter(field, get_cumuexp_1);
            app.RegisterCLRFieldSetter(field, set_cumuexp_1);
            field = type.GetField("petlvl", flag);
            app.RegisterCLRFieldGetter(field, get_petlvl_2);
            app.RegisterCLRFieldSetter(field, set_petlvl_2);
            field = type.GetField("needexp", flag);
            app.RegisterCLRFieldGetter(field, get_needexp_3);
            app.RegisterCLRFieldSetter(field, set_needexp_3);
            field = type.GetField("uplvl", flag);
            app.RegisterCLRFieldGetter(field, get_uplvl_4);
            app.RegisterCLRFieldSetter(field, set_uplvl_4);
            field = type.GetField("properties", flag);
            app.RegisterCLRFieldGetter(field, get_properties_5);
            app.RegisterCLRFieldSetter(field, set_properties_5);
            field = type.GetField("awaketype", flag);
            app.RegisterCLRFieldGetter(field, get_awaketype_6);
            app.RegisterCLRFieldSetter(field, set_awaketype_6);
            field = type.GetField("orientation", flag);
            app.RegisterCLRFieldGetter(field, get_orientation_7);
            app.RegisterCLRFieldSetter(field, set_orientation_7);


        }



        static object get_addpercentage_0(ref object o)
        {
            return ((Excel.PetAwakenConfig)o).addpercentage;
        }
        static void set_addpercentage_0(ref object o, object v)
        {
            ((Excel.PetAwakenConfig)o).addpercentage = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_cumuexp_1(ref object o)
        {
            return ((Excel.PetAwakenConfig)o).cumuexp;
        }
        static void set_cumuexp_1(ref object o, object v)
        {
            ((Excel.PetAwakenConfig)o).cumuexp = (System.Int32)v;
        }
        static object get_petlvl_2(ref object o)
        {
            return ((Excel.PetAwakenConfig)o).petlvl;
        }
        static void set_petlvl_2(ref object o, object v)
        {
            ((Excel.PetAwakenConfig)o).petlvl = (System.Int32)v;
        }
        static object get_needexp_3(ref object o)
        {
            return ((Excel.PetAwakenConfig)o).needexp;
        }
        static void set_needexp_3(ref object o, object v)
        {
            ((Excel.PetAwakenConfig)o).needexp = (System.Int32)v;
        }
        static object get_uplvl_4(ref object o)
        {
            return ((Excel.PetAwakenConfig)o).uplvl;
        }
        static void set_uplvl_4(ref object o, object v)
        {
            ((Excel.PetAwakenConfig)o).uplvl = (System.Int32)v;
        }
        static object get_properties_5(ref object o)
        {
            return ((Excel.PetAwakenConfig)o).properties;
        }
        static void set_properties_5(ref object o, object v)
        {
            ((Excel.PetAwakenConfig)o).properties = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_awaketype_6(ref object o)
        {
            return ((Excel.PetAwakenConfig)o).awaketype;
        }
        static void set_awaketype_6(ref object o, object v)
        {
            ((Excel.PetAwakenConfig)o).awaketype = (System.Int32)v;
        }
        static object get_orientation_7(ref object o)
        {
            return ((Excel.PetAwakenConfig)o).orientation;
        }
        static void set_orientation_7(ref object o, object v)
        {
            ((Excel.PetAwakenConfig)o).orientation = (System.Int32)v;
        }


    }
}
