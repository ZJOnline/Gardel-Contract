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
    unsafe class Excel_MistBuffConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.MistBuffConfig);

            field = type.GetField("lifetime", flag);
            app.RegisterCLRFieldGetter(field, get_lifetime_0);
            app.RegisterCLRFieldSetter(field, set_lifetime_0);
            field = type.GetField("effect", flag);
            app.RegisterCLRFieldGetter(field, get_effect_1);
            app.RegisterCLRFieldSetter(field, set_effect_1);
            field = type.GetField("showeffect", flag);
            app.RegisterCLRFieldGetter(field, get_showeffect_2);
            app.RegisterCLRFieldSetter(field, set_showeffect_2);


        }



        static object get_lifetime_0(ref object o)
        {
            return ((Excel.MistBuffConfig)o).lifetime;
        }
        static void set_lifetime_0(ref object o, object v)
        {
            ((Excel.MistBuffConfig)o).lifetime = (System.Int32)v;
        }
        static object get_effect_1(ref object o)
        {
            return ((Excel.MistBuffConfig)o).effect;
        }
        static void set_effect_1(ref object o, object v)
        {
            ((Excel.MistBuffConfig)o).effect = (System.String)v;
        }
        static object get_showeffect_2(ref object o)
        {
            return ((Excel.MistBuffConfig)o).showeffect;
        }
        static void set_showeffect_2(ref object o, object v)
        {
            ((Excel.MistBuffConfig)o).showeffect = (System.String)v;
        }


    }
}
