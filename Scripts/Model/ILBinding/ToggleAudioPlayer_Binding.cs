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
    unsafe class ToggleAudioPlayer_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(global::ToggleAudioPlayer);

            field = type.GetField("PlayAction", flag);
            app.RegisterCLRFieldGetter(field, get_PlayAction_0);
            app.RegisterCLRFieldSetter(field, set_PlayAction_0);
            field = type.GetField("disableAudio", flag);
            app.RegisterCLRFieldGetter(field, get_disableAudio_1);
            app.RegisterCLRFieldSetter(field, set_disableAudio_1);


        }



        static object get_PlayAction_0(ref object o)
        {
            return global::ToggleAudioPlayer.PlayAction;
        }
        static void set_PlayAction_0(ref object o, object v)
        {
            global::ToggleAudioPlayer.PlayAction = (System.Action<System.Int32>)v;
        }
        static object get_disableAudio_1(ref object o)
        {
            return ((global::ToggleAudioPlayer)o).disableAudio;
        }
        static void set_disableAudio_1(ref object o, object v)
        {
            ((global::ToggleAudioPlayer)o).disableAudio = (System.Boolean)v;
        }


    }
}
