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
    unsafe class GPPlatform_AligamesGameSign_Binding_Output_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(GPPlatform.AligamesGameSign.Output);

            field = type.GetField("accountId", flag);
            app.RegisterCLRFieldGetter(field, get_accountId_0);
            app.RegisterCLRFieldSetter(field, set_accountId_0);
            field = type.GetField("cpOrderId", flag);
            app.RegisterCLRFieldGetter(field, get_cpOrderId_1);
            app.RegisterCLRFieldSetter(field, set_cpOrderId_1);
            field = type.GetField("amount", flag);
            app.RegisterCLRFieldGetter(field, get_amount_2);
            app.RegisterCLRFieldSetter(field, set_amount_2);
            field = type.GetField("signType", flag);
            app.RegisterCLRFieldGetter(field, get_signType_3);
            app.RegisterCLRFieldSetter(field, set_signType_3);
            field = type.GetField("sign", flag);
            app.RegisterCLRFieldGetter(field, get_sign_4);
            app.RegisterCLRFieldSetter(field, set_sign_4);


        }



        static object get_accountId_0(ref object o)
        {
            return ((GPPlatform.AligamesGameSign.Output)o).accountId;
        }
        static void set_accountId_0(ref object o, object v)
        {
            ((GPPlatform.AligamesGameSign.Output)o).accountId = (System.String)v;
        }
        static object get_cpOrderId_1(ref object o)
        {
            return ((GPPlatform.AligamesGameSign.Output)o).cpOrderId;
        }
        static void set_cpOrderId_1(ref object o, object v)
        {
            ((GPPlatform.AligamesGameSign.Output)o).cpOrderId = (System.String)v;
        }
        static object get_amount_2(ref object o)
        {
            return ((GPPlatform.AligamesGameSign.Output)o).amount;
        }
        static void set_amount_2(ref object o, object v)
        {
            ((GPPlatform.AligamesGameSign.Output)o).amount = (System.String)v;
        }
        static object get_signType_3(ref object o)
        {
            return ((GPPlatform.AligamesGameSign.Output)o).signType;
        }
        static void set_signType_3(ref object o, object v)
        {
            ((GPPlatform.AligamesGameSign.Output)o).signType = (System.String)v;
        }
        static object get_sign_4(ref object o)
        {
            return ((GPPlatform.AligamesGameSign.Output)o).sign;
        }
        static void set_sign_4(ref object o, object v)
        {
            ((GPPlatform.AligamesGameSign.Output)o).sign = (System.String)v;
        }


    }
}
