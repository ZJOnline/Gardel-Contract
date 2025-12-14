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
    unsafe class Excel_InscriptionCfg_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.InscriptionCfg);

            field = type.GetField("name", flag);
            app.RegisterCLRFieldGetter(field, get_name_0);
            app.RegisterCLRFieldSetter(field, set_name_0);
            field = type.GetField("property", flag);
            app.RegisterCLRFieldGetter(field, get_property_1);
            app.RegisterCLRFieldSetter(field, set_property_1);
            field = type.GetField("buffdata", flag);
            app.RegisterCLRFieldGetter(field, get_buffdata_2);
            app.RegisterCLRFieldSetter(field, set_buffdata_2);
            field = type.GetField("type", flag);
            app.RegisterCLRFieldGetter(field, get_type_3);
            app.RegisterCLRFieldSetter(field, set_type_3);
            field = type.GetField("equipconsume", flag);
            app.RegisterCLRFieldGetter(field, get_equipconsume_4);
            app.RegisterCLRFieldSetter(field, set_equipconsume_4);
            field = type.GetField("probability", flag);
            app.RegisterCLRFieldGetter(field, get_probability_5);
            app.RegisterCLRFieldSetter(field, set_probability_5);
            field = type.GetField("rarity", flag);
            app.RegisterCLRFieldGetter(field, get_rarity_6);
            app.RegisterCLRFieldSetter(field, set_rarity_6);
            field = type.GetField("icon", flag);
            app.RegisterCLRFieldGetter(field, get_icon_7);
            app.RegisterCLRFieldSetter(field, set_icon_7);
            field = type.GetField("desc", flag);
            app.RegisterCLRFieldGetter(field, get_desc_8);
            app.RegisterCLRFieldSetter(field, set_desc_8);
            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_9);
            app.RegisterCLRFieldSetter(field, set_id_9);


        }



        static object get_name_0(ref object o)
        {
            return ((Excel.InscriptionCfg)o).name;
        }
        static void set_name_0(ref object o, object v)
        {
            ((Excel.InscriptionCfg)o).name = (System.Int32)v;
        }
        static object get_property_1(ref object o)
        {
            return ((Excel.InscriptionCfg)o).property;
        }
        static void set_property_1(ref object o, object v)
        {
            ((Excel.InscriptionCfg)o).property = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_buffdata_2(ref object o)
        {
            return ((Excel.InscriptionCfg)o).buffdata;
        }
        static void set_buffdata_2(ref object o, object v)
        {
            ((Excel.InscriptionCfg)o).buffdata = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_type_3(ref object o)
        {
            return ((Excel.InscriptionCfg)o).type;
        }
        static void set_type_3(ref object o, object v)
        {
            ((Excel.InscriptionCfg)o).type = (System.Int32)v;
        }
        static object get_equipconsume_4(ref object o)
        {
            return ((Excel.InscriptionCfg)o).equipconsume;
        }
        static void set_equipconsume_4(ref object o, object v)
        {
            ((Excel.InscriptionCfg)o).equipconsume = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_probability_5(ref object o)
        {
            return ((Excel.InscriptionCfg)o).probability;
        }
        static void set_probability_5(ref object o, object v)
        {
            ((Excel.InscriptionCfg)o).probability = (System.Int32)v;
        }
        static object get_rarity_6(ref object o)
        {
            return ((Excel.InscriptionCfg)o).rarity;
        }
        static void set_rarity_6(ref object o, object v)
        {
            ((Excel.InscriptionCfg)o).rarity = (System.Int32)v;
        }
        static object get_icon_7(ref object o)
        {
            return ((Excel.InscriptionCfg)o).icon;
        }
        static void set_icon_7(ref object o, object v)
        {
            ((Excel.InscriptionCfg)o).icon = (System.String)v;
        }
        static object get_desc_8(ref object o)
        {
            return ((Excel.InscriptionCfg)o).desc;
        }
        static void set_desc_8(ref object o, object v)
        {
            ((Excel.InscriptionCfg)o).desc = (System.Int32)v;
        }
        static object get_id_9(ref object o)
        {
            return ((Excel.InscriptionCfg)o).id;
        }
        static void set_id_9(ref object o, object v)
        {
            ((Excel.InscriptionCfg)o).id = (System.Int32)v;
        }


    }
}
