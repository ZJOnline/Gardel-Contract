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
    unsafe class GPPlatform_CreatePayOrder_Binding_Output_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(GPPlatform.CreatePayOrder.Output);

            field = type.GetField("order_uid", flag);
            app.RegisterCLRFieldGetter(field, get_order_uid_0);
            app.RegisterCLRFieldSetter(field, set_order_uid_0);


        }



        static object get_order_uid_0(ref object o)
        {
            return ((GPPlatform.CreatePayOrder.Output)o).order_uid;
        }
        static void set_order_uid_0(ref object o, object v)
        {
            ((GPPlatform.CreatePayOrder.Output)o).order_uid = (System.String)v;
        }


    }
}
