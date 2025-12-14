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
    unsafe class Excel_MistCommonConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.MistCommonConfig);

            field = type.GetField("mistlevel", flag);
            app.RegisterCLRFieldGetter(field, get_mistlevel_0);
            app.RegisterCLRFieldSetter(field, set_mistlevel_0);
            field = type.GetField("entrancelevelsection", flag);
            app.RegisterCLRFieldGetter(field, get_entrancelevelsection_1);
            app.RegisterCLRFieldSetter(field, set_entrancelevelsection_1);
            field = type.GetField("reviselevel", flag);
            app.RegisterCLRFieldGetter(field, get_reviselevel_2);
            app.RegisterCLRFieldSetter(field, set_reviselevel_2);
            field = type.GetField("bossactivityrankreward", flag);
            app.RegisterCLRFieldGetter(field, get_bossactivityrankreward_3);
            app.RegisterCLRFieldSetter(field, set_bossactivityrankreward_3);
            field = type.GetField("alchemylist", flag);
            app.RegisterCLRFieldGetter(field, get_alchemylist_4);
            app.RegisterCLRFieldSetter(field, set_alchemylist_4);


        }



        static object get_mistlevel_0(ref object o)
        {
            return ((Excel.MistCommonConfig)o).mistlevel;
        }
        static void set_mistlevel_0(ref object o, object v)
        {
            ((Excel.MistCommonConfig)o).mistlevel = (System.Int32)v;
        }
        static object get_entrancelevelsection_1(ref object o)
        {
            return ((Excel.MistCommonConfig)o).entrancelevelsection;
        }
        static void set_entrancelevelsection_1(ref object o, object v)
        {
            ((Excel.MistCommonConfig)o).entrancelevelsection = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_reviselevel_2(ref object o)
        {
            return ((Excel.MistCommonConfig)o).reviselevel;
        }
        static void set_reviselevel_2(ref object o, object v)
        {
            ((Excel.MistCommonConfig)o).reviselevel = (System.Int32)v;
        }
        static object get_bossactivityrankreward_3(ref object o)
        {
            return ((Excel.MistCommonConfig)o).bossactivityrankreward;
        }
        static void set_bossactivityrankreward_3(ref object o, object v)
        {
            ((Excel.MistCommonConfig)o).bossactivityrankreward = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_alchemylist_4(ref object o)
        {
            return ((Excel.MistCommonConfig)o).alchemylist;
        }
        static void set_alchemylist_4(ref object o, object v)
        {
            ((Excel.MistCommonConfig)o).alchemylist = (System.Collections.Generic.List<System.Int32>)v;
        }


    }
}
