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
    unsafe class AOEInfo_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(global::AOEInfo);

            field = type.GetField("effectInfo", flag);
            app.RegisterCLRFieldGetter(field, get_effectInfo_0);
            app.RegisterCLRFieldSetter(field, set_effectInfo_0);
            field = type.GetField("hitInfo", flag);
            app.RegisterCLRFieldGetter(field, get_hitInfo_1);
            app.RegisterCLRFieldSetter(field, set_hitInfo_1);


        }



        static object get_effectInfo_0(ref object o)
        {
            return ((global::AOEInfo)o).effectInfo;
        }
        static void set_effectInfo_0(ref object o, object v)
        {
            ((global::AOEInfo)o).effectInfo = (global::AOEEffectInfo)v;
        }
        static object get_hitInfo_1(ref object o)
        {
            return ((global::AOEInfo)o).hitInfo;
        }
        static void set_hitInfo_1(ref object o, object v)
        {
            ((global::AOEInfo)o).hitInfo = (global::AOEHitInfo)v;
        }


    }
}
