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
    unsafe class Excel_PetBackConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.PetBackConfig);

            field = type.GetField("resources", flag);
            app.RegisterCLRFieldGetter(field, get_resources_0);
            app.RegisterCLRFieldSetter(field, set_resources_0);
            field = type.GetField("petcount", flag);
            app.RegisterCLRFieldGetter(field, get_petcount_1);
            app.RegisterCLRFieldSetter(field, set_petcount_1);
            field = type.GetField("rarity", flag);
            app.RegisterCLRFieldGetter(field, get_rarity_2);
            app.RegisterCLRFieldSetter(field, set_rarity_2);
            field = type.GetField("petclass", flag);
            app.RegisterCLRFieldGetter(field, get_petclass_3);
            app.RegisterCLRFieldSetter(field, set_petclass_3);


        }



        static object get_resources_0(ref object o)
        {
            return ((Excel.PetBackConfig)o).resources;
        }
        static void set_resources_0(ref object o, object v)
        {
            ((Excel.PetBackConfig)o).resources = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_petcount_1(ref object o)
        {
            return ((Excel.PetBackConfig)o).petcount;
        }
        static void set_petcount_1(ref object o, object v)
        {
            ((Excel.PetBackConfig)o).petcount = (System.Int32)v;
        }
        static object get_rarity_2(ref object o)
        {
            return ((Excel.PetBackConfig)o).rarity;
        }
        static void set_rarity_2(ref object o, object v)
        {
            ((Excel.PetBackConfig)o).rarity = (System.Int32)v;
        }
        static object get_petclass_3(ref object o)
        {
            return ((Excel.PetBackConfig)o).petclass;
        }
        static void set_petclass_3(ref object o, object v)
        {
            ((Excel.PetBackConfig)o).petclass = (System.Int32)v;
        }


    }
}
