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
    unsafe class LogicConfigDataLoader_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(global::LogicConfigDataLoader);

            field = type.GetField("CONFIG_DATA_FOLDER_PATH", flag);
            app.RegisterCLRFieldGetter(field, get_CONFIG_DATA_FOLDER_PATH_0);
            app.RegisterCLRFieldSetter(field, set_CONFIG_DATA_FOLDER_PATH_0);


        }



        static object get_CONFIG_DATA_FOLDER_PATH_0(ref object o)
        {
            return global::LogicConfigDataLoader.CONFIG_DATA_FOLDER_PATH;
        }
        static void set_CONFIG_DATA_FOLDER_PATH_0(ref object o, object v)
        {
            global::LogicConfigDataLoader.CONFIG_DATA_FOLDER_PATH = (System.String)v;
        }


    }
}
