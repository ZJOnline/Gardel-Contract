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
    unsafe class BulletInfo_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(global::BulletInfo);

            field = type.GetField("eventEffect", flag);
            app.RegisterCLRFieldGetter(field, get_eventEffect_0);
            app.RegisterCLRFieldSetter(field, set_eventEffect_0);
            field = type.GetField("hitNode", flag);
            app.RegisterCLRFieldGetter(field, get_hitNode_1);
            app.RegisterCLRFieldSetter(field, set_hitNode_1);


        }



        static object get_eventEffect_0(ref object o)
        {
            return ((global::BulletInfo)o).eventEffect;
        }
        static void set_eventEffect_0(ref object o, object v)
        {
            ((global::BulletInfo)o).eventEffect = (global::BulletEventEffect)v;
        }
        static object get_hitNode_1(ref object o)
        {
            return ((global::BulletInfo)o).hitNode;
        }
        static void set_hitNode_1(ref object o, object v)
        {
            ((global::BulletInfo)o).hitNode = (global::SkillHitBaseNode)v;
        }


    }
}
