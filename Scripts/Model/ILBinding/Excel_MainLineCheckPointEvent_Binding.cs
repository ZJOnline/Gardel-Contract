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
    unsafe class Excel_MainLineCheckPointEvent_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.MainLineCheckPointEvent);

            field = type.GetField("effectname", flag);
            app.RegisterCLRFieldGetter(field, get_effectname_0);
            app.RegisterCLRFieldSetter(field, set_effectname_0);
            field = type.GetField("posxy", flag);
            app.RegisterCLRFieldGetter(field, get_posxy_1);
            app.RegisterCLRFieldSetter(field, set_posxy_1);
            field = type.GetField("effecttime", flag);
            app.RegisterCLRFieldGetter(field, get_effecttime_2);
            app.RegisterCLRFieldSetter(field, set_effecttime_2);
            field = type.GetField("isfront", flag);
            app.RegisterCLRFieldGetter(field, get_isfront_3);
            app.RegisterCLRFieldSetter(field, set_isfront_3);
            field = type.GetField("parameter", flag);
            app.RegisterCLRFieldGetter(field, get_parameter_4);
            app.RegisterCLRFieldSetter(field, set_parameter_4);
            field = type.GetField("ismove", flag);
            app.RegisterCLRFieldGetter(field, get_ismove_5);
            app.RegisterCLRFieldSetter(field, set_ismove_5);
            field = type.GetField("playtime", flag);
            app.RegisterCLRFieldGetter(field, get_playtime_6);
            app.RegisterCLRFieldSetter(field, set_playtime_6);
            field = type.GetField("effecttype", flag);
            app.RegisterCLRFieldGetter(field, get_effecttype_7);
            app.RegisterCLRFieldSetter(field, set_effecttype_7);
            field = type.GetField("spinepos", flag);
            app.RegisterCLRFieldGetter(field, get_spinepos_8);
            app.RegisterCLRFieldSetter(field, set_spinepos_8);
            field = type.GetField("playtime2", flag);
            app.RegisterCLRFieldGetter(field, get_playtime2_9);
            app.RegisterCLRFieldSetter(field, set_playtime2_9);
            field = type.GetField("endname", flag);
            app.RegisterCLRFieldGetter(field, get_endname_10);
            app.RegisterCLRFieldSetter(field, set_endname_10);
            field = type.GetField("recoveryeffect", flag);
            app.RegisterCLRFieldGetter(field, get_recoveryeffect_11);
            app.RegisterCLRFieldSetter(field, set_recoveryeffect_11);
            field = type.GetField("transitioneffect", flag);
            app.RegisterCLRFieldGetter(field, get_transitioneffect_12);
            app.RegisterCLRFieldSetter(field, set_transitioneffect_12);
            field = type.GetField("transitiontime", flag);
            app.RegisterCLRFieldGetter(field, get_transitiontime_13);
            app.RegisterCLRFieldSetter(field, set_transitiontime_13);
            field = type.GetField("effectcondition", flag);
            app.RegisterCLRFieldGetter(field, get_effectcondition_14);
            app.RegisterCLRFieldSetter(field, set_effectcondition_14);
            field = type.GetField("mapid", flag);
            app.RegisterCLRFieldGetter(field, get_mapid_15);
            app.RegisterCLRFieldSetter(field, set_mapid_15);


        }



        static object get_effectname_0(ref object o)
        {
            return ((Excel.MainLineCheckPointEvent)o).effectname;
        }
        static void set_effectname_0(ref object o, object v)
        {
            ((Excel.MainLineCheckPointEvent)o).effectname = (System.String)v;
        }
        static object get_posxy_1(ref object o)
        {
            return ((Excel.MainLineCheckPointEvent)o).posxy;
        }
        static void set_posxy_1(ref object o, object v)
        {
            ((Excel.MainLineCheckPointEvent)o).posxy = (System.String)v;
        }
        static object get_effecttime_2(ref object o)
        {
            return ((Excel.MainLineCheckPointEvent)o).effecttime;
        }
        static void set_effecttime_2(ref object o, object v)
        {
            ((Excel.MainLineCheckPointEvent)o).effecttime = (System.Single)v;
        }
        static object get_isfront_3(ref object o)
        {
            return ((Excel.MainLineCheckPointEvent)o).isfront;
        }
        static void set_isfront_3(ref object o, object v)
        {
            ((Excel.MainLineCheckPointEvent)o).isfront = (System.Boolean)v;
        }
        static object get_parameter_4(ref object o)
        {
            return ((Excel.MainLineCheckPointEvent)o).parameter;
        }
        static void set_parameter_4(ref object o, object v)
        {
            ((Excel.MainLineCheckPointEvent)o).parameter = (System.String)v;
        }
        static object get_ismove_5(ref object o)
        {
            return ((Excel.MainLineCheckPointEvent)o).ismove;
        }
        static void set_ismove_5(ref object o, object v)
        {
            ((Excel.MainLineCheckPointEvent)o).ismove = (System.Boolean)v;
        }
        static object get_playtime_6(ref object o)
        {
            return ((Excel.MainLineCheckPointEvent)o).playtime;
        }
        static void set_playtime_6(ref object o, object v)
        {
            ((Excel.MainLineCheckPointEvent)o).playtime = (System.Int32)v;
        }
        static object get_effecttype_7(ref object o)
        {
            return ((Excel.MainLineCheckPointEvent)o).effecttype;
        }
        static void set_effecttype_7(ref object o, object v)
        {
            ((Excel.MainLineCheckPointEvent)o).effecttype = (System.Int32)v;
        }
        static object get_spinepos_8(ref object o)
        {
            return ((Excel.MainLineCheckPointEvent)o).spinepos;
        }
        static void set_spinepos_8(ref object o, object v)
        {
            ((Excel.MainLineCheckPointEvent)o).spinepos = (System.String)v;
        }
        static object get_playtime2_9(ref object o)
        {
            return ((Excel.MainLineCheckPointEvent)o).playtime2;
        }
        static void set_playtime2_9(ref object o, object v)
        {
            ((Excel.MainLineCheckPointEvent)o).playtime2 = (System.Int32)v;
        }
        static object get_endname_10(ref object o)
        {
            return ((Excel.MainLineCheckPointEvent)o).endname;
        }
        static void set_endname_10(ref object o, object v)
        {
            ((Excel.MainLineCheckPointEvent)o).endname = (System.String)v;
        }
        static object get_recoveryeffect_11(ref object o)
        {
            return ((Excel.MainLineCheckPointEvent)o).recoveryeffect;
        }
        static void set_recoveryeffect_11(ref object o, object v)
        {
            ((Excel.MainLineCheckPointEvent)o).recoveryeffect = (System.String)v;
        }
        static object get_transitioneffect_12(ref object o)
        {
            return ((Excel.MainLineCheckPointEvent)o).transitioneffect;
        }
        static void set_transitioneffect_12(ref object o, object v)
        {
            ((Excel.MainLineCheckPointEvent)o).transitioneffect = (System.String)v;
        }
        static object get_transitiontime_13(ref object o)
        {
            return ((Excel.MainLineCheckPointEvent)o).transitiontime;
        }
        static void set_transitiontime_13(ref object o, object v)
        {
            ((Excel.MainLineCheckPointEvent)o).transitiontime = (System.Single)v;
        }
        static object get_effectcondition_14(ref object o)
        {
            return ((Excel.MainLineCheckPointEvent)o).effectcondition;
        }
        static void set_effectcondition_14(ref object o, object v)
        {
            ((Excel.MainLineCheckPointEvent)o).effectcondition = (System.Int32)v;
        }
        static object get_mapid_15(ref object o)
        {
            return ((Excel.MainLineCheckPointEvent)o).mapid;
        }
        static void set_mapid_15(ref object o, object v)
        {
            ((Excel.MainLineCheckPointEvent)o).mapid = (System.Int32)v;
        }


    }
}
