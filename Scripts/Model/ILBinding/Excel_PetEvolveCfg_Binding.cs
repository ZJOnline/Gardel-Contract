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
    unsafe class Excel_PetEvolveCfg_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.PetEvolveCfg);

            field = type.GetField("upconsume", flag);
            app.RegisterCLRFieldGetter(field, get_upconsume_0);
            app.RegisterCLRFieldSetter(field, set_upconsume_0);
            field = type.GetField("addability", flag);
            app.RegisterCLRFieldGetter(field, get_addability_1);
            app.RegisterCLRFieldSetter(field, set_addability_1);
            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_2);
            app.RegisterCLRFieldSetter(field, set_id_2);


        }



        static object get_upconsume_0(ref object o)
        {
            return ((Excel.PetEvolveCfg)o).upconsume;
        }
        static void set_upconsume_0(ref object o, object v)
        {
            ((Excel.PetEvolveCfg)o).upconsume = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_addability_1(ref object o)
        {
            return ((Excel.PetEvolveCfg)o).addability;
        }
        static void set_addability_1(ref object o, object v)
        {
            ((Excel.PetEvolveCfg)o).addability = (System.Int32)v;
        }
        static object get_id_2(ref object o)
        {
            return ((Excel.PetEvolveCfg)o).id;
        }
        static void set_id_2(ref object o, object v)
        {
            ((Excel.PetEvolveCfg)o).id = (System.Int32)v;
        }


    }
}
