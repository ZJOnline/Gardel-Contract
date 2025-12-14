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
    unsafe class CurveData_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(global::CurveData);

            field = type.GetField("Curve", flag);
            app.RegisterCLRFieldGetter(field, get_Curve_0);
            app.RegisterCLRFieldSetter(field, set_Curve_0);
            field = type.GetField("AnimationDuration", flag);
            app.RegisterCLRFieldGetter(field, get_AnimationDuration_1);
            app.RegisterCLRFieldSetter(field, set_AnimationDuration_1);


        }



        static object get_Curve_0(ref object o)
        {
            return ((global::CurveData)o).Curve;
        }
        static void set_Curve_0(ref object o, object v)
        {
            ((global::CurveData)o).Curve = (UnityEngine.AnimationCurve)v;
        }
        static object get_AnimationDuration_1(ref object o)
        {
            return ((global::CurveData)o).AnimationDuration;
        }
        static void set_AnimationDuration_1(ref object o, object v)
        {
            ((global::CurveData)o).AnimationDuration = (System.Single)v;
        }


    }
}
