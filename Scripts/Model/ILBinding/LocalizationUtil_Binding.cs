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
    unsafe class LocalizationUtil_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(global::LocalizationUtil);

            field = type.GetField("GameLanguage", flag);
            app.RegisterCLRFieldGetter(field, get_GameLanguage_0);
            app.RegisterCLRFieldSetter(field, set_GameLanguage_0);


        }



        static object get_GameLanguage_0(ref object o)
        {
            return global::LocalizationUtil.GameLanguage;
        }
        static void set_GameLanguage_0(ref object o, object v)
        {
            global::LocalizationUtil.GameLanguage = (GameClass.EnumGameLanguage)v;
        }


    }
}
