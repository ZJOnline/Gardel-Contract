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
    unsafe class GPPlatform_YsdkUnifiedorder_Binding_Output_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(GPPlatform.YsdkUnifiedorder.Output);

            field = type.GetField("url_params", flag);
            app.RegisterCLRFieldGetter(field, get_url_params_0);
            app.RegisterCLRFieldSetter(field, set_url_params_0);


        }



        static object get_url_params_0(ref object o)
        {
            return ((GPPlatform.YsdkUnifiedorder.Output)o).url_params;
        }
        static void set_url_params_0(ref object o, object v)
        {
            ((GPPlatform.YsdkUnifiedorder.Output)o).url_params = (System.String)v;
        }


    }
}
