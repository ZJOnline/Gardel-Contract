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
    unsafe class Excel_DrawHighCardConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.DrawHighCardConfig);

            field = type.GetField("quality", flag);
            app.RegisterCLRFieldGetter(field, get_quality_0);
            app.RegisterCLRFieldSetter(field, set_quality_0);
            field = type.GetField("rewards", flag);
            app.RegisterCLRFieldGetter(field, get_rewards_1);
            app.RegisterCLRFieldSetter(field, set_rewards_1);


        }



        static object get_quality_0(ref object o)
        {
            return ((Excel.DrawHighCardConfig)o).quality;
        }
        static void set_quality_0(ref object o, object v)
        {
            ((Excel.DrawHighCardConfig)o).quality = (System.Int32)v;
        }
        static object get_rewards_1(ref object o)
        {
            return ((Excel.DrawHighCardConfig)o).rewards;
        }
        static void set_rewards_1(ref object o, object v)
        {
            ((Excel.DrawHighCardConfig)o).rewards = (System.Collections.Generic.List<System.Int32>)v;
        }


    }
}
