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
    unsafe class Excel_PetResonanceCfg_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.PetResonanceCfg);

            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_0);
            app.RegisterCLRFieldSetter(field, set_id_0);
            field = type.GetField("level", flag);
            app.RegisterCLRFieldGetter(field, get_level_1);
            app.RegisterCLRFieldSetter(field, set_level_1);
            field = type.GetField("needpet", flag);
            app.RegisterCLRFieldGetter(field, get_needpet_2);
            app.RegisterCLRFieldSetter(field, set_needpet_2);
            field = type.GetField("groupid", flag);
            app.RegisterCLRFieldGetter(field, get_groupid_3);
            app.RegisterCLRFieldSetter(field, set_groupid_3);
            field = type.GetField("tip", flag);
            app.RegisterCLRFieldGetter(field, get_tip_4);
            app.RegisterCLRFieldSetter(field, set_tip_4);


        }



        static object get_id_0(ref object o)
        {
            return ((Excel.PetResonanceCfg)o).id;
        }
        static void set_id_0(ref object o, object v)
        {
            ((Excel.PetResonanceCfg)o).id = (System.Int32)v;
        }
        static object get_level_1(ref object o)
        {
            return ((Excel.PetResonanceCfg)o).level;
        }
        static void set_level_1(ref object o, object v)
        {
            ((Excel.PetResonanceCfg)o).level = (System.Int32)v;
        }
        static object get_needpet_2(ref object o)
        {
            return ((Excel.PetResonanceCfg)o).needpet;
        }
        static void set_needpet_2(ref object o, object v)
        {
            ((Excel.PetResonanceCfg)o).needpet = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_groupid_3(ref object o)
        {
            return ((Excel.PetResonanceCfg)o).groupid;
        }
        static void set_groupid_3(ref object o, object v)
        {
            ((Excel.PetResonanceCfg)o).groupid = (System.Int32)v;
        }
        static object get_tip_4(ref object o)
        {
            return ((Excel.PetResonanceCfg)o).tip;
        }
        static void set_tip_4(ref object o, object v)
        {
            ((Excel.PetResonanceCfg)o).tip = (System.Int32)v;
        }


    }
}
