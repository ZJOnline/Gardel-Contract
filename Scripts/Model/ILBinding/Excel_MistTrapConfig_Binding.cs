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
    unsafe class Excel_MistTrapConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.MistTrapConfig);

            field = type.GetField("trapquality", flag);
            app.RegisterCLRFieldGetter(field, get_trapquality_0);
            app.RegisterCLRFieldSetter(field, set_trapquality_0);
            field = type.GetField("trapname", flag);
            app.RegisterCLRFieldGetter(field, get_trapname_1);
            app.RegisterCLRFieldSetter(field, set_trapname_1);


        }



        static object get_trapquality_0(ref object o)
        {
            return ((Excel.MistTrapConfig)o).trapquality;
        }
        static void set_trapquality_0(ref object o, object v)
        {
            ((Excel.MistTrapConfig)o).trapquality = (System.Int32)v;
        }
        static object get_trapname_1(ref object o)
        {
            return ((Excel.MistTrapConfig)o).trapname;
        }
        static void set_trapname_1(ref object o, object v)
        {
            ((Excel.MistTrapConfig)o).trapname = (System.Int32)v;
        }


    }
}
