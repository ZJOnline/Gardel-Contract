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
    unsafe class Excel_UISetting_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.UISetting);

            field = type.GetField("permanentui", flag);
            app.RegisterCLRFieldGetter(field, get_permanentui_0);
            app.RegisterCLRFieldSetter(field, set_permanentui_0);
            field = type.GetField("exempthidewhenloading", flag);
            app.RegisterCLRFieldGetter(field, get_exempthidewhenloading_1);
            app.RegisterCLRFieldSetter(field, set_exempthidewhenloading_1);
            field = type.GetField("preloadlevel", flag);
            app.RegisterCLRFieldGetter(field, get_preloadlevel_2);
            app.RegisterCLRFieldSetter(field, set_preloadlevel_2);
            field = type.GetField("uiname", flag);
            app.RegisterCLRFieldGetter(field, get_uiname_3);
            app.RegisterCLRFieldSetter(field, set_uiname_3);


        }



        static object get_permanentui_0(ref object o)
        {
            return ((Excel.UISetting)o).permanentui;
        }
        static void set_permanentui_0(ref object o, object v)
        {
            ((Excel.UISetting)o).permanentui = (System.Boolean)v;
        }
        static object get_exempthidewhenloading_1(ref object o)
        {
            return ((Excel.UISetting)o).exempthidewhenloading;
        }
        static void set_exempthidewhenloading_1(ref object o, object v)
        {
            ((Excel.UISetting)o).exempthidewhenloading = (System.Boolean)v;
        }
        static object get_preloadlevel_2(ref object o)
        {
            return ((Excel.UISetting)o).preloadlevel;
        }
        static void set_preloadlevel_2(ref object o, object v)
        {
            ((Excel.UISetting)o).preloadlevel = (System.Int32)v;
        }
        static object get_uiname_3(ref object o)
        {
            return ((Excel.UISetting)o).uiname;
        }
        static void set_uiname_3(ref object o, object v)
        {
            ((Excel.UISetting)o).uiname = (System.String)v;
        }


    }
}
