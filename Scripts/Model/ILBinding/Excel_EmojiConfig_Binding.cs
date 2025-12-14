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
    unsafe class Excel_EmojiConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.EmojiConfig);

            field = type.GetField("emojires", flag);
            app.RegisterCLRFieldGetter(field, get_emojires_0);
            app.RegisterCLRFieldSetter(field, set_emojires_0);


        }



        static object get_emojires_0(ref object o)
        {
            return ((Excel.EmojiConfig)o).emojires;
        }
        static void set_emojires_0(ref object o, object v)
        {
            ((Excel.EmojiConfig)o).emojires = (System.String)v;
        }


    }
}
