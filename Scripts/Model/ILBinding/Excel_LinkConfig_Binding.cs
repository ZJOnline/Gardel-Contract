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
    unsafe class Excel_LinkConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.LinkConfig);

            field = type.GetField("needpet", flag);
            app.RegisterCLRFieldGetter(field, get_needpet_0);
            app.RegisterCLRFieldSetter(field, set_needpet_0);
            field = type.GetField("bufflist", flag);
            app.RegisterCLRFieldGetter(field, get_bufflist_1);
            app.RegisterCLRFieldSetter(field, set_bufflist_1);
            field = type.GetField("unlocktip", flag);
            app.RegisterCLRFieldGetter(field, get_unlocktip_2);
            app.RegisterCLRFieldSetter(field, set_unlocktip_2);
            field = type.GetField("petpos", flag);
            app.RegisterCLRFieldGetter(field, get_petpos_3);
            app.RegisterCLRFieldSetter(field, set_petpos_3);
            field = type.GetField("peticons", flag);
            app.RegisterCLRFieldGetter(field, get_peticons_4);
            app.RegisterCLRFieldSetter(field, set_peticons_4);
            field = type.GetField("bgicon", flag);
            app.RegisterCLRFieldGetter(field, get_bgicon_5);
            app.RegisterCLRFieldSetter(field, set_bgicon_5);
            field = type.GetField("name", flag);
            app.RegisterCLRFieldGetter(field, get_name_6);
            app.RegisterCLRFieldSetter(field, set_name_6);
            field = type.GetField("lvlfightfactor", flag);
            app.RegisterCLRFieldGetter(field, get_lvlfightfactor_7);
            app.RegisterCLRFieldSetter(field, set_lvlfightfactor_7);
            field = type.GetField("fixfight", flag);
            app.RegisterCLRFieldGetter(field, get_fixfight_8);
            app.RegisterCLRFieldSetter(field, set_fixfight_8);
            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_9);
            app.RegisterCLRFieldSetter(field, set_id_9);


        }



        static object get_needpet_0(ref object o)
        {
            return ((Excel.LinkConfig)o).needpet;
        }
        static void set_needpet_0(ref object o, object v)
        {
            ((Excel.LinkConfig)o).needpet = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_bufflist_1(ref object o)
        {
            return ((Excel.LinkConfig)o).bufflist;
        }
        static void set_bufflist_1(ref object o, object v)
        {
            ((Excel.LinkConfig)o).bufflist = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_unlocktip_2(ref object o)
        {
            return ((Excel.LinkConfig)o).unlocktip;
        }
        static void set_unlocktip_2(ref object o, object v)
        {
            ((Excel.LinkConfig)o).unlocktip = (System.Int32)v;
        }
        static object get_petpos_3(ref object o)
        {
            return ((Excel.LinkConfig)o).petpos;
        }
        static void set_petpos_3(ref object o, object v)
        {
            ((Excel.LinkConfig)o).petpos = (System.Collections.Generic.List<System.Collections.Generic.List<System.Single>>)v;
        }
        static object get_peticons_4(ref object o)
        {
            return ((Excel.LinkConfig)o).peticons;
        }
        static void set_peticons_4(ref object o, object v)
        {
            ((Excel.LinkConfig)o).peticons = (System.Collections.Generic.List<System.String>)v;
        }
        static object get_bgicon_5(ref object o)
        {
            return ((Excel.LinkConfig)o).bgicon;
        }
        static void set_bgicon_5(ref object o, object v)
        {
            ((Excel.LinkConfig)o).bgicon = (System.String)v;
        }
        static object get_name_6(ref object o)
        {
            return ((Excel.LinkConfig)o).name;
        }
        static void set_name_6(ref object o, object v)
        {
            ((Excel.LinkConfig)o).name = (System.Int32)v;
        }
        static object get_lvlfightfactor_7(ref object o)
        {
            return ((Excel.LinkConfig)o).lvlfightfactor;
        }
        static void set_lvlfightfactor_7(ref object o, object v)
        {
            ((Excel.LinkConfig)o).lvlfightfactor = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_fixfight_8(ref object o)
        {
            return ((Excel.LinkConfig)o).fixfight;
        }
        static void set_fixfight_8(ref object o, object v)
        {
            ((Excel.LinkConfig)o).fixfight = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_id_9(ref object o)
        {
            return ((Excel.LinkConfig)o).id;
        }
        static void set_id_9(ref object o, object v)
        {
            ((Excel.LinkConfig)o).id = (System.Int32)v;
        }


    }
}
