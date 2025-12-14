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
    unsafe class Excel_FunctionOpenLvConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.FunctionOpenLvConfig);

            field = type.GetField("iseffect", flag);
            app.RegisterCLRFieldGetter(field, get_iseffect_0);
            app.RegisterCLRFieldSetter(field, set_iseffect_0);
            field = type.GetField("unlocktype", flag);
            app.RegisterCLRFieldGetter(field, get_unlocktype_1);
            app.RegisterCLRFieldSetter(field, set_unlocktype_1);
            field = type.GetField("unlockneed", flag);
            app.RegisterCLRFieldGetter(field, get_unlockneed_2);
            app.RegisterCLRFieldSetter(field, set_unlockneed_2);
            field = type.GetField("functionname", flag);
            app.RegisterCLRFieldGetter(field, get_functionname_3);
            app.RegisterCLRFieldSetter(field, set_functionname_3);
            field = type.GetField("res", flag);
            app.RegisterCLRFieldGetter(field, get_res_4);
            app.RegisterCLRFieldSetter(field, set_res_4);
            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_5);
            app.RegisterCLRFieldSetter(field, set_id_5);
            field = type.GetField("desc", flag);
            app.RegisterCLRFieldGetter(field, get_desc_6);
            app.RegisterCLRFieldSetter(field, set_desc_6);


        }



        static object get_iseffect_0(ref object o)
        {
            return ((Excel.FunctionOpenLvConfig)o).iseffect;
        }
        static void set_iseffect_0(ref object o, object v)
        {
            ((Excel.FunctionOpenLvConfig)o).iseffect = (System.Boolean)v;
        }
        static object get_unlocktype_1(ref object o)
        {
            return ((Excel.FunctionOpenLvConfig)o).unlocktype;
        }
        static void set_unlocktype_1(ref object o, object v)
        {
            ((Excel.FunctionOpenLvConfig)o).unlocktype = (System.Int32)v;
        }
        static object get_unlockneed_2(ref object o)
        {
            return ((Excel.FunctionOpenLvConfig)o).unlockneed;
        }
        static void set_unlockneed_2(ref object o, object v)
        {
            ((Excel.FunctionOpenLvConfig)o).unlockneed = (System.Int32)v;
        }
        static object get_functionname_3(ref object o)
        {
            return ((Excel.FunctionOpenLvConfig)o).functionname;
        }
        static void set_functionname_3(ref object o, object v)
        {
            ((Excel.FunctionOpenLvConfig)o).functionname = (System.Int32)v;
        }
        static object get_res_4(ref object o)
        {
            return ((Excel.FunctionOpenLvConfig)o).res;
        }
        static void set_res_4(ref object o, object v)
        {
            ((Excel.FunctionOpenLvConfig)o).res = (System.String)v;
        }
        static object get_id_5(ref object o)
        {
            return ((Excel.FunctionOpenLvConfig)o).id;
        }
        static void set_id_5(ref object o, object v)
        {
            ((Excel.FunctionOpenLvConfig)o).id = (System.Int32)v;
        }
        static object get_desc_6(ref object o)
        {
            return ((Excel.FunctionOpenLvConfig)o).desc;
        }
        static void set_desc_6(ref object o, object v)
        {
            ((Excel.FunctionOpenLvConfig)o).desc = (System.Int32)v;
        }


    }
}
