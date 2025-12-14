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
    unsafe class ForceStretch_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(global::ForceStretch);

            field = type.GetField("CutOffRange", flag);
            app.RegisterCLRFieldGetter(field, get_CutOffRange_0);
            app.RegisterCLRFieldSetter(field, set_CutOffRange_0);


        }



        static object get_CutOffRange_0(ref object o)
        {
            return global::ForceStretch.CutOffRange;
        }
        static void set_CutOffRange_0(ref object o, object v)
        {
            global::ForceStretch.CutOffRange = (System.Single)v;
        }


    }
}
