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
    unsafe class Excel_AdvancedSoulConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.AdvancedSoulConfig);

            field = type.GetField("rarity", flag);
            app.RegisterCLRFieldGetter(field, get_rarity_0);
            app.RegisterCLRFieldSetter(field, set_rarity_0);
            field = type.GetField("petclass", flag);
            app.RegisterCLRFieldGetter(field, get_petclass_1);
            app.RegisterCLRFieldSetter(field, set_petclass_1);
            field = type.GetField("itemid", flag);
            app.RegisterCLRFieldGetter(field, get_itemid_2);
            app.RegisterCLRFieldSetter(field, set_itemid_2);


        }



        static object get_rarity_0(ref object o)
        {
            return ((Excel.AdvancedSoulConfig)o).rarity;
        }
        static void set_rarity_0(ref object o, object v)
        {
            ((Excel.AdvancedSoulConfig)o).rarity = (System.Int32)v;
        }
        static object get_petclass_1(ref object o)
        {
            return ((Excel.AdvancedSoulConfig)o).petclass;
        }
        static void set_petclass_1(ref object o, object v)
        {
            ((Excel.AdvancedSoulConfig)o).petclass = (System.Int32)v;
        }
        static object get_itemid_2(ref object o)
        {
            return ((Excel.AdvancedSoulConfig)o).itemid;
        }
        static void set_itemid_2(ref object o, object v)
        {
            ((Excel.AdvancedSoulConfig)o).itemid = (System.Int32)v;
        }


    }
}
