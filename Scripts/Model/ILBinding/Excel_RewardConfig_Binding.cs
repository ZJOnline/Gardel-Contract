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
    unsafe class Excel_RewardConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.RewardConfig);

            field = type.GetField("showreward", flag);
            app.RegisterCLRFieldGetter(field, get_showreward_0);
            app.RegisterCLRFieldSetter(field, set_showreward_0);
            field = type.GetField("randomreward", flag);
            app.RegisterCLRFieldGetter(field, get_randomreward_1);
            app.RegisterCLRFieldSetter(field, set_randomreward_1);


        }



        static object get_showreward_0(ref object o)
        {
            return ((Excel.RewardConfig)o).showreward;
        }
        static void set_showreward_0(ref object o, object v)
        {
            ((Excel.RewardConfig)o).showreward = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_randomreward_1(ref object o)
        {
            return ((Excel.RewardConfig)o).randomreward;
        }
        static void set_randomreward_1(ref object o, object v)
        {
            ((Excel.RewardConfig)o).randomreward = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }


    }
}
