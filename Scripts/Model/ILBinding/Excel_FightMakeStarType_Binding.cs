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
    unsafe class Excel_FightMakeStarType_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.FightMakeStarType);

            field = type.GetField("param", flag);
            app.RegisterCLRFieldGetter(field, get_param_0);
            app.RegisterCLRFieldSetter(field, set_param_0);
            field = type.GetField("desc", flag);
            app.RegisterCLRFieldGetter(field, get_desc_1);
            app.RegisterCLRFieldSetter(field, set_desc_1);


        }



        static object get_param_0(ref object o)
        {
            return ((Excel.FightMakeStarType)o).param;
        }
        static void set_param_0(ref object o, object v)
        {
            ((Excel.FightMakeStarType)o).param = (System.Int32)v;
        }
        static object get_desc_1(ref object o)
        {
            return ((Excel.FightMakeStarType)o).desc;
        }
        static void set_desc_1(ref object o, object v)
        {
            ((Excel.FightMakeStarType)o).desc = (System.Int32)v;
        }


    }
}
