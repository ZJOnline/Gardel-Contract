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
    unsafe class Excel_PetRuneBlessRatingCfg_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.PetRuneBlessRatingCfg);

            field = type.GetField("offerproperty", flag);
            app.RegisterCLRFieldGetter(field, get_offerproperty_0);
            app.RegisterCLRFieldSetter(field, set_offerproperty_0);
            field = type.GetField("runerarity", flag);
            app.RegisterCLRFieldGetter(field, get_runerarity_1);
            app.RegisterCLRFieldSetter(field, set_runerarity_1);
            field = type.GetField("blesslevel", flag);
            app.RegisterCLRFieldGetter(field, get_blesslevel_2);
            app.RegisterCLRFieldSetter(field, set_blesslevel_2);


        }



        static object get_offerproperty_0(ref object o)
        {
            return ((Excel.PetRuneBlessRatingCfg)o).offerproperty;
        }
        static void set_offerproperty_0(ref object o, object v)
        {
            ((Excel.PetRuneBlessRatingCfg)o).offerproperty = (System.Int32)v;
        }
        static object get_runerarity_1(ref object o)
        {
            return ((Excel.PetRuneBlessRatingCfg)o).runerarity;
        }
        static void set_runerarity_1(ref object o, object v)
        {
            ((Excel.PetRuneBlessRatingCfg)o).runerarity = (System.Int32)v;
        }
        static object get_blesslevel_2(ref object o)
        {
            return ((Excel.PetRuneBlessRatingCfg)o).blesslevel;
        }
        static void set_blesslevel_2(ref object o, object v)
        {
            ((Excel.PetRuneBlessRatingCfg)o).blesslevel = (System.Int32)v;
        }


    }
}
