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
    unsafe class Excel_TitleSytemConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.TitleSytemConfig);

            field = type.GetField("name", flag);
            app.RegisterCLRFieldGetter(field, get_name_0);
            app.RegisterCLRFieldSetter(field, set_name_0);
            field = type.GetField("bg", flag);
            app.RegisterCLRFieldGetter(field, get_bg_1);
            app.RegisterCLRFieldSetter(field, set_bg_1);
            field = type.GetField("outlinecolor", flag);
            app.RegisterCLRFieldGetter(field, get_outlinecolor_2);
            app.RegisterCLRFieldSetter(field, set_outlinecolor_2);
            field = type.GetField("topcolor", flag);
            app.RegisterCLRFieldGetter(field, get_topcolor_3);
            app.RegisterCLRFieldSetter(field, set_topcolor_3);
            field = type.GetField("bottomcolor", flag);
            app.RegisterCLRFieldGetter(field, get_bottomcolor_4);
            app.RegisterCLRFieldSetter(field, set_bottomcolor_4);


        }



        static object get_name_0(ref object o)
        {
            return ((Excel.TitleSytemConfig)o).name;
        }
        static void set_name_0(ref object o, object v)
        {
            ((Excel.TitleSytemConfig)o).name = (System.Int32)v;
        }
        static object get_bg_1(ref object o)
        {
            return ((Excel.TitleSytemConfig)o).bg;
        }
        static void set_bg_1(ref object o, object v)
        {
            ((Excel.TitleSytemConfig)o).bg = (System.String)v;
        }
        static object get_outlinecolor_2(ref object o)
        {
            return ((Excel.TitleSytemConfig)o).outlinecolor;
        }
        static void set_outlinecolor_2(ref object o, object v)
        {
            ((Excel.TitleSytemConfig)o).outlinecolor = (System.String)v;
        }
        static object get_topcolor_3(ref object o)
        {
            return ((Excel.TitleSytemConfig)o).topcolor;
        }
        static void set_topcolor_3(ref object o, object v)
        {
            ((Excel.TitleSytemConfig)o).topcolor = (System.String)v;
        }
        static object get_bottomcolor_4(ref object o)
        {
            return ((Excel.TitleSytemConfig)o).bottomcolor;
        }
        static void set_bottomcolor_4(ref object o, object v)
        {
            ((Excel.TitleSytemConfig)o).bottomcolor = (System.String)v;
        }


    }
}
