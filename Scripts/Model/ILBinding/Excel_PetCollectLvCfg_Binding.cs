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
    unsafe class Excel_PetCollectLvCfg_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.PetCollectLvCfg);

            field = type.GetField("offerproperty", flag);
            app.RegisterCLRFieldGetter(field, get_offerproperty_0);
            app.RegisterCLRFieldSetter(field, set_offerproperty_0);
            field = type.GetField("upexp", flag);
            app.RegisterCLRFieldGetter(field, get_upexp_1);
            app.RegisterCLRFieldSetter(field, set_upexp_1);
            field = type.GetField("lv", flag);
            app.RegisterCLRFieldGetter(field, get_lv_2);
            app.RegisterCLRFieldSetter(field, set_lv_2);


        }



        static object get_offerproperty_0(ref object o)
        {
            return ((Excel.PetCollectLvCfg)o).offerproperty;
        }
        static void set_offerproperty_0(ref object o, object v)
        {
            ((Excel.PetCollectLvCfg)o).offerproperty = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_upexp_1(ref object o)
        {
            return ((Excel.PetCollectLvCfg)o).upexp;
        }
        static void set_upexp_1(ref object o, object v)
        {
            ((Excel.PetCollectLvCfg)o).upexp = (System.Int32)v;
        }
        static object get_lv_2(ref object o)
        {
            return ((Excel.PetCollectLvCfg)o).lv;
        }
        static void set_lv_2(ref object o, object v)
        {
            ((Excel.PetCollectLvCfg)o).lv = (System.Int32)v;
        }


    }
}
