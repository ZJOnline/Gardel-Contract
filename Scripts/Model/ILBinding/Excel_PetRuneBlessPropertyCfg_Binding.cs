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
    unsafe class Excel_PetRuneBlessPropertyCfg_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.PetRuneBlessPropertyCfg);

            field = type.GetField("showproertyrange", flag);
            app.RegisterCLRFieldGetter(field, get_showproertyrange_0);
            app.RegisterCLRFieldSetter(field, set_showproertyrange_0);
            field = type.GetField("blessconsume", flag);
            app.RegisterCLRFieldGetter(field, get_blessconsume_1);
            app.RegisterCLRFieldSetter(field, set_blessconsume_1);
            field = type.GetField("finalproperty", flag);
            app.RegisterCLRFieldGetter(field, get_finalproperty_2);
            app.RegisterCLRFieldSetter(field, set_finalproperty_2);
            field = type.GetField("runerarity", flag);
            app.RegisterCLRFieldGetter(field, get_runerarity_3);
            app.RegisterCLRFieldSetter(field, set_runerarity_3);


        }



        static object get_showproertyrange_0(ref object o)
        {
            return ((Excel.PetRuneBlessPropertyCfg)o).showproertyrange;
        }
        static void set_showproertyrange_0(ref object o, object v)
        {
            ((Excel.PetRuneBlessPropertyCfg)o).showproertyrange = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_blessconsume_1(ref object o)
        {
            return ((Excel.PetRuneBlessPropertyCfg)o).blessconsume;
        }
        static void set_blessconsume_1(ref object o, object v)
        {
            ((Excel.PetRuneBlessPropertyCfg)o).blessconsume = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_finalproperty_2(ref object o)
        {
            return ((Excel.PetRuneBlessPropertyCfg)o).finalproperty;
        }
        static void set_finalproperty_2(ref object o, object v)
        {
            ((Excel.PetRuneBlessPropertyCfg)o).finalproperty = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_runerarity_3(ref object o)
        {
            return ((Excel.PetRuneBlessPropertyCfg)o).runerarity;
        }
        static void set_runerarity_3(ref object o, object v)
        {
            ((Excel.PetRuneBlessPropertyCfg)o).runerarity = (System.Int32)v;
        }


    }
}
