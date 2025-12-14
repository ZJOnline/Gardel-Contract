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
    unsafe class Excel_TrainingLuckPool_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.TrainingLuckPool);

            field = type.GetField("cards", flag);
            app.RegisterCLRFieldGetter(field, get_cards_0);
            app.RegisterCLRFieldSetter(field, set_cards_0);


        }



        static object get_cards_0(ref object o)
        {
            return ((Excel.TrainingLuckPool)o).cards;
        }
        static void set_cards_0(ref object o, object v)
        {
            ((Excel.TrainingLuckPool)o).cards = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }


    }
}
