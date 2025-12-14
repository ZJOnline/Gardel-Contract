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
    unsafe class Excel_Plot_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.Plot);

            field = type.GetField("nextplotidlist", flag);
            app.RegisterCLRFieldGetter(field, get_nextplotidlist_0);
            app.RegisterCLRFieldSetter(field, set_nextplotidlist_0);
            field = type.GetField("type", flag);
            app.RegisterCLRFieldGetter(field, get_type_1);
            app.RegisterCLRFieldSetter(field, set_type_1);
            field = type.GetField("name", flag);
            app.RegisterCLRFieldGetter(field, get_name_2);
            app.RegisterCLRFieldSetter(field, set_name_2);
            field = type.GetField("anim", flag);
            app.RegisterCLRFieldGetter(field, get_anim_3);
            app.RegisterCLRFieldSetter(field, set_anim_3);
            field = type.GetField("branchlist", flag);
            app.RegisterCLRFieldGetter(field, get_branchlist_4);
            app.RegisterCLRFieldSetter(field, set_branchlist_4);
            field = type.GetField("showimage", flag);
            app.RegisterCLRFieldGetter(field, get_showimage_5);
            app.RegisterCLRFieldSetter(field, set_showimage_5);
            field = type.GetField("plotres", flag);
            app.RegisterCLRFieldGetter(field, get_plotres_6);
            app.RegisterCLRFieldSetter(field, set_plotres_6);
            field = type.GetField("image", flag);
            app.RegisterCLRFieldGetter(field, get_image_7);
            app.RegisterCLRFieldSetter(field, set_image_7);


        }



        static object get_nextplotidlist_0(ref object o)
        {
            return ((Excel.Plot)o).nextplotidlist;
        }
        static void set_nextplotidlist_0(ref object o, object v)
        {
            ((Excel.Plot)o).nextplotidlist = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_type_1(ref object o)
        {
            return ((Excel.Plot)o).type;
        }
        static void set_type_1(ref object o, object v)
        {
            ((Excel.Plot)o).type = (System.Int32)v;
        }
        static object get_name_2(ref object o)
        {
            return ((Excel.Plot)o).name;
        }
        static void set_name_2(ref object o, object v)
        {
            ((Excel.Plot)o).name = (System.Int32)v;
        }
        static object get_anim_3(ref object o)
        {
            return ((Excel.Plot)o).anim;
        }
        static void set_anim_3(ref object o, object v)
        {
            ((Excel.Plot)o).anim = (System.Int32)v;
        }
        static object get_branchlist_4(ref object o)
        {
            return ((Excel.Plot)o).branchlist;
        }
        static void set_branchlist_4(ref object o, object v)
        {
            ((Excel.Plot)o).branchlist = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_showimage_5(ref object o)
        {
            return ((Excel.Plot)o).showimage;
        }
        static void set_showimage_5(ref object o, object v)
        {
            ((Excel.Plot)o).showimage = (System.String)v;
        }
        static object get_plotres_6(ref object o)
        {
            return ((Excel.Plot)o).plotres;
        }
        static void set_plotres_6(ref object o, object v)
        {
            ((Excel.Plot)o).plotres = (System.Int32)v;
        }
        static object get_image_7(ref object o)
        {
            return ((Excel.Plot)o).image;
        }
        static void set_image_7(ref object o, object v)
        {
            ((Excel.Plot)o).image = (System.String)v;
        }


    }
}
