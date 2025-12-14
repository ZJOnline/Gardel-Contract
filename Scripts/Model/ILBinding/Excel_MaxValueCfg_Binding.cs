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
    unsafe class Excel_MaxValueCfg_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.MaxValueCfg);

            field = type.GetField("petrarity", flag);
            app.RegisterCLRFieldGetter(field, get_petrarity_0);
            app.RegisterCLRFieldSetter(field, set_petrarity_0);
            field = type.GetField("petevolvelv", flag);
            app.RegisterCLRFieldGetter(field, get_petevolvelv_1);
            app.RegisterCLRFieldSetter(field, set_petevolvelv_1);
            field = type.GetField("petcore", flag);
            app.RegisterCLRFieldGetter(field, get_petcore_2);
            app.RegisterCLRFieldSetter(field, set_petcore_2);
            field = type.GetField("petlvl", flag);
            app.RegisterCLRFieldGetter(field, get_petlvl_3);
            app.RegisterCLRFieldSetter(field, set_petlvl_3);
            field = type.GetField("pettype", flag);
            app.RegisterCLRFieldGetter(field, get_pettype_4);
            app.RegisterCLRFieldSetter(field, set_pettype_4);
            field = type.GetField("petmaxid", flag);
            app.RegisterCLRFieldGetter(field, get_petmaxid_5);
            app.RegisterCLRFieldSetter(field, set_petmaxid_5);


        }



        static object get_petrarity_0(ref object o)
        {
            return ((Excel.MaxValueCfg)o).petrarity;
        }
        static void set_petrarity_0(ref object o, object v)
        {
            ((Excel.MaxValueCfg)o).petrarity = (System.Int32)v;
        }
        static object get_petevolvelv_1(ref object o)
        {
            return ((Excel.MaxValueCfg)o).petevolvelv;
        }
        static void set_petevolvelv_1(ref object o, object v)
        {
            ((Excel.MaxValueCfg)o).petevolvelv = (System.Int32)v;
        }
        static object get_petcore_2(ref object o)
        {
            return ((Excel.MaxValueCfg)o).petcore;
        }
        static void set_petcore_2(ref object o, object v)
        {
            ((Excel.MaxValueCfg)o).petcore = (System.Int32)v;
        }
        static object get_petlvl_3(ref object o)
        {
            return ((Excel.MaxValueCfg)o).petlvl;
        }
        static void set_petlvl_3(ref object o, object v)
        {
            ((Excel.MaxValueCfg)o).petlvl = (System.Int32)v;
        }
        static object get_pettype_4(ref object o)
        {
            return ((Excel.MaxValueCfg)o).pettype;
        }
        static void set_pettype_4(ref object o, object v)
        {
            ((Excel.MaxValueCfg)o).pettype = (System.Int32)v;
        }
        static object get_petmaxid_5(ref object o)
        {
            return ((Excel.MaxValueCfg)o).petmaxid;
        }
        static void set_petmaxid_5(ref object o, object v)
        {
            ((Excel.MaxValueCfg)o).petmaxid = (System.Int32)v;
        }


    }
}
