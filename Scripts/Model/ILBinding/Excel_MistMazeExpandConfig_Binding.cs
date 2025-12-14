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
    unsafe class Excel_MistMazeExpandConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.MistMazeExpandConfig);

            field = type.GetField("level", flag);
            app.RegisterCLRFieldGetter(field, get_level_0);
            app.RegisterCLRFieldSetter(field, set_level_0);


        }



        static object get_level_0(ref object o)
        {
            return ((Excel.MistMazeExpandConfig)o).level;
        }
        static void set_level_0(ref object o, object v)
        {
            ((Excel.MistMazeExpandConfig)o).level = (System.Int32)v;
        }


    }
}
