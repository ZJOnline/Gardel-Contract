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
    unsafe class GPPlatform_BilibiliSignOrder_Binding_Output_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(GPPlatform.BilibiliSignOrder.Output);

            field = type.GetField("unifiedData", flag);
            app.RegisterCLRFieldGetter(field, get_unifiedData_0);
            app.RegisterCLRFieldSetter(field, set_unifiedData_0);


        }



        static object get_unifiedData_0(ref object o)
        {
            return ((GPPlatform.BilibiliSignOrder.Output)o).unifiedData;
        }
        static void set_unifiedData_0(ref object o, object v)
        {
            ((GPPlatform.BilibiliSignOrder.Output)o).unifiedData = (GPPlatform.BilibiliSignOrder.BilibiliPayParameter)v;
        }


    }
}
