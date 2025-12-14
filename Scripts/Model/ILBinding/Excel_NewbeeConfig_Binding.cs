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
    unsafe class Excel_NewbeeConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.NewbeeConfig);

            field = type.GetField("nextstep", flag);
            app.RegisterCLRFieldGetter(field, get_nextstep_0);
            app.RegisterCLRFieldSetter(field, set_nextstep_0);
            field = type.GetField("isheadstep", flag);
            app.RegisterCLRFieldGetter(field, get_isheadstep_1);
            app.RegisterCLRFieldSetter(field, set_isheadstep_1);
            field = type.GetField("step", flag);
            app.RegisterCLRFieldGetter(field, get_step_2);
            app.RegisterCLRFieldSetter(field, set_step_2);
            field = type.GetField("prefabname", flag);
            app.RegisterCLRFieldGetter(field, get_prefabname_3);
            app.RegisterCLRFieldSetter(field, set_prefabname_3);


        }



        static object get_nextstep_0(ref object o)
        {
            return ((Excel.NewbeeConfig)o).nextstep;
        }
        static void set_nextstep_0(ref object o, object v)
        {
            ((Excel.NewbeeConfig)o).nextstep = (System.Int32)v;
        }
        static object get_isheadstep_1(ref object o)
        {
            return ((Excel.NewbeeConfig)o).isheadstep;
        }
        static void set_isheadstep_1(ref object o, object v)
        {
            ((Excel.NewbeeConfig)o).isheadstep = (System.Boolean)v;
        }
        static object get_step_2(ref object o)
        {
            return ((Excel.NewbeeConfig)o).step;
        }
        static void set_step_2(ref object o, object v)
        {
            ((Excel.NewbeeConfig)o).step = (System.Int32)v;
        }
        static object get_prefabname_3(ref object o)
        {
            return ((Excel.NewbeeConfig)o).prefabname;
        }
        static void set_prefabname_3(ref object o, object v)
        {
            ((Excel.NewbeeConfig)o).prefabname = (System.String)v;
        }


    }
}
