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
    unsafe class Spine_SpineShaderGetter_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Spine.SpineShaderGetter);

            field = type.GetField("Find", flag);
            app.RegisterCLRFieldGetter(field, get_Find_0);
            app.RegisterCLRFieldSetter(field, set_Find_0);


        }



        static object get_Find_0(ref object o)
        {
            return Spine.SpineShaderGetter.Find;
        }
        static void set_Find_0(ref object o, object v)
        {
            Spine.SpineShaderGetter.Find = (System.Func<System.String, UnityEngine.Shader>)v;
        }


    }
}
