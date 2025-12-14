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
    unsafe class AudioBGPlayer_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(global::AudioBGPlayer);

            field = type.GetField("PlaySFX", flag);
            app.RegisterCLRFieldGetter(field, get_PlaySFX_0);
            app.RegisterCLRFieldSetter(field, set_PlaySFX_0);


        }



        static object get_PlaySFX_0(ref object o)
        {
            return global::AudioBGPlayer.PlaySFX;
        }
        static void set_PlaySFX_0(ref object o, object v)
        {
            global::AudioBGPlayer.PlaySFX = (System.Action<System.Int32, System.Int32>)v;
        }


    }
}
