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
    unsafe class GPPlatform_M4399Channel_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(GPPlatform.M4399Channel);

            field = type.GetField("GAME_KEY", flag);
            app.RegisterCLRFieldGetter(field, get_GAME_KEY_0);
            app.RegisterCLRFieldSetter(field, set_GAME_KEY_0);
            field = type.GetField("OnLogoutAction", flag);
            app.RegisterCLRFieldGetter(field, get_OnLogoutAction_1);
            app.RegisterCLRFieldSetter(field, set_OnLogoutAction_1);


        }



        static object get_GAME_KEY_0(ref object o)
        {
            return GPPlatform.M4399Channel.GAME_KEY;
        }
        static void set_GAME_KEY_0(ref object o, object v)
        {
            GPPlatform.M4399Channel.GAME_KEY = (System.Int32)v;
        }
        static object get_OnLogoutAction_1(ref object o)
        {
            return ((GPPlatform.M4399Channel)o).OnLogoutAction;
        }
        static void set_OnLogoutAction_1(ref object o, object v)
        {
            ((GPPlatform.M4399Channel)o).OnLogoutAction = (System.Action)v;
        }


    }
}
