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
    unsafe class Excel_RarityConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.RarityConfig);

            field = type.GetField("bgicon", flag);
            app.RegisterCLRFieldGetter(field, get_bgicon_0);
            app.RegisterCLRFieldSetter(field, set_bgicon_0);
            field = type.GetField("uncertainicon", flag);
            app.RegisterCLRFieldGetter(field, get_uncertainicon_1);
            app.RegisterCLRFieldSetter(field, set_uncertainicon_1);
            field = type.GetField("haloicon", flag);
            app.RegisterCLRFieldGetter(field, get_haloicon_2);
            app.RegisterCLRFieldSetter(field, set_haloicon_2);
            field = type.GetField("tagicon", flag);
            app.RegisterCLRFieldGetter(field, get_tagicon_3);
            app.RegisterCLRFieldSetter(field, set_tagicon_3);
            field = type.GetField("tag", flag);
            app.RegisterCLRFieldGetter(field, get_tag_4);
            app.RegisterCLRFieldSetter(field, set_tag_4);
            field = type.GetField("diammonicon", flag);
            app.RegisterCLRFieldGetter(field, get_diammonicon_5);
            app.RegisterCLRFieldSetter(field, set_diammonicon_5);
            field = type.GetField("namecolor", flag);
            app.RegisterCLRFieldGetter(field, get_namecolor_6);
            app.RegisterCLRFieldSetter(field, set_namecolor_6);
            field = type.GetField("ishigh", flag);
            app.RegisterCLRFieldGetter(field, get_ishigh_7);
            app.RegisterCLRFieldSetter(field, set_ishigh_7);
            field = type.GetField("bubblebg", flag);
            app.RegisterCLRFieldGetter(field, get_bubblebg_8);
            app.RegisterCLRFieldSetter(field, set_bubblebg_8);
            field = type.GetField("nopetcorebg", flag);
            app.RegisterCLRFieldGetter(field, get_nopetcorebg_9);
            app.RegisterCLRFieldSetter(field, set_nopetcorebg_9);
            field = type.GetField("petcorebg", flag);
            app.RegisterCLRFieldGetter(field, get_petcorebg_10);
            app.RegisterCLRFieldSetter(field, set_petcorebg_10);
            field = type.GetField("petcoredecoration", flag);
            app.RegisterCLRFieldGetter(field, get_petcoredecoration_11);
            app.RegisterCLRFieldSetter(field, set_petcoredecoration_11);
            field = type.GetField("drawcardbg", flag);
            app.RegisterCLRFieldGetter(field, get_drawcardbg_12);
            app.RegisterCLRFieldSetter(field, set_drawcardbg_12);
            field = type.GetField("fragmenticon", flag);
            app.RegisterCLRFieldGetter(field, get_fragmenticon_13);
            app.RegisterCLRFieldSetter(field, set_fragmenticon_13);
            field = type.GetField("key", flag);
            app.RegisterCLRFieldGetter(field, get_key_14);
            app.RegisterCLRFieldSetter(field, set_key_14);
            field = type.GetField("trainpackname", flag);
            app.RegisterCLRFieldGetter(field, get_trainpackname_15);
            app.RegisterCLRFieldSetter(field, set_trainpackname_15);


        }



        static object get_bgicon_0(ref object o)
        {
            return ((Excel.RarityConfig)o).bgicon;
        }
        static void set_bgicon_0(ref object o, object v)
        {
            ((Excel.RarityConfig)o).bgicon = (System.String)v;
        }
        static object get_uncertainicon_1(ref object o)
        {
            return ((Excel.RarityConfig)o).uncertainicon;
        }
        static void set_uncertainicon_1(ref object o, object v)
        {
            ((Excel.RarityConfig)o).uncertainicon = (System.String)v;
        }
        static object get_haloicon_2(ref object o)
        {
            return ((Excel.RarityConfig)o).haloicon;
        }
        static void set_haloicon_2(ref object o, object v)
        {
            ((Excel.RarityConfig)o).haloicon = (System.String)v;
        }
        static object get_tagicon_3(ref object o)
        {
            return ((Excel.RarityConfig)o).tagicon;
        }
        static void set_tagicon_3(ref object o, object v)
        {
            ((Excel.RarityConfig)o).tagicon = (System.String)v;
        }
        static object get_tag_4(ref object o)
        {
            return ((Excel.RarityConfig)o).tag;
        }
        static void set_tag_4(ref object o, object v)
        {
            ((Excel.RarityConfig)o).tag = (System.Int32)v;
        }
        static object get_diammonicon_5(ref object o)
        {
            return ((Excel.RarityConfig)o).diammonicon;
        }
        static void set_diammonicon_5(ref object o, object v)
        {
            ((Excel.RarityConfig)o).diammonicon = (System.String)v;
        }
        static object get_namecolor_6(ref object o)
        {
            return ((Excel.RarityConfig)o).namecolor;
        }
        static void set_namecolor_6(ref object o, object v)
        {
            ((Excel.RarityConfig)o).namecolor = (System.String)v;
        }
        static object get_ishigh_7(ref object o)
        {
            return ((Excel.RarityConfig)o).ishigh;
        }
        static void set_ishigh_7(ref object o, object v)
        {
            ((Excel.RarityConfig)o).ishigh = (System.Boolean)v;
        }
        static object get_bubblebg_8(ref object o)
        {
            return ((Excel.RarityConfig)o).bubblebg;
        }
        static void set_bubblebg_8(ref object o, object v)
        {
            ((Excel.RarityConfig)o).bubblebg = (System.String)v;
        }
        static object get_nopetcorebg_9(ref object o)
        {
            return ((Excel.RarityConfig)o).nopetcorebg;
        }
        static void set_nopetcorebg_9(ref object o, object v)
        {
            ((Excel.RarityConfig)o).nopetcorebg = (System.String)v;
        }
        static object get_petcorebg_10(ref object o)
        {
            return ((Excel.RarityConfig)o).petcorebg;
        }
        static void set_petcorebg_10(ref object o, object v)
        {
            ((Excel.RarityConfig)o).petcorebg = (System.String)v;
        }
        static object get_petcoredecoration_11(ref object o)
        {
            return ((Excel.RarityConfig)o).petcoredecoration;
        }
        static void set_petcoredecoration_11(ref object o, object v)
        {
            ((Excel.RarityConfig)o).petcoredecoration = (System.String)v;
        }
        static object get_drawcardbg_12(ref object o)
        {
            return ((Excel.RarityConfig)o).drawcardbg;
        }
        static void set_drawcardbg_12(ref object o, object v)
        {
            ((Excel.RarityConfig)o).drawcardbg = (System.String)v;
        }
        static object get_fragmenticon_13(ref object o)
        {
            return ((Excel.RarityConfig)o).fragmenticon;
        }
        static void set_fragmenticon_13(ref object o, object v)
        {
            ((Excel.RarityConfig)o).fragmenticon = (System.String)v;
        }
        static object get_key_14(ref object o)
        {
            return ((Excel.RarityConfig)o).key;
        }
        static void set_key_14(ref object o, object v)
        {
            ((Excel.RarityConfig)o).key = (System.Int32)v;
        }
        static object get_trainpackname_15(ref object o)
        {
            return ((Excel.RarityConfig)o).trainpackname;
        }
        static void set_trainpackname_15(ref object o, object v)
        {
            ((Excel.RarityConfig)o).trainpackname = (System.Int32)v;
        }


    }
}
