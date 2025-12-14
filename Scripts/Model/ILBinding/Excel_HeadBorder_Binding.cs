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
    unsafe class Excel_HeadBorder_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.HeadBorder);

            field = type.GetField("borderres", flag);
            app.RegisterCLRFieldGetter(field, get_borderres_0);
            app.RegisterCLRFieldSetter(field, set_borderres_0);
            field = type.GetField("showarenarankres", flag);
            app.RegisterCLRFieldGetter(field, get_showarenarankres_1);
            app.RegisterCLRFieldSetter(field, set_showarenarankres_1);
            field = type.GetField("expiretime", flag);
            app.RegisterCLRFieldGetter(field, get_expiretime_2);
            app.RegisterCLRFieldSetter(field, set_expiretime_2);
            field = type.GetField("unlockadditiontip", flag);
            app.RegisterCLRFieldGetter(field, get_unlockadditiontip_3);
            app.RegisterCLRFieldSetter(field, set_unlockadditiontip_3);
            field = type.GetField("isdefault", flag);
            app.RegisterCLRFieldGetter(field, get_isdefault_4);
            app.RegisterCLRFieldSetter(field, set_isdefault_4);
            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_5);
            app.RegisterCLRFieldSetter(field, set_id_5);
            field = type.GetField("title", flag);
            app.RegisterCLRFieldGetter(field, get_title_6);
            app.RegisterCLRFieldSetter(field, set_title_6);
            field = type.GetField("rarity", flag);
            app.RegisterCLRFieldGetter(field, get_rarity_7);
            app.RegisterCLRFieldSetter(field, set_rarity_7);
            field = type.GetField("desc", flag);
            app.RegisterCLRFieldGetter(field, get_desc_8);
            app.RegisterCLRFieldSetter(field, set_desc_8);


        }



        static object get_borderres_0(ref object o)
        {
            return ((Excel.HeadBorder)o).borderres;
        }
        static void set_borderres_0(ref object o, object v)
        {
            ((Excel.HeadBorder)o).borderres = (System.String)v;
        }
        static object get_showarenarankres_1(ref object o)
        {
            return ((Excel.HeadBorder)o).showarenarankres;
        }
        static void set_showarenarankres_1(ref object o, object v)
        {
            ((Excel.HeadBorder)o).showarenarankres = (System.String)v;
        }
        static object get_expiretime_2(ref object o)
        {
            return ((Excel.HeadBorder)o).expiretime;
        }
        static void set_expiretime_2(ref object o, object v)
        {
            ((Excel.HeadBorder)o).expiretime = (System.Int32)v;
        }
        static object get_unlockadditiontip_3(ref object o)
        {
            return ((Excel.HeadBorder)o).unlockadditiontip;
        }
        static void set_unlockadditiontip_3(ref object o, object v)
        {
            ((Excel.HeadBorder)o).unlockadditiontip = (System.Int32)v;
        }
        static object get_isdefault_4(ref object o)
        {
            return ((Excel.HeadBorder)o).isdefault;
        }
        static void set_isdefault_4(ref object o, object v)
        {
            ((Excel.HeadBorder)o).isdefault = (System.Boolean)v;
        }
        static object get_id_5(ref object o)
        {
            return ((Excel.HeadBorder)o).id;
        }
        static void set_id_5(ref object o, object v)
        {
            ((Excel.HeadBorder)o).id = (System.Int32)v;
        }
        static object get_title_6(ref object o)
        {
            return ((Excel.HeadBorder)o).title;
        }
        static void set_title_6(ref object o, object v)
        {
            ((Excel.HeadBorder)o).title = (System.Int32)v;
        }
        static object get_rarity_7(ref object o)
        {
            return ((Excel.HeadBorder)o).rarity;
        }
        static void set_rarity_7(ref object o, object v)
        {
            ((Excel.HeadBorder)o).rarity = (System.Int32)v;
        }
        static object get_desc_8(ref object o)
        {
            return ((Excel.HeadBorder)o).desc;
        }
        static void set_desc_8(ref object o, object v)
        {
            ((Excel.HeadBorder)o).desc = (System.Int32)v;
        }


    }
}
