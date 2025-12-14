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
    unsafe class Excel_BraveChallengePoint_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.BraveChallengePoint);

            field = type.GetField("title", flag);
            app.RegisterCLRFieldGetter(field, get_title_0);
            app.RegisterCLRFieldSetter(field, set_title_0);
            field = type.GetField("windesc", flag);
            app.RegisterCLRFieldGetter(field, get_windesc_1);
            app.RegisterCLRFieldSetter(field, set_windesc_1);
            field = type.GetField("pointtype", flag);
            app.RegisterCLRFieldGetter(field, get_pointtype_2);
            app.RegisterCLRFieldSetter(field, set_pointtype_2);
            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_3);
            app.RegisterCLRFieldSetter(field, set_id_3);
            field = type.GetField("nodename", flag);
            app.RegisterCLRFieldGetter(field, get_nodename_4);
            app.RegisterCLRFieldSetter(field, set_nodename_4);
            field = type.GetField("smallicon", flag);
            app.RegisterCLRFieldGetter(field, get_smallicon_5);
            app.RegisterCLRFieldSetter(field, set_smallicon_5);
            field = type.GetField("bigicon", flag);
            app.RegisterCLRFieldGetter(field, get_bigicon_6);
            app.RegisterCLRFieldSetter(field, set_bigicon_6);
            field = type.GetField("effect", flag);
            app.RegisterCLRFieldGetter(field, get_effect_7);
            app.RegisterCLRFieldSetter(field, set_effect_7);


        }



        static object get_title_0(ref object o)
        {
            return ((Excel.BraveChallengePoint)o).title;
        }
        static void set_title_0(ref object o, object v)
        {
            ((Excel.BraveChallengePoint)o).title = (System.Int32)v;
        }
        static object get_windesc_1(ref object o)
        {
            return ((Excel.BraveChallengePoint)o).windesc;
        }
        static void set_windesc_1(ref object o, object v)
        {
            ((Excel.BraveChallengePoint)o).windesc = (System.Int32)v;
        }
        static object get_pointtype_2(ref object o)
        {
            return ((Excel.BraveChallengePoint)o).pointtype;
        }
        static void set_pointtype_2(ref object o, object v)
        {
            ((Excel.BraveChallengePoint)o).pointtype = (System.Int32)v;
        }
        static object get_id_3(ref object o)
        {
            return ((Excel.BraveChallengePoint)o).id;
        }
        static void set_id_3(ref object o, object v)
        {
            ((Excel.BraveChallengePoint)o).id = (System.Int32)v;
        }
        static object get_nodename_4(ref object o)
        {
            return ((Excel.BraveChallengePoint)o).nodename;
        }
        static void set_nodename_4(ref object o, object v)
        {
            ((Excel.BraveChallengePoint)o).nodename = (System.Int32)v;
        }
        static object get_smallicon_5(ref object o)
        {
            return ((Excel.BraveChallengePoint)o).smallicon;
        }
        static void set_smallicon_5(ref object o, object v)
        {
            ((Excel.BraveChallengePoint)o).smallicon = (System.Int32)v;
        }
        static object get_bigicon_6(ref object o)
        {
            return ((Excel.BraveChallengePoint)o).bigicon;
        }
        static void set_bigicon_6(ref object o, object v)
        {
            ((Excel.BraveChallengePoint)o).bigicon = (System.Int32)v;
        }
        static object get_effect_7(ref object o)
        {
            return ((Excel.BraveChallengePoint)o).effect;
        }
        static void set_effect_7(ref object o, object v)
        {
            ((Excel.BraveChallengePoint)o).effect = (System.Int32)v;
        }


    }
}
