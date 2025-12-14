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
    unsafe class Excel_ShuraArenaCustomConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.ShuraArenaCustomConfig);

            field = type.GetField("custom", flag);
            app.RegisterCLRFieldGetter(field, get_custom_0);
            app.RegisterCLRFieldSetter(field, set_custom_0);
            field = type.GetField("avatar", flag);
            app.RegisterCLRFieldGetter(field, get_avatar_1);
            app.RegisterCLRFieldSetter(field, set_avatar_1);
            field = type.GetField("buff", flag);
            app.RegisterCLRFieldGetter(field, get_buff_2);
            app.RegisterCLRFieldSetter(field, set_buff_2);


        }



        static object get_custom_0(ref object o)
        {
            return ((Excel.ShuraArenaCustomConfig)o).custom;
        }
        static void set_custom_0(ref object o, object v)
        {
            ((Excel.ShuraArenaCustomConfig)o).custom = (System.Int32)v;
        }
        static object get_avatar_1(ref object o)
        {
            return ((Excel.ShuraArenaCustomConfig)o).avatar;
        }
        static void set_avatar_1(ref object o, object v)
        {
            ((Excel.ShuraArenaCustomConfig)o).avatar = (System.Int32)v;
        }
        static object get_buff_2(ref object o)
        {
            return ((Excel.ShuraArenaCustomConfig)o).buff;
        }
        static void set_buff_2(ref object o, object v)
        {
            ((Excel.ShuraArenaCustomConfig)o).buff = (System.Int32)v;
        }


    }
}
