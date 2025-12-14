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
    unsafe class Excel_PetRarityConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.PetRarityConfig);

            field = type.GetField("petfixproperties", flag);
            app.RegisterCLRFieldGetter(field, get_petfixproperties_0);
            app.RegisterCLRFieldSetter(field, set_petfixproperties_0);
            field = type.GetField("monsterfixproperties", flag);
            app.RegisterCLRFieldGetter(field, get_monsterfixproperties_1);
            app.RegisterCLRFieldSetter(field, set_monsterfixproperties_1);
            field = type.GetField("petfactor", flag);
            app.RegisterCLRFieldGetter(field, get_petfactor_2);
            app.RegisterCLRFieldSetter(field, set_petfactor_2);
            field = type.GetField("monsterfactor", flag);
            app.RegisterCLRFieldGetter(field, get_monsterfactor_3);
            app.RegisterCLRFieldSetter(field, set_monsterfactor_3);
            field = type.GetField("rarity", flag);
            app.RegisterCLRFieldGetter(field, get_rarity_4);
            app.RegisterCLRFieldSetter(field, set_rarity_4);
            field = type.GetField("propertymodel", flag);
            app.RegisterCLRFieldGetter(field, get_propertymodel_5);
            app.RegisterCLRFieldSetter(field, set_propertymodel_5);
            field = type.GetField("maxlvl", flag);
            app.RegisterCLRFieldGetter(field, get_maxlvl_6);
            app.RegisterCLRFieldSetter(field, set_maxlvl_6);


        }



        static object get_petfixproperties_0(ref object o)
        {
            return ((Excel.PetRarityConfig)o).petfixproperties;
        }
        static void set_petfixproperties_0(ref object o, object v)
        {
            ((Excel.PetRarityConfig)o).petfixproperties = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_monsterfixproperties_1(ref object o)
        {
            return ((Excel.PetRarityConfig)o).monsterfixproperties;
        }
        static void set_monsterfixproperties_1(ref object o, object v)
        {
            ((Excel.PetRarityConfig)o).monsterfixproperties = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_petfactor_2(ref object o)
        {
            return ((Excel.PetRarityConfig)o).petfactor;
        }
        static void set_petfactor_2(ref object o, object v)
        {
            ((Excel.PetRarityConfig)o).petfactor = (System.Int32)v;
        }
        static object get_monsterfactor_3(ref object o)
        {
            return ((Excel.PetRarityConfig)o).monsterfactor;
        }
        static void set_monsterfactor_3(ref object o, object v)
        {
            ((Excel.PetRarityConfig)o).monsterfactor = (System.Int32)v;
        }
        static object get_rarity_4(ref object o)
        {
            return ((Excel.PetRarityConfig)o).rarity;
        }
        static void set_rarity_4(ref object o, object v)
        {
            ((Excel.PetRarityConfig)o).rarity = (System.Int32)v;
        }
        static object get_propertymodel_5(ref object o)
        {
            return ((Excel.PetRarityConfig)o).propertymodel;
        }
        static void set_propertymodel_5(ref object o, object v)
        {
            ((Excel.PetRarityConfig)o).propertymodel = (System.Int32)v;
        }
        static object get_maxlvl_6(ref object o)
        {
            return ((Excel.PetRarityConfig)o).maxlvl;
        }
        static void set_maxlvl_6(ref object o, object v)
        {
            ((Excel.PetRarityConfig)o).maxlvl = (System.Int32)v;
        }


    }
}
