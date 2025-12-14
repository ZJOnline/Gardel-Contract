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
    unsafe class IntroImageParam_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(global::IntroImageParam);

            field = type.GetField("ImageNams", flag);
            app.RegisterCLRFieldGetter(field, get_ImageNams_0);
            app.RegisterCLRFieldSetter(field, set_ImageNams_0);


        }



        static object get_ImageNams_0(ref object o)
        {
            return ((global::IntroImageParam)o).ImageNams;
        }
        static void set_ImageNams_0(ref object o, object v)
        {
            ((global::IntroImageParam)o).ImageNams = (System.Collections.Generic.List<System.String>)v;
        }


    }
}
