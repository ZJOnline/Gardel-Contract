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
    unsafe class GPPlatform_CustomServiceRedPoint_Binding_Output_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(GPPlatform.CustomServiceRedPoint.Output);

            field = type.GetField("flag", flag);
            app.RegisterCLRFieldGetter(field, get_flag_0);
            app.RegisterCLRFieldSetter(field, set_flag_0);
            field = type.GetField("count", flag);
            app.RegisterCLRFieldGetter(field, get_count_1);
            app.RegisterCLRFieldSetter(field, set_count_1);


        }



        static object get_flag_0(ref object o)
        {
            return ((GPPlatform.CustomServiceRedPoint.Output)o).flag;
        }
        static void set_flag_0(ref object o, object v)
        {
            ((GPPlatform.CustomServiceRedPoint.Output)o).flag = (System.Boolean)v;
        }
        static object get_count_1(ref object o)
        {
            return ((GPPlatform.CustomServiceRedPoint.Output)o).count;
        }
        static void set_count_1(ref object o, object v)
        {
            ((GPPlatform.CustomServiceRedPoint.Output)o).count = (System.Int32)v;
        }


    }
}
