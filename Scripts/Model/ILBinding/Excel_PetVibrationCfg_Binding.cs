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
    unsafe class Excel_PetVibrationCfg_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.PetVibrationCfg);

            field = type.GetField("name", flag);
            app.RegisterCLRFieldGetter(field, get_name_0);
            app.RegisterCLRFieldSetter(field, set_name_0);
            field = type.GetField("icon", flag);
            app.RegisterCLRFieldGetter(field, get_icon_1);
            app.RegisterCLRFieldSetter(field, set_icon_1);
            field = type.GetField("needpet", flag);
            app.RegisterCLRFieldGetter(field, get_needpet_2);
            app.RegisterCLRFieldSetter(field, set_needpet_2);
            field = type.GetField("bufflist", flag);
            app.RegisterCLRFieldGetter(field, get_bufflist_3);
            app.RegisterCLRFieldSetter(field, set_bufflist_3);
            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_4);
            app.RegisterCLRFieldSetter(field, set_id_4);


        }



        static object get_name_0(ref object o)
        {
            return ((Excel.PetVibrationCfg)o).name;
        }
        static void set_name_0(ref object o, object v)
        {
            ((Excel.PetVibrationCfg)o).name = (System.Int32)v;
        }
        static object get_icon_1(ref object o)
        {
            return ((Excel.PetVibrationCfg)o).icon;
        }
        static void set_icon_1(ref object o, object v)
        {
            ((Excel.PetVibrationCfg)o).icon = (System.String)v;
        }
        static object get_needpet_2(ref object o)
        {
            return ((Excel.PetVibrationCfg)o).needpet;
        }
        static void set_needpet_2(ref object o, object v)
        {
            ((Excel.PetVibrationCfg)o).needpet = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_bufflist_3(ref object o)
        {
            return ((Excel.PetVibrationCfg)o).bufflist;
        }
        static void set_bufflist_3(ref object o, object v)
        {
            ((Excel.PetVibrationCfg)o).bufflist = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_id_4(ref object o)
        {
            return ((Excel.PetVibrationCfg)o).id;
        }
        static void set_id_4(ref object o, object v)
        {
            ((Excel.PetVibrationCfg)o).id = (System.Int32)v;
        }


    }
}
