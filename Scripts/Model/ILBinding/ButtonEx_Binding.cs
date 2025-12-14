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
    unsafe class ButtonEx_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(global::ButtonEx);

            field = type.GetField("OnInValidClick", flag);
            app.RegisterCLRFieldGetter(field, get_OnInValidClick_0);
            app.RegisterCLRFieldSetter(field, set_OnInValidClick_0);
            field = type.GetField("EnableGrayEffect", flag);
            app.RegisterCLRFieldGetter(field, get_EnableGrayEffect_1);
            app.RegisterCLRFieldSetter(field, set_EnableGrayEffect_1);
            field = type.GetField("ExitClickAction", flag);
            app.RegisterCLRFieldGetter(field, get_ExitClickAction_2);
            app.RegisterCLRFieldSetter(field, set_ExitClickAction_2);
            field = type.GetField("longOnClick", flag);
            app.RegisterCLRFieldGetter(field, get_longOnClick_3);
            app.RegisterCLRFieldSetter(field, set_longOnClick_3);


        }



        static object get_OnInValidClick_0(ref object o)
        {
            return ((global::ButtonEx)o).OnInValidClick;
        }
        static void set_OnInValidClick_0(ref object o, object v)
        {
            ((global::ButtonEx)o).OnInValidClick = (UnityEngine.UI.Button.ButtonClickedEvent)v;
        }
        static object get_EnableGrayEffect_1(ref object o)
        {
            return ((global::ButtonEx)o).EnableGrayEffect;
        }
        static void set_EnableGrayEffect_1(ref object o, object v)
        {
            ((global::ButtonEx)o).EnableGrayEffect = (System.Boolean)v;
        }
        static object get_ExitClickAction_2(ref object o)
        {
            return ((global::ButtonEx)o).ExitClickAction;
        }
        static void set_ExitClickAction_2(ref object o, object v)
        {
            ((global::ButtonEx)o).ExitClickAction = (System.Action)v;
        }
        static object get_longOnClick_3(ref object o)
        {
            return ((global::ButtonEx)o).longOnClick;
        }
        static void set_longOnClick_3(ref object o, object v)
        {
            ((global::ButtonEx)o).longOnClick = (UnityEngine.UI.Button.ButtonClickedEvent)v;
        }


    }
}
