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
    unsafe class PositionBinder_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(global::PositionBinder);

            field = type.GetField("Target", flag);
            app.RegisterCLRFieldGetter(field, get_Target_0);
            app.RegisterCLRFieldSetter(field, set_Target_0);
            field = type.GetField("angleSelGo", flag);
            app.RegisterCLRFieldGetter(field, get_angleSelGo_1);
            app.RegisterCLRFieldSetter(field, set_angleSelGo_1);
            field = type.GetField("HitAudioId", flag);
            app.RegisterCLRFieldGetter(field, get_HitAudioId_2);
            app.RegisterCLRFieldSetter(field, set_HitAudioId_2);


        }



        static object get_Target_0(ref object o)
        {
            return ((global::PositionBinder)o).Target;
        }
        static void set_Target_0(ref object o, object v)
        {
            ((global::PositionBinder)o).Target = (UnityEngine.Transform)v;
        }
        static object get_angleSelGo_1(ref object o)
        {
            return ((global::PositionBinder)o).angleSelGo;
        }
        static void set_angleSelGo_1(ref object o, object v)
        {
            ((global::PositionBinder)o).angleSelGo = (UnityEngine.GameObject)v;
        }
        static object get_HitAudioId_2(ref object o)
        {
            return ((global::PositionBinder)o).HitAudioId;
        }
        static void set_HitAudioId_2(ref object o, object v)
        {
            ((global::PositionBinder)o).HitAudioId = (System.Int32)v;
        }


    }
}
