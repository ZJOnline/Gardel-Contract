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
    unsafe class Excel_PetSkin_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.PetSkin);

            field = type.GetField("key", flag);
            app.RegisterCLRFieldGetter(field, get_key_0);
            app.RegisterCLRFieldSetter(field, set_key_0);
            field = type.GetField("headicon", flag);
            app.RegisterCLRFieldGetter(field, get_headicon_1);
            app.RegisterCLRFieldSetter(field, set_headicon_1);


        }



        static object get_key_0(ref object o)
        {
            return ((Excel.PetSkin)o).key;
        }
        static void set_key_0(ref object o, object v)
        {
            ((Excel.PetSkin)o).key = (System.Int32)v;
        }
        static object get_headicon_1(ref object o)
        {
            return ((Excel.PetSkin)o).headicon;
        }
        static void set_headicon_1(ref object o, object v)
        {
            ((Excel.PetSkin)o).headicon = (System.String)v;
        }


    }
}
