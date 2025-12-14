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
    unsafe class Excel_MistJewelryConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.MistJewelryConfig);

            field = type.GetField("monstername", flag);
            app.RegisterCLRFieldGetter(field, get_monstername_0);
            app.RegisterCLRFieldSetter(field, set_monstername_0);
            field = type.GetField("monsterdesc", flag);
            app.RegisterCLRFieldGetter(field, get_monsterdesc_1);
            app.RegisterCLRFieldSetter(field, set_monsterdesc_1);
            field = type.GetField("reward", flag);
            app.RegisterCLRFieldGetter(field, get_reward_2);
            app.RegisterCLRFieldSetter(field, set_reward_2);
            field = type.GetField("needstamina", flag);
            app.RegisterCLRFieldGetter(field, get_needstamina_3);
            app.RegisterCLRFieldSetter(field, set_needstamina_3);
            field = type.GetField("monsterprefab", flag);
            app.RegisterCLRFieldGetter(field, get_monsterprefab_4);
            app.RegisterCLRFieldSetter(field, set_monsterprefab_4);


        }



        static object get_monstername_0(ref object o)
        {
            return ((Excel.MistJewelryConfig)o).monstername;
        }
        static void set_monstername_0(ref object o, object v)
        {
            ((Excel.MistJewelryConfig)o).monstername = (System.Int32)v;
        }
        static object get_monsterdesc_1(ref object o)
        {
            return ((Excel.MistJewelryConfig)o).monsterdesc;
        }
        static void set_monsterdesc_1(ref object o, object v)
        {
            ((Excel.MistJewelryConfig)o).monsterdesc = (System.Int32)v;
        }
        static object get_reward_2(ref object o)
        {
            return ((Excel.MistJewelryConfig)o).reward;
        }
        static void set_reward_2(ref object o, object v)
        {
            ((Excel.MistJewelryConfig)o).reward = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_needstamina_3(ref object o)
        {
            return ((Excel.MistJewelryConfig)o).needstamina;
        }
        static void set_needstamina_3(ref object o, object v)
        {
            ((Excel.MistJewelryConfig)o).needstamina = (System.Int32)v;
        }
        static object get_monsterprefab_4(ref object o)
        {
            return ((Excel.MistJewelryConfig)o).monsterprefab;
        }
        static void set_monsterprefab_4(ref object o, object v)
        {
            ((Excel.MistJewelryConfig)o).monsterprefab = (System.String)v;
        }


    }
}
