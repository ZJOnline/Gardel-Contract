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
    unsafe class Excel_BuffDisplayCfg_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.BuffDisplayCfg);

            field = type.GetField("desc", flag);
            app.RegisterCLRFieldGetter(field, get_desc_0);
            app.RegisterCLRFieldSetter(field, set_desc_0);
            field = type.GetField("icontop", flag);
            app.RegisterCLRFieldGetter(field, get_icontop_1);
            app.RegisterCLRFieldSetter(field, set_icontop_1);
            field = type.GetField("name", flag);
            app.RegisterCLRFieldGetter(field, get_name_2);
            app.RegisterCLRFieldSetter(field, set_name_2);
            field = type.GetField("isshowinfight", flag);
            app.RegisterCLRFieldGetter(field, get_isshowinfight_3);
            app.RegisterCLRFieldSetter(field, set_isshowinfight_3);
            field = type.GetField("iconbottom", flag);
            app.RegisterCLRFieldGetter(field, get_iconbottom_4);
            app.RegisterCLRFieldSetter(field, set_iconbottom_4);
            field = type.GetField("number", flag);
            app.RegisterCLRFieldGetter(field, get_number_5);
            app.RegisterCLRFieldSetter(field, set_number_5);
            field = type.GetField("uiicon", flag);
            app.RegisterCLRFieldGetter(field, get_uiicon_6);
            app.RegisterCLRFieldSetter(field, set_uiicon_6);
            field = type.GetField("grade", flag);
            app.RegisterCLRFieldGetter(field, get_grade_7);
            app.RegisterCLRFieldSetter(field, set_grade_7);


        }



        static object get_desc_0(ref object o)
        {
            return ((Excel.BuffDisplayCfg)o).desc;
        }
        static void set_desc_0(ref object o, object v)
        {
            ((Excel.BuffDisplayCfg)o).desc = (System.Int32)v;
        }
        static object get_icontop_1(ref object o)
        {
            return ((Excel.BuffDisplayCfg)o).icontop;
        }
        static void set_icontop_1(ref object o, object v)
        {
            ((Excel.BuffDisplayCfg)o).icontop = (System.String)v;
        }
        static object get_name_2(ref object o)
        {
            return ((Excel.BuffDisplayCfg)o).name;
        }
        static void set_name_2(ref object o, object v)
        {
            ((Excel.BuffDisplayCfg)o).name = (System.Int32)v;
        }
        static object get_isshowinfight_3(ref object o)
        {
            return ((Excel.BuffDisplayCfg)o).isshowinfight;
        }
        static void set_isshowinfight_3(ref object o, object v)
        {
            ((Excel.BuffDisplayCfg)o).isshowinfight = (System.Boolean)v;
        }
        static object get_iconbottom_4(ref object o)
        {
            return ((Excel.BuffDisplayCfg)o).iconbottom;
        }
        static void set_iconbottom_4(ref object o, object v)
        {
            ((Excel.BuffDisplayCfg)o).iconbottom = (System.String)v;
        }
        static object get_number_5(ref object o)
        {
            return ((Excel.BuffDisplayCfg)o).number;
        }
        static void set_number_5(ref object o, object v)
        {
            ((Excel.BuffDisplayCfg)o).number = (System.Int32)v;
        }
        static object get_uiicon_6(ref object o)
        {
            return ((Excel.BuffDisplayCfg)o).uiicon;
        }
        static void set_uiicon_6(ref object o, object v)
        {
            ((Excel.BuffDisplayCfg)o).uiicon = (System.String)v;
        }
        static object get_grade_7(ref object o)
        {
            return ((Excel.BuffDisplayCfg)o).grade;
        }
        static void set_grade_7(ref object o, object v)
        {
            ((Excel.BuffDisplayCfg)o).grade = (System.Int32)v;
        }


    }
}
