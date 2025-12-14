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
    unsafe class Excel_PetGemConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.PetGemConfig);

            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_0);
            app.RegisterCLRFieldSetter(field, set_id_0);
            field = type.GetField("advanceneedplayerlv", flag);
            app.RegisterCLRFieldGetter(field, get_advanceneedplayerlv_1);
            app.RegisterCLRFieldSetter(field, set_advanceneedplayerlv_1);
            field = type.GetField("rarity_hight", flag);
            app.RegisterCLRFieldGetter(field, get_rarity_hight_2);
            app.RegisterCLRFieldSetter(field, set_rarity_hight_2);
            field = type.GetField("baseproperties", flag);
            app.RegisterCLRFieldGetter(field, get_baseproperties_3);
            app.RegisterCLRFieldSetter(field, set_baseproperties_3);
            field = type.GetField("lv", flag);
            app.RegisterCLRFieldGetter(field, get_lv_4);
            app.RegisterCLRFieldSetter(field, set_lv_4);
            field = type.GetField("maxlv", flag);
            app.RegisterCLRFieldGetter(field, get_maxlv_5);
            app.RegisterCLRFieldSetter(field, set_maxlv_5);
            field = type.GetField("star", flag);
            app.RegisterCLRFieldGetter(field, get_star_6);
            app.RegisterCLRFieldSetter(field, set_star_6);
            field = type.GetField("rarity", flag);
            app.RegisterCLRFieldGetter(field, get_rarity_7);
            app.RegisterCLRFieldSetter(field, set_rarity_7);
            field = type.GetField("gemtype", flag);
            app.RegisterCLRFieldGetter(field, get_gemtype_8);
            app.RegisterCLRFieldSetter(field, set_gemtype_8);


        }



        static object get_id_0(ref object o)
        {
            return ((Excel.PetGemConfig)o).id;
        }
        static void set_id_0(ref object o, object v)
        {
            ((Excel.PetGemConfig)o).id = (System.Int32)v;
        }
        static object get_advanceneedplayerlv_1(ref object o)
        {
            return ((Excel.PetGemConfig)o).advanceneedplayerlv;
        }
        static void set_advanceneedplayerlv_1(ref object o, object v)
        {
            ((Excel.PetGemConfig)o).advanceneedplayerlv = (System.Int32)v;
        }
        static object get_rarity_hight_2(ref object o)
        {
            return ((Excel.PetGemConfig)o).rarity_hight;
        }
        static void set_rarity_hight_2(ref object o, object v)
        {
            ((Excel.PetGemConfig)o).rarity_hight = (System.Int32)v;
        }
        static object get_baseproperties_3(ref object o)
        {
            return ((Excel.PetGemConfig)o).baseproperties;
        }
        static void set_baseproperties_3(ref object o, object v)
        {
            ((Excel.PetGemConfig)o).baseproperties = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_lv_4(ref object o)
        {
            return ((Excel.PetGemConfig)o).lv;
        }
        static void set_lv_4(ref object o, object v)
        {
            ((Excel.PetGemConfig)o).lv = (System.Int32)v;
        }
        static object get_maxlv_5(ref object o)
        {
            return ((Excel.PetGemConfig)o).maxlv;
        }
        static void set_maxlv_5(ref object o, object v)
        {
            ((Excel.PetGemConfig)o).maxlv = (System.Int32)v;
        }
        static object get_star_6(ref object o)
        {
            return ((Excel.PetGemConfig)o).star;
        }
        static void set_star_6(ref object o, object v)
        {
            ((Excel.PetGemConfig)o).star = (System.Int32)v;
        }
        static object get_rarity_7(ref object o)
        {
            return ((Excel.PetGemConfig)o).rarity;
        }
        static void set_rarity_7(ref object o, object v)
        {
            ((Excel.PetGemConfig)o).rarity = (System.Int32)v;
        }
        static object get_gemtype_8(ref object o)
        {
            return ((Excel.PetGemConfig)o).gemtype;
        }
        static void set_gemtype_8(ref object o, object v)
        {
            ((Excel.PetGemConfig)o).gemtype = (System.Int32)v;
        }


    }
}
