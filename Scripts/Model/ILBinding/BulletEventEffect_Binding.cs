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
    unsafe class BulletEventEffect_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(global::BulletEventEffect);

            field = type.GetField("lineEffectName", flag);
            app.RegisterCLRFieldGetter(field, get_lineEffectName_0);
            app.RegisterCLRFieldSetter(field, set_lineEffectName_0);
            field = type.GetField("runningEffect", flag);
            app.RegisterCLRFieldGetter(field, get_runningEffect_1);
            app.RegisterCLRFieldSetter(field, set_runningEffect_1);


        }



        static object get_lineEffectName_0(ref object o)
        {
            return ((global::BulletEventEffect)o).lineEffectName;
        }
        static void set_lineEffectName_0(ref object o, object v)
        {
            ((global::BulletEventEffect)o).lineEffectName = (System.String)v;
        }
        static object get_runningEffect_1(ref object o)
        {
            return ((global::BulletEventEffect)o).runningEffect;
        }
        static void set_runningEffect_1(ref object o, object v)
        {
            ((global::BulletEventEffect)o).runningEffect = (global::SkillFxInfo)v;
        }


    }
}
