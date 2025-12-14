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
    unsafe class Excel_OtherRarityConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.OtherRarityConfig);

            field = type.GetField("rarity", flag);
            app.RegisterCLRFieldGetter(field, get_rarity_0);
            app.RegisterCLRFieldSetter(field, set_rarity_0);
            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_1);
            app.RegisterCLRFieldSetter(field, set_id_1);


        }



        static object get_rarity_0(ref object o)
        {
            return ((Excel.OtherRarityConfig)o).rarity;
        }
        static void set_rarity_0(ref object o, object v)
        {
            ((Excel.OtherRarityConfig)o).rarity = (System.Int32)v;
        }
        static object get_id_1(ref object o)
        {
            return ((Excel.OtherRarityConfig)o).id;
        }
        static void set_id_1(ref object o, object v)
        {
            ((Excel.OtherRarityConfig)o).id = (System.Int32)v;
        }


    }
}
