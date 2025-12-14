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
    unsafe class Excel_PlayerLevelConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.PlayerLevelConfig);

            field = type.GetField("gloryroadquizconsume", flag);
            app.RegisterCLRFieldGetter(field, get_gloryroadquizconsume_0);
            app.RegisterCLRFieldSetter(field, set_gloryroadquizconsume_0);
            field = type.GetField("experience", flag);
            app.RegisterCLRFieldGetter(field, get_experience_1);
            app.RegisterCLRFieldSetter(field, set_experience_1);


        }



        static object get_gloryroadquizconsume_0(ref object o)
        {
            return ((Excel.PlayerLevelConfig)o).gloryroadquizconsume;
        }
        static void set_gloryroadquizconsume_0(ref object o, object v)
        {
            ((Excel.PlayerLevelConfig)o).gloryroadquizconsume = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_experience_1(ref object o)
        {
            return ((Excel.PlayerLevelConfig)o).experience;
        }
        static void set_experience_1(ref object o, object v)
        {
            ((Excel.PlayerLevelConfig)o).experience = (System.Int32)v;
        }


    }
}
