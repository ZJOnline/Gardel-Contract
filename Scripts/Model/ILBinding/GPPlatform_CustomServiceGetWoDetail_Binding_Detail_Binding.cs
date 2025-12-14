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
    unsafe class GPPlatform_CustomServiceGetWoDetail_Binding_Detail_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(GPPlatform.CustomServiceGetWoDetail.Detail);

            field = type.GetField("qu", flag);
            app.RegisterCLRFieldGetter(field, get_qu_0);
            app.RegisterCLRFieldSetter(field, set_qu_0);
            field = type.GetField("qu_time", flag);
            app.RegisterCLRFieldGetter(field, get_qu_time_1);
            app.RegisterCLRFieldSetter(field, set_qu_time_1);
            field = type.GetField("answer", flag);
            app.RegisterCLRFieldGetter(field, get_answer_2);
            app.RegisterCLRFieldSetter(field, set_answer_2);


        }



        static object get_qu_0(ref object o)
        {
            return ((GPPlatform.CustomServiceGetWoDetail.Detail)o).qu;
        }
        static void set_qu_0(ref object o, object v)
        {
            ((GPPlatform.CustomServiceGetWoDetail.Detail)o).qu = (System.String)v;
        }
        static object get_qu_time_1(ref object o)
        {
            return ((GPPlatform.CustomServiceGetWoDetail.Detail)o).qu_time;
        }
        static void set_qu_time_1(ref object o, object v)
        {
            ((GPPlatform.CustomServiceGetWoDetail.Detail)o).qu_time = (System.Int64)v;
        }
        static object get_answer_2(ref object o)
        {
            return ((GPPlatform.CustomServiceGetWoDetail.Detail)o).answer;
        }
        static void set_answer_2(ref object o, object v)
        {
            ((GPPlatform.CustomServiceGetWoDetail.Detail)o).answer = (GPPlatform.CustomServiceGetWoDetail.Answer[])v;
        }


    }
}
