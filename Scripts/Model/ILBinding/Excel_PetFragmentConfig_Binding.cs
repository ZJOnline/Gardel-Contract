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
    unsafe class Excel_PetFragmentConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.PetFragmentConfig);

            field = type.GetField("petid", flag);
            app.RegisterCLRFieldGetter(field, get_petid_0);
            app.RegisterCLRFieldSetter(field, set_petid_0);
            field = type.GetField("debrisrarity", flag);
            app.RegisterCLRFieldGetter(field, get_debrisrarity_1);
            app.RegisterCLRFieldSetter(field, set_debrisrarity_1);
            field = type.GetField("amount", flag);
            app.RegisterCLRFieldGetter(field, get_amount_2);
            app.RegisterCLRFieldSetter(field, set_amount_2);
            field = type.GetField("icon1", flag);
            app.RegisterCLRFieldGetter(field, get_icon1_3);
            app.RegisterCLRFieldSetter(field, set_icon1_3);
            field = type.GetField("debristype", flag);
            app.RegisterCLRFieldGetter(field, get_debristype_4);
            app.RegisterCLRFieldSetter(field, set_debristype_4);
            field = type.GetField("name", flag);
            app.RegisterCLRFieldGetter(field, get_name_5);
            app.RegisterCLRFieldSetter(field, set_name_5);
            field = type.GetField("desc_tips", flag);
            app.RegisterCLRFieldGetter(field, get_desc_tips_6);
            app.RegisterCLRFieldSetter(field, set_desc_tips_6);
            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_7);
            app.RegisterCLRFieldSetter(field, set_id_7);
            field = type.GetField("petcore", flag);
            app.RegisterCLRFieldGetter(field, get_petcore_8);
            app.RegisterCLRFieldSetter(field, set_petcore_8);


        }



        static object get_petid_0(ref object o)
        {
            return ((Excel.PetFragmentConfig)o).petid;
        }
        static void set_petid_0(ref object o, object v)
        {
            ((Excel.PetFragmentConfig)o).petid = (System.Int32)v;
        }
        static object get_debrisrarity_1(ref object o)
        {
            return ((Excel.PetFragmentConfig)o).debrisrarity;
        }
        static void set_debrisrarity_1(ref object o, object v)
        {
            ((Excel.PetFragmentConfig)o).debrisrarity = (System.Int32)v;
        }
        static object get_amount_2(ref object o)
        {
            return ((Excel.PetFragmentConfig)o).amount;
        }
        static void set_amount_2(ref object o, object v)
        {
            ((Excel.PetFragmentConfig)o).amount = (System.Int32)v;
        }
        static object get_icon1_3(ref object o)
        {
            return ((Excel.PetFragmentConfig)o).icon1;
        }
        static void set_icon1_3(ref object o, object v)
        {
            ((Excel.PetFragmentConfig)o).icon1 = (System.String)v;
        }
        static object get_debristype_4(ref object o)
        {
            return ((Excel.PetFragmentConfig)o).debristype;
        }
        static void set_debristype_4(ref object o, object v)
        {
            ((Excel.PetFragmentConfig)o).debristype = (System.Int32)v;
        }
        static object get_name_5(ref object o)
        {
            return ((Excel.PetFragmentConfig)o).name;
        }
        static void set_name_5(ref object o, object v)
        {
            ((Excel.PetFragmentConfig)o).name = (System.Int32)v;
        }
        static object get_desc_tips_6(ref object o)
        {
            return ((Excel.PetFragmentConfig)o).desc_tips;
        }
        static void set_desc_tips_6(ref object o, object v)
        {
            ((Excel.PetFragmentConfig)o).desc_tips = (System.Int32)v;
        }
        static object get_id_7(ref object o)
        {
            return ((Excel.PetFragmentConfig)o).id;
        }
        static void set_id_7(ref object o, object v)
        {
            ((Excel.PetFragmentConfig)o).id = (System.Int32)v;
        }
        static object get_petcore_8(ref object o)
        {
            return ((Excel.PetFragmentConfig)o).petcore;
        }
        static void set_petcore_8(ref object o, object v)
        {
            ((Excel.PetFragmentConfig)o).petcore = (System.Int32)v;
        }


    }
}
