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
    unsafe class GPPlatform_CustomServiceGetWoDetail_Binding_Output_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(GPPlatform.CustomServiceGetWoDetail.Output);

            field = type.GetField("followUp", flag);
            app.RegisterCLRFieldGetter(field, get_followUp_0);
            app.RegisterCLRFieldSetter(field, set_followUp_0);
            field = type.GetField("qutitle", flag);
            app.RegisterCLRFieldGetter(field, get_qutitle_1);
            app.RegisterCLRFieldSetter(field, set_qutitle_1);
            field = type.GetField("details", flag);
            app.RegisterCLRFieldGetter(field, get_details_2);
            app.RegisterCLRFieldSetter(field, set_details_2);


        }



        static object get_followUp_0(ref object o)
        {
            return ((GPPlatform.CustomServiceGetWoDetail.Output)o).followUp;
        }
        static void set_followUp_0(ref object o, object v)
        {
            ((GPPlatform.CustomServiceGetWoDetail.Output)o).followUp = (System.Boolean)v;
        }
        static object get_qutitle_1(ref object o)
        {
            return ((GPPlatform.CustomServiceGetWoDetail.Output)o).qutitle;
        }
        static void set_qutitle_1(ref object o, object v)
        {
            ((GPPlatform.CustomServiceGetWoDetail.Output)o).qutitle = (System.String)v;
        }
        static object get_details_2(ref object o)
        {
            return ((GPPlatform.CustomServiceGetWoDetail.Output)o).details;
        }
        static void set_details_2(ref object o, object v)
        {
            ((GPPlatform.CustomServiceGetWoDetail.Output)o).details = (System.String)v;
        }


    }
}
