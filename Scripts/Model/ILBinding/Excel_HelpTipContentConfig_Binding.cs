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
    unsafe class Excel_HelpTipContentConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.HelpTipContentConfig);

            field = type.GetField("level", flag);
            app.RegisterCLRFieldGetter(field, get_level_0);
            app.RegisterCLRFieldSetter(field, set_level_0);
            field = type.GetField("pictureid", flag);
            app.RegisterCLRFieldGetter(field, get_pictureid_1);
            app.RegisterCLRFieldSetter(field, set_pictureid_1);
            field = type.GetField("fontsize", flag);
            app.RegisterCLRFieldGetter(field, get_fontsize_2);
            app.RegisterCLRFieldSetter(field, set_fontsize_2);
            field = type.GetField("fontinlinespacing", flag);
            app.RegisterCLRFieldGetter(field, get_fontinlinespacing_3);
            app.RegisterCLRFieldSetter(field, set_fontinlinespacing_3);
            field = type.GetField("prefix", flag);
            app.RegisterCLRFieldGetter(field, get_prefix_4);
            app.RegisterCLRFieldSetter(field, set_prefix_4);
            field = type.GetField("textcontent", flag);
            app.RegisterCLRFieldGetter(field, get_textcontent_5);
            app.RegisterCLRFieldSetter(field, set_textcontent_5);
            field = type.GetField("picturesize", flag);
            app.RegisterCLRFieldGetter(field, get_picturesize_6);
            app.RegisterCLRFieldSetter(field, set_picturesize_6);
            field = type.GetField("rowspacint", flag);
            app.RegisterCLRFieldGetter(field, get_rowspacint_7);
            app.RegisterCLRFieldSetter(field, set_rowspacint_7);


        }



        static object get_level_0(ref object o)
        {
            return ((Excel.HelpTipContentConfig)o).level;
        }
        static void set_level_0(ref object o, object v)
        {
            ((Excel.HelpTipContentConfig)o).level = (System.Int32)v;
        }
        static object get_pictureid_1(ref object o)
        {
            return ((Excel.HelpTipContentConfig)o).pictureid;
        }
        static void set_pictureid_1(ref object o, object v)
        {
            ((Excel.HelpTipContentConfig)o).pictureid = (System.String)v;
        }
        static object get_fontsize_2(ref object o)
        {
            return ((Excel.HelpTipContentConfig)o).fontsize;
        }
        static void set_fontsize_2(ref object o, object v)
        {
            ((Excel.HelpTipContentConfig)o).fontsize = (System.Int32)v;
        }
        static object get_fontinlinespacing_3(ref object o)
        {
            return ((Excel.HelpTipContentConfig)o).fontinlinespacing;
        }
        static void set_fontinlinespacing_3(ref object o, object v)
        {
            ((Excel.HelpTipContentConfig)o).fontinlinespacing = (System.Single)v;
        }
        static object get_prefix_4(ref object o)
        {
            return ((Excel.HelpTipContentConfig)o).prefix;
        }
        static void set_prefix_4(ref object o, object v)
        {
            ((Excel.HelpTipContentConfig)o).prefix = (System.Int32)v;
        }
        static object get_textcontent_5(ref object o)
        {
            return ((Excel.HelpTipContentConfig)o).textcontent;
        }
        static void set_textcontent_5(ref object o, object v)
        {
            ((Excel.HelpTipContentConfig)o).textcontent = (System.Int32)v;
        }
        static object get_picturesize_6(ref object o)
        {
            return ((Excel.HelpTipContentConfig)o).picturesize;
        }
        static void set_picturesize_6(ref object o, object v)
        {
            ((Excel.HelpTipContentConfig)o).picturesize = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_rowspacint_7(ref object o)
        {
            return ((Excel.HelpTipContentConfig)o).rowspacint;
        }
        static void set_rowspacint_7(ref object o, object v)
        {
            ((Excel.HelpTipContentConfig)o).rowspacint = (System.Int32)v;
        }


    }
}
