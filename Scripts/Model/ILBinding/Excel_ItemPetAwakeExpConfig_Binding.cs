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
    unsafe class Excel_ItemPetAwakeExpConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.ItemPetAwakeExpConfig);

            field = type.GetField("exp", flag);
            app.RegisterCLRFieldGetter(field, get_exp_0);
            app.RegisterCLRFieldSetter(field, set_exp_0);
            field = type.GetField("itemid", flag);
            app.RegisterCLRFieldGetter(field, get_itemid_1);
            app.RegisterCLRFieldSetter(field, set_itemid_1);
            field = type.GetField("property", flag);
            app.RegisterCLRFieldGetter(field, get_property_2);
            app.RegisterCLRFieldSetter(field, set_property_2);
            field = type.GetField("propertytype", flag);
            app.RegisterCLRFieldGetter(field, get_propertytype_3);
            app.RegisterCLRFieldSetter(field, set_propertytype_3);


        }



        static object get_exp_0(ref object o)
        {
            return ((Excel.ItemPetAwakeExpConfig)o).exp;
        }
        static void set_exp_0(ref object o, object v)
        {
            ((Excel.ItemPetAwakeExpConfig)o).exp = (System.Int32)v;
        }
        static object get_itemid_1(ref object o)
        {
            return ((Excel.ItemPetAwakeExpConfig)o).itemid;
        }
        static void set_itemid_1(ref object o, object v)
        {
            ((Excel.ItemPetAwakeExpConfig)o).itemid = (System.Int32)v;
        }
        static object get_property_2(ref object o)
        {
            return ((Excel.ItemPetAwakeExpConfig)o).property;
        }
        static void set_property_2(ref object o, object v)
        {
            ((Excel.ItemPetAwakeExpConfig)o).property = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_propertytype_3(ref object o)
        {
            return ((Excel.ItemPetAwakeExpConfig)o).propertytype;
        }
        static void set_propertytype_3(ref object o, object v)
        {
            ((Excel.ItemPetAwakeExpConfig)o).propertytype = (System.Int32)v;
        }


    }
}
