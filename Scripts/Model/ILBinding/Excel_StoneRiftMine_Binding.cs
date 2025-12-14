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
    unsafe class Excel_StoneRiftMine_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.StoneRiftMine);

            field = type.GetField("type", flag);
            app.RegisterCLRFieldGetter(field, get_type_0);
            app.RegisterCLRFieldSetter(field, set_type_0);
            field = type.GetField("output", flag);
            app.RegisterCLRFieldGetter(field, get_output_1);
            app.RegisterCLRFieldSetter(field, set_output_1);
            field = type.GetField("unlockdesc", flag);
            app.RegisterCLRFieldGetter(field, get_unlockdesc_2);
            app.RegisterCLRFieldSetter(field, set_unlockdesc_2);
            field = type.GetField("unlockcondition", flag);
            app.RegisterCLRFieldGetter(field, get_unlockcondition_3);
            app.RegisterCLRFieldSetter(field, set_unlockcondition_3);
            field = type.GetField("unlockconsume", flag);
            app.RegisterCLRFieldGetter(field, get_unlockconsume_4);
            app.RegisterCLRFieldSetter(field, set_unlockconsume_4);
            field = type.GetField("resname", flag);
            app.RegisterCLRFieldGetter(field, get_resname_5);
            app.RegisterCLRFieldSetter(field, set_resname_5);
            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_6);
            app.RegisterCLRFieldSetter(field, set_id_6);
            field = type.GetField("name", flag);
            app.RegisterCLRFieldGetter(field, get_name_7);
            app.RegisterCLRFieldSetter(field, set_name_7);


        }



        static object get_type_0(ref object o)
        {
            return ((Excel.StoneRiftMine)o).type;
        }
        static void set_type_0(ref object o, object v)
        {
            ((Excel.StoneRiftMine)o).type = (System.Int32)v;
        }
        static object get_output_1(ref object o)
        {
            return ((Excel.StoneRiftMine)o).output;
        }
        static void set_output_1(ref object o, object v)
        {
            ((Excel.StoneRiftMine)o).output = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_unlockdesc_2(ref object o)
        {
            return ((Excel.StoneRiftMine)o).unlockdesc;
        }
        static void set_unlockdesc_2(ref object o, object v)
        {
            ((Excel.StoneRiftMine)o).unlockdesc = (System.Int32)v;
        }
        static object get_unlockcondition_3(ref object o)
        {
            return ((Excel.StoneRiftMine)o).unlockcondition;
        }
        static void set_unlockcondition_3(ref object o, object v)
        {
            ((Excel.StoneRiftMine)o).unlockcondition = (System.Int32)v;
        }
        static object get_unlockconsume_4(ref object o)
        {
            return ((Excel.StoneRiftMine)o).unlockconsume;
        }
        static void set_unlockconsume_4(ref object o, object v)
        {
            ((Excel.StoneRiftMine)o).unlockconsume = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_resname_5(ref object o)
        {
            return ((Excel.StoneRiftMine)o).resname;
        }
        static void set_resname_5(ref object o, object v)
        {
            ((Excel.StoneRiftMine)o).resname = (System.String)v;
        }
        static object get_id_6(ref object o)
        {
            return ((Excel.StoneRiftMine)o).id;
        }
        static void set_id_6(ref object o, object v)
        {
            ((Excel.StoneRiftMine)o).id = (System.Int32)v;
        }
        static object get_name_7(ref object o)
        {
            return ((Excel.StoneRiftMine)o).name;
        }
        static void set_name_7(ref object o, object v)
        {
            ((Excel.StoneRiftMine)o).name = (System.Int32)v;
        }


    }
}
