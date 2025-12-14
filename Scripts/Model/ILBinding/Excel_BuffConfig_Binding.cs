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
    unsafe class Excel_BuffConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.BuffConfig);

            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_0);
            app.RegisterCLRFieldSetter(field, set_id_0);
            field = type.GetField("abilityaddtion", flag);
            app.RegisterCLRFieldGetter(field, get_abilityaddtion_1);
            app.RegisterCLRFieldSetter(field, set_abilityaddtion_1);
            field = type.GetField("fixability1", flag);
            app.RegisterCLRFieldGetter(field, get_fixability1_2);
            app.RegisterCLRFieldSetter(field, set_fixability1_2);
            field = type.GetField("fixability2", flag);
            app.RegisterCLRFieldGetter(field, get_fixability2_3);
            app.RegisterCLRFieldSetter(field, set_fixability2_3);
            field = type.GetField("addcmd", flag);
            app.RegisterCLRFieldGetter(field, get_addcmd_4);
            app.RegisterCLRFieldSetter(field, set_addcmd_4);
            field = type.GetField("maxstackcount", flag);
            app.RegisterCLRFieldGetter(field, get_maxstackcount_5);
            app.RegisterCLRFieldSetter(field, set_maxstackcount_5);


        }



        static object get_id_0(ref object o)
        {
            return ((Excel.BuffConfig)o).id;
        }
        static void set_id_0(ref object o, object v)
        {
            ((Excel.BuffConfig)o).id = (System.Int32)v;
        }
        static object get_abilityaddtion_1(ref object o)
        {
            return ((Excel.BuffConfig)o).abilityaddtion;
        }
        static void set_abilityaddtion_1(ref object o, object v)
        {
            ((Excel.BuffConfig)o).abilityaddtion = (System.Int32)v;
        }
        static object get_fixability1_2(ref object o)
        {
            return ((Excel.BuffConfig)o).fixability1;
        }
        static void set_fixability1_2(ref object o, object v)
        {
            ((Excel.BuffConfig)o).fixability1 = (System.Int32)v;
        }
        static object get_fixability2_3(ref object o)
        {
            return ((Excel.BuffConfig)o).fixability2;
        }
        static void set_fixability2_3(ref object o, object v)
        {
            ((Excel.BuffConfig)o).fixability2 = (System.Int32)v;
        }
        static object get_addcmd_4(ref object o)
        {
            return ((Excel.BuffConfig)o).addcmd;
        }
        static void set_addcmd_4(ref object o, object v)
        {
            ((Excel.BuffConfig)o).addcmd = (System.Collections.Generic.List<System.Collections.Generic.List<System.Single>>)v;
        }
        static object get_maxstackcount_5(ref object o)
        {
            return ((Excel.BuffConfig)o).maxstackcount;
        }
        static void set_maxstackcount_5(ref object o, object v)
        {
            ((Excel.BuffConfig)o).maxstackcount = (System.Int32)v;
        }


    }
}
