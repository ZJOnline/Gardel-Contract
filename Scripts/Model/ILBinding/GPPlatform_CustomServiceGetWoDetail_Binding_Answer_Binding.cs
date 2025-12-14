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
    unsafe class GPPlatform_CustomServiceGetWoDetail_Binding_Answer_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(GPPlatform.CustomServiceGetWoDetail.Answer);

            field = type.GetField("ans", flag);
            app.RegisterCLRFieldGetter(field, get_ans_0);
            app.RegisterCLRFieldSetter(field, set_ans_0);
            field = type.GetField("ans_time", flag);
            app.RegisterCLRFieldGetter(field, get_ans_time_1);
            app.RegisterCLRFieldSetter(field, set_ans_time_1);


        }



        static object get_ans_0(ref object o)
        {
            return ((GPPlatform.CustomServiceGetWoDetail.Answer)o).ans;
        }
        static void set_ans_0(ref object o, object v)
        {
            ((GPPlatform.CustomServiceGetWoDetail.Answer)o).ans = (System.String)v;
        }
        static object get_ans_time_1(ref object o)
        {
            return ((GPPlatform.CustomServiceGetWoDetail.Answer)o).ans_time;
        }
        static void set_ans_time_1(ref object o, object v)
        {
            ((GPPlatform.CustomServiceGetWoDetail.Answer)o).ans_time = (System.Int64)v;
        }


    }
}
