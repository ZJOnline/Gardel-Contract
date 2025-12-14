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
    unsafe class Excel_MainLineCheckPoint_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.MainLineCheckPoint);

            field = type.GetField("type", flag);
            app.RegisterCLRFieldGetter(field, get_type_0);
            app.RegisterCLRFieldSetter(field, set_type_0);
            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_1);
            app.RegisterCLRFieldSetter(field, set_id_1);
            field = type.GetField("effect", flag);
            app.RegisterCLRFieldGetter(field, get_effect_2);
            app.RegisterCLRFieldSetter(field, set_effect_2);
            field = type.GetField("nodelist", flag);
            app.RegisterCLRFieldGetter(field, get_nodelist_3);
            app.RegisterCLRFieldSetter(field, set_nodelist_3);
            field = type.GetField("correctorder", flag);
            app.RegisterCLRFieldGetter(field, get_correctorder_4);
            app.RegisterCLRFieldSetter(field, set_correctorder_4);
            field = type.GetField("passeffect", flag);
            app.RegisterCLRFieldGetter(field, get_passeffect_5);
            app.RegisterCLRFieldSetter(field, set_passeffect_5);
            field = type.GetField("aftercheckpoint", flag);
            app.RegisterCLRFieldGetter(field, get_aftercheckpoint_6);
            app.RegisterCLRFieldSetter(field, set_aftercheckpoint_6);
            field = type.GetField("mainlinemissionid", flag);
            app.RegisterCLRFieldGetter(field, get_mainlinemissionid_7);
            app.RegisterCLRFieldSetter(field, set_mainlinemissionid_7);
            field = type.GetField("unlocklv", flag);
            app.RegisterCLRFieldGetter(field, get_unlocklv_8);
            app.RegisterCLRFieldSetter(field, set_unlocklv_8);
            field = type.GetField("isthelastpoint", flag);
            app.RegisterCLRFieldGetter(field, get_isthelastpoint_9);
            app.RegisterCLRFieldSetter(field, set_isthelastpoint_9);


        }



        static object get_type_0(ref object o)
        {
            return ((Excel.MainLineCheckPoint)o).type;
        }
        static void set_type_0(ref object o, object v)
        {
            ((Excel.MainLineCheckPoint)o).type = (System.Int32)v;
        }
        static object get_id_1(ref object o)
        {
            return ((Excel.MainLineCheckPoint)o).id;
        }
        static void set_id_1(ref object o, object v)
        {
            ((Excel.MainLineCheckPoint)o).id = (System.Int32)v;
        }
        static object get_effect_2(ref object o)
        {
            return ((Excel.MainLineCheckPoint)o).effect;
        }
        static void set_effect_2(ref object o, object v)
        {
            ((Excel.MainLineCheckPoint)o).effect = (System.String)v;
        }
        static object get_nodelist_3(ref object o)
        {
            return ((Excel.MainLineCheckPoint)o).nodelist;
        }
        static void set_nodelist_3(ref object o, object v)
        {
            ((Excel.MainLineCheckPoint)o).nodelist = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_correctorder_4(ref object o)
        {
            return ((Excel.MainLineCheckPoint)o).correctorder;
        }
        static void set_correctorder_4(ref object o, object v)
        {
            ((Excel.MainLineCheckPoint)o).correctorder = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_passeffect_5(ref object o)
        {
            return ((Excel.MainLineCheckPoint)o).passeffect;
        }
        static void set_passeffect_5(ref object o, object v)
        {
            ((Excel.MainLineCheckPoint)o).passeffect = (System.String)v;
        }
        static object get_aftercheckpoint_6(ref object o)
        {
            return ((Excel.MainLineCheckPoint)o).aftercheckpoint;
        }
        static void set_aftercheckpoint_6(ref object o, object v)
        {
            ((Excel.MainLineCheckPoint)o).aftercheckpoint = (System.Int32)v;
        }
        static object get_mainlinemissionid_7(ref object o)
        {
            return ((Excel.MainLineCheckPoint)o).mainlinemissionid;
        }
        static void set_mainlinemissionid_7(ref object o, object v)
        {
            ((Excel.MainLineCheckPoint)o).mainlinemissionid = (System.Int32)v;
        }
        static object get_unlocklv_8(ref object o)
        {
            return ((Excel.MainLineCheckPoint)o).unlocklv;
        }
        static void set_unlocklv_8(ref object o, object v)
        {
            ((Excel.MainLineCheckPoint)o).unlocklv = (System.Int32)v;
        }
        static object get_isthelastpoint_9(ref object o)
        {
            return ((Excel.MainLineCheckPoint)o).isthelastpoint;
        }
        static void set_isthelastpoint_9(ref object o, object v)
        {
            ((Excel.MainLineCheckPoint)o).isthelastpoint = (System.Boolean)v;
        }


    }
}
