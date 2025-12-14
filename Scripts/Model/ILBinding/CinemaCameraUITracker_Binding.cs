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
    unsafe class CinemaCameraUITracker_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(global::CinemaCameraUITracker);

            field = type.GetField("UICamera", flag);
            app.RegisterCLRFieldGetter(field, get_UICamera_0);
            app.RegisterCLRFieldSetter(field, set_UICamera_0);
            field = type.GetField("worldCamera", flag);
            app.RegisterCLRFieldGetter(field, get_worldCamera_1);
            app.RegisterCLRFieldSetter(field, set_worldCamera_1);
            field = type.GetField("trackTarget", flag);
            app.RegisterCLRFieldGetter(field, get_trackTarget_2);
            app.RegisterCLRFieldSetter(field, set_trackTarget_2);


        }



        static object get_UICamera_0(ref object o)
        {
            return ((global::CinemaCameraUITracker)o).UICamera;
        }
        static void set_UICamera_0(ref object o, object v)
        {
            ((global::CinemaCameraUITracker)o).UICamera = (UnityEngine.Camera)v;
        }
        static object get_worldCamera_1(ref object o)
        {
            return ((global::CinemaCameraUITracker)o).worldCamera;
        }
        static void set_worldCamera_1(ref object o, object v)
        {
            ((global::CinemaCameraUITracker)o).worldCamera = (UnityEngine.Camera)v;
        }
        static object get_trackTarget_2(ref object o)
        {
            return ((global::CinemaCameraUITracker)o).trackTarget;
        }
        static void set_trackTarget_2(ref object o, object v)
        {
            ((global::CinemaCameraUITracker)o).trackTarget = (UnityEngine.Transform)v;
        }


    }
}
