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
    unsafe class Excel_ResourceCopyConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.ResourceCopyConfig);

            field = type.GetField("copyname", flag);
            app.RegisterCLRFieldGetter(field, get_copyname_0);
            app.RegisterCLRFieldSetter(field, set_copyname_0);
            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_1);
            app.RegisterCLRFieldSetter(field, set_id_1);
            field = type.GetField("challengetimes", flag);
            app.RegisterCLRFieldGetter(field, get_challengetimes_2);
            app.RegisterCLRFieldSetter(field, set_challengetimes_2);
            field = type.GetField("buytimesconsume", flag);
            app.RegisterCLRFieldGetter(field, get_buytimesconsume_3);
            app.RegisterCLRFieldSetter(field, set_buytimesconsume_3);
            field = type.GetField("showreward", flag);
            app.RegisterCLRFieldGetter(field, get_showreward_4);
            app.RegisterCLRFieldSetter(field, set_showreward_4);
            field = type.GetField("textcolor", flag);
            app.RegisterCLRFieldGetter(field, get_textcolor_5);
            app.RegisterCLRFieldSetter(field, set_textcolor_5);
            field = type.GetField("res", flag);
            app.RegisterCLRFieldGetter(field, get_res_6);
            app.RegisterCLRFieldSetter(field, set_res_6);
            field = type.GetField("effect", flag);
            app.RegisterCLRFieldGetter(field, get_effect_7);
            app.RegisterCLRFieldSetter(field, set_effect_7);


        }



        static object get_copyname_0(ref object o)
        {
            return ((Excel.ResourceCopyConfig)o).copyname;
        }
        static void set_copyname_0(ref object o, object v)
        {
            ((Excel.ResourceCopyConfig)o).copyname = (System.Int32)v;
        }
        static object get_id_1(ref object o)
        {
            return ((Excel.ResourceCopyConfig)o).id;
        }
        static void set_id_1(ref object o, object v)
        {
            ((Excel.ResourceCopyConfig)o).id = (System.Int32)v;
        }
        static object get_challengetimes_2(ref object o)
        {
            return ((Excel.ResourceCopyConfig)o).challengetimes;
        }
        static void set_challengetimes_2(ref object o, object v)
        {
            ((Excel.ResourceCopyConfig)o).challengetimes = (System.Int32)v;
        }
        static object get_buytimesconsume_3(ref object o)
        {
            return ((Excel.ResourceCopyConfig)o).buytimesconsume;
        }
        static void set_buytimesconsume_3(ref object o, object v)
        {
            ((Excel.ResourceCopyConfig)o).buytimesconsume = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_showreward_4(ref object o)
        {
            return ((Excel.ResourceCopyConfig)o).showreward;
        }
        static void set_showreward_4(ref object o, object v)
        {
            ((Excel.ResourceCopyConfig)o).showreward = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_textcolor_5(ref object o)
        {
            return ((Excel.ResourceCopyConfig)o).textcolor;
        }
        static void set_textcolor_5(ref object o, object v)
        {
            ((Excel.ResourceCopyConfig)o).textcolor = (System.String)v;
        }
        static object get_res_6(ref object o)
        {
            return ((Excel.ResourceCopyConfig)o).res;
        }
        static void set_res_6(ref object o, object v)
        {
            ((Excel.ResourceCopyConfig)o).res = (System.String)v;
        }
        static object get_effect_7(ref object o)
        {
            return ((Excel.ResourceCopyConfig)o).effect;
        }
        static void set_effect_7(ref object o, object v)
        {
            ((Excel.ResourceCopyConfig)o).effect = (System.String)v;
        }


    }
}
