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
    unsafe class Excel_AdsConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.AdsConfig);

            field = type.GetField("freeadsgiftreward", flag);
            app.RegisterCLRFieldGetter(field, get_freeadsgiftreward_0);
            app.RegisterCLRFieldSetter(field, set_freeadsgiftreward_0);
            field = type.GetField("wheelbonuslist", flag);
            app.RegisterCLRFieldGetter(field, get_wheelbonuslist_1);
            app.RegisterCLRFieldSetter(field, set_wheelbonuslist_1);


        }



        static object get_freeadsgiftreward_0(ref object o)
        {
            return ((Excel.AdsConfig)o).freeadsgiftreward;
        }
        static void set_freeadsgiftreward_0(ref object o, object v)
        {
            ((Excel.AdsConfig)o).freeadsgiftreward = (System.Int32)v;
        }
        static object get_wheelbonuslist_1(ref object o)
        {
            return ((Excel.AdsConfig)o).wheelbonuslist;
        }
        static void set_wheelbonuslist_1(ref object o, object v)
        {
            ((Excel.AdsConfig)o).wheelbonuslist = (System.Int32)v;
        }


    }
}
