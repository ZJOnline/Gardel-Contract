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
    unsafe class GPPlatform_GetNotice_Binding_Output_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(GPPlatform.GetNotice.Output);

            field = type.GetField("noticeDetail", flag);
            app.RegisterCLRFieldGetter(field, get_noticeDetail_0);
            app.RegisterCLRFieldSetter(field, set_noticeDetail_0);


        }



        static object get_noticeDetail_0(ref object o)
        {
            return ((GPPlatform.GetNotice.Output)o).noticeDetail;
        }
        static void set_noticeDetail_0(ref object o, object v)
        {
            ((GPPlatform.GetNotice.Output)o).noticeDetail = (GPPlatform.GetNotice.NoticeInfo[])v;
        }


    }
}
