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
    unsafe class Excel_PetBagConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.PetBagConfig);

            field = type.GetField("petbagconsume", flag);
            app.RegisterCLRFieldGetter(field, get_petbagconsume_0);
            app.RegisterCLRFieldSetter(field, set_petbagconsume_0);
            field = type.GetField("petbagenlarge", flag);
            app.RegisterCLRFieldGetter(field, get_petbagenlarge_1);
            app.RegisterCLRFieldSetter(field, set_petbagenlarge_1);
            field = type.GetField("enlargetime", flag);
            app.RegisterCLRFieldGetter(field, get_enlargetime_2);
            app.RegisterCLRFieldSetter(field, set_enlargetime_2);


        }



        static object get_petbagconsume_0(ref object o)
        {
            return ((Excel.PetBagConfig)o).petbagconsume;
        }
        static void set_petbagconsume_0(ref object o, object v)
        {
            ((Excel.PetBagConfig)o).petbagconsume = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_petbagenlarge_1(ref object o)
        {
            return ((Excel.PetBagConfig)o).petbagenlarge;
        }
        static void set_petbagenlarge_1(ref object o, object v)
        {
            ((Excel.PetBagConfig)o).petbagenlarge = (System.Int32)v;
        }
        static object get_enlargetime_2(ref object o)
        {
            return ((Excel.PetBagConfig)o).enlargetime;
        }
        static void set_enlargetime_2(ref object o, object v)
        {
            ((Excel.PetBagConfig)o).enlargetime = (System.Int32)v;
        }


    }
}
