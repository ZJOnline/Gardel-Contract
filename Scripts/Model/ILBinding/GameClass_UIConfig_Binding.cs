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
    unsafe class GameClass_UIConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(GameClass.UIConfig);

            field = type.GetField("UIShowTime", flag);
            app.RegisterCLRFieldGetter(field, get_UIShowTime_0);
            app.RegisterCLRFieldSetter(field, set_UIShowTime_0);
            field = type.GetField("UIShowCurve", flag);
            app.RegisterCLRFieldGetter(field, get_UIShowCurve_1);
            app.RegisterCLRFieldSetter(field, set_UIShowCurve_1);
            field = type.GetField("UICloseTime", flag);
            app.RegisterCLRFieldGetter(field, get_UICloseTime_2);
            app.RegisterCLRFieldSetter(field, set_UICloseTime_2);
            field = type.GetField("UICloseCurve", flag);
            app.RegisterCLRFieldGetter(field, get_UICloseCurve_3);
            app.RegisterCLRFieldSetter(field, set_UICloseCurve_3);


        }



        static object get_UIShowTime_0(ref object o)
        {
            return ((GameClass.UIConfig)o).UIShowTime;
        }
        static void set_UIShowTime_0(ref object o, object v)
        {
            ((GameClass.UIConfig)o).UIShowTime = (System.Single)v;
        }
        static object get_UIShowCurve_1(ref object o)
        {
            return ((GameClass.UIConfig)o).UIShowCurve;
        }
        static void set_UIShowCurve_1(ref object o, object v)
        {
            ((GameClass.UIConfig)o).UIShowCurve = (UnityEngine.AnimationCurve)v;
        }
        static object get_UICloseTime_2(ref object o)
        {
            return ((GameClass.UIConfig)o).UICloseTime;
        }
        static void set_UICloseTime_2(ref object o, object v)
        {
            ((GameClass.UIConfig)o).UICloseTime = (System.Single)v;
        }
        static object get_UICloseCurve_3(ref object o)
        {
            return ((GameClass.UIConfig)o).UICloseCurve;
        }
        static void set_UICloseCurve_3(ref object o, object v)
        {
            ((GameClass.UIConfig)o).UICloseCurve = (UnityEngine.AnimationCurve)v;
        }


    }
}
