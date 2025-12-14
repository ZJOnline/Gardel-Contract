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
    unsafe class Excel_MistBusinessManReward_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.MistBusinessManReward);

            field = type.GetField("finishreward", flag);
            app.RegisterCLRFieldGetter(field, get_finishreward_0);
            app.RegisterCLRFieldSetter(field, set_finishreward_0);
            field = type.GetField("failedreward", flag);
            app.RegisterCLRFieldGetter(field, get_failedreward_1);
            app.RegisterCLRFieldSetter(field, set_failedreward_1);


        }



        static object get_finishreward_0(ref object o)
        {
            return ((Excel.MistBusinessManReward)o).finishreward;
        }
        static void set_finishreward_0(ref object o, object v)
        {
            ((Excel.MistBusinessManReward)o).finishreward = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_failedreward_1(ref object o)
        {
            return ((Excel.MistBusinessManReward)o).failedreward;
        }
        static void set_failedreward_1(ref object o, object v)
        {
            ((Excel.MistBusinessManReward)o).failedreward = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }


    }
}
